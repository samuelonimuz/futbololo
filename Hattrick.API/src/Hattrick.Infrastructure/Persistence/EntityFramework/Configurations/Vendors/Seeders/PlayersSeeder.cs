using Hattrick.Domain.Clubs;
using Hattrick.Domain.Players;
using Hattrick.Domain.World;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Vendors.Seeders;

public static class PlayersSeeder
{
    private static readonly Random _random = new();

    public static async Task SeedPlayersForAllClubsAsync(
        DomainContextBase db,
        List<Country> countries,
        List<Club> clubs,
        int playersPerClub = 25)
    {
        if (await db.Players.AnyAsync())
            return;

        var valuationPolicy = new DefaultPlayerValuationPolicy();

        var players = new List<Player>();
        var usedShirtNumbers = new Dictionary<ClubId, HashSet<int>>();

        // first few fixed “friend” names
        var friendQueue = new Queue<string>(new[]
        {
            "Dimitri Casier",
            "Blomme Matthias",
            "Matthias de waele"
        });

        foreach (var club in clubs)
        {
            usedShirtNumbers[club.Id] = new HashSet<int>();

            if (club.Name == "Howest FC")
            {
                // 3 fixed stars (force name + optionally force stats/number)
                players.Add(CreatePlayerForClub(
                    club, PlayerPosition.RB, countries, usedShirtNumbers[club.Id],
                    valuationPolicy,
                    forcedName: "Robert Apostol",
                    forcedStats: CreateStarStatsFor(PlayerPosition.RB)));

                players.Add(CreatePlayerForClub(
                    club, PlayerPosition.ST, countries, usedShirtNumbers[club.Id],
                    valuationPolicy,
                    forcedName: "Xander Detruyer",
                    forcedStats: CreateStarStatsFor(PlayerPosition.ST)));

                players.Add(CreatePlayerForClub(
                    club, PlayerPosition.LW, countries, usedShirtNumbers[club.Id],
                    valuationPolicy,
                    forcedName: "Samuel Ojeda",
                    forcedNumber: 10,
                    forcedStats: CreateStarStatsFor(PlayerPosition.LW)));

                var remainingCount = playersPerClub - 3;
                var positionDistribution = GeneratePositionDistribution(remainingCount);

                foreach (var position in positionDistribution)
                {
                    string? nameToUse = friendQueue.Count > 0 ? friendQueue.Dequeue() : null;

                    players.Add(CreatePlayerForClub(
                        club, position, countries, usedShirtNumbers[club.Id],
                        valuationPolicy,
                        forcedName: nameToUse));
                }
            }
            else
            {
                var positionDistribution = GeneratePositionDistribution(playersPerClub);
                foreach (var position in positionDistribution)
                {
                    players.Add(CreatePlayerForClub(
                        club, position, countries, usedShirtNumbers[club.Id],
                        valuationPolicy));
                }
            }
        }

        await db.Players.AddRangeAsync(players);
        await db.SaveChangesAsync();

        // Update player count for each club
        await UpdateClubPlayerCounts(db, clubs);
    }

    private static async Task UpdateClubPlayerCounts(DomainContextBase db, List<Club> clubs)
    {
        // Get player counts grouped by club
        var playerCounts = await db.Players
            .GroupBy(p => p.CurrentClubId)
            .Select(g => new { ClubId = g.Key, Count = g.Count() })
            .ToListAsync();

        // Update each club's player count
        foreach (var club in clubs)
        {
            var count = playerCounts.FirstOrDefault(pc => pc.ClubId == club.Id)?.Count ?? 0;
            club.SetPlayerCount(count);
        }

        await db.SaveChangesAsync();
    }

    private static List<PlayerPosition> GeneratePositionDistribution(int totalPlayers)
    {
        var positions = new List<PlayerPosition>();

        // 3 GK
        for (int i = 0; i < 3 && positions.Count < totalPlayers; i++)
            positions.Add(PlayerPosition.GK);

        // defenders
        var defenderCount = Math.Min(9, totalPlayers - positions.Count);
        for (int i = 0; i < defenderCount; i++)
            positions.Add(PlayerNamePools.DefenderPositions[_random.Next(PlayerNamePools.DefenderPositions.Length)]);

        // midfielders
        var midfielderCount = Math.Min(9, totalPlayers - positions.Count);
        for (int i = 0; i < midfielderCount; i++)
            positions.Add(PlayerNamePools.MidfieldPositions[_random.Next(PlayerNamePools.MidfieldPositions.Length)]);

        // fill with forwards
        while (positions.Count < totalPlayers)
            positions.Add(PlayerNamePools.ForwardPositions[_random.Next(PlayerNamePools.ForwardPositions.Length)]);

        return positions;
    }

    private static Player CreatePlayerForClub(
        Club club,
        PlayerPosition position,
        List<Country> countries,
        HashSet<int> usedShirtNumbers,
        IPlayerValuationPolicy valuationPolicy,
        string? forcedName = null,
        int? forcedNumber = null,
        PlayerStats? forcedStats = null)
    {
        // ---- name + nationality
        string fullName;
        Country nationality;

        if (!string.IsNullOrWhiteSpace(forcedName))
        {
            fullName = forcedName;

            // Force Belgium for Howest/friends
            var belgiumTemplate = countries.FirstOrDefault(c => c.IsoCode == "BE") ?? countries.First();
            nationality = Country.Create(belgiumTemplate.Name, belgiumTemplate.IsoCode);
        }
        else
        {
            var firstName = PlayerNamePools.FirstNames[_random.Next(PlayerNamePools.FirstNames.Length)];
            var lastName = PlayerNamePools.LastNames[_random.Next(PlayerNamePools.LastNames.Length)];
            fullName = $"{firstName} {lastName}";

            var countryTemplate = countries[_random.Next(countries.Count)];
            nationality = Country.Create(countryTemplate.Name, countryTemplate.IsoCode);
        }

        // ---- shirt number
        int shirtNumber;
        if (forcedNumber.HasValue)
        {
            shirtNumber = forcedNumber.Value;
            usedShirtNumbers.Add(shirtNumber);
        }
        else
        {
            shirtNumber = GetUniqueShirtNumber(usedShirtNumbers, position);
        }

        // ---- physical
        int heightCm = position == PlayerPosition.GK ? _random.Next(185, 200) : _random.Next(168, 195);
        int weightKg = _random.Next(65, 90);
        var preferredFoot = PlayerNamePools.FeetOptions[_random.Next(PlayerNamePools.FeetOptions.Length)];
        var secondaryPosition = _random.Next(100) < 30 ? GetRelatedPosition(position) : null;

        // ---- age
        int ageYears = !string.IsNullOrWhiteSpace(forcedName) ? _random.Next(18, 25) : _random.Next(17, 36);
        var dateOfBirth = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-ageYears));

        // ---- contract
        var contractStart = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-_random.Next(0, 3)));
        int contractDurationSeasons = _random.Next(1, 6);
        var contractEnd = contractStart.AddYears(contractDurationSeasons);

        int trainingLevel = _random.Next(1, 11);
        string faceUrl = $"images/faces/player_{_random.Next(1, 1000)}.png";
        bool isOnTransferList = _random.Next(100) < 5;

        // Create PlayerInformation first
        var playerInformation = PlayerInformation.Create(
            fullName: fullName,
            faceUrl: faceUrl,
            dateOfBirth: dateOfBirth,
            nationality: nationality,
            heightCm: heightCm,
            weightKg: weightKg,
            preferredFoot: preferredFoot,
            naturalPosition: position,
            secondaryPosition: secondaryPosition
        );

        // IMPORTANT: MarketValue + Overall are computed INSIDE Player.Create now.
        // If you pass forcedStats, you "lock" quality for star players.
        return Player.Create(
            information: playerInformation,
            currentClubId: club.Id,
            clubTier: club.Tier,
            contractDurationSeasons: contractDurationSeasons,
            contractStart: contractStart,
            contractEnd: contractEnd,
            shirtNumber: shirtNumber,
            valuationPolicy: valuationPolicy,
            trainingLevel: trainingLevel,
            isOnTransferList: isOnTransferList,
            forcedStats: forcedStats
        );
    }

    private static PlayerStats CreateStarStatsFor(PlayerPosition pos)
    {
        // Keep these high so valuation gives “real” star prices, but still inside 40..99
        int Clamp(int x) => Math.Clamp(x, 40, 99);

        return pos switch
        {
            PlayerPosition.ST or PlayerPosition.CF or PlayerPosition.LF or PlayerPosition.RF => PlayerStats.Create(
                attacking: Clamp(_random.Next(86, 97)),
                defending: Clamp(_random.Next(45, 65)),
                passing: Clamp(_random.Next(70, 88)),
                dribbling: Clamp(_random.Next(80, 95)),
                pace: Clamp(_random.Next(82, 96)),
                stamina: Clamp(_random.Next(70, 90)),
                goalkeeping: Clamp(_random.Next(40, 55)),
                mental: Clamp(_random.Next(78, 92))
            ),

            PlayerPosition.LW or PlayerPosition.RW or PlayerPosition.LM or PlayerPosition.RM => PlayerStats.Create(
                attacking: Clamp(_random.Next(78, 92)),
                defending: Clamp(_random.Next(50, 70)),
                passing: Clamp(_random.Next(70, 88)),
                dribbling: Clamp(_random.Next(82, 96)),
                pace: Clamp(_random.Next(84, 97)),
                stamina: Clamp(_random.Next(72, 92)),
                goalkeeping: Clamp(_random.Next(40, 55)),
                mental: Clamp(_random.Next(74, 90))
            ),

            PlayerPosition.RB or PlayerPosition.LB or PlayerPosition.RWB or PlayerPosition.LWB => PlayerStats.Create(
                attacking: Clamp(_random.Next(62, 78)),
                defending: Clamp(_random.Next(82, 95)),
                passing: Clamp(_random.Next(70, 86)),
                dribbling: Clamp(_random.Next(65, 82)),
                pace: Clamp(_random.Next(78, 94)),
                stamina: Clamp(_random.Next(78, 94)),
                goalkeeping: Clamp(_random.Next(40, 55)),
                mental: Clamp(_random.Next(75, 90))
            ),

            _ => PlayerStats.Create(
                attacking: Clamp(_random.Next(70, 88)),
                defending: Clamp(_random.Next(70, 88)),
                passing: Clamp(_random.Next(70, 88)),
                dribbling: Clamp(_random.Next(70, 88)),
                pace: Clamp(_random.Next(70, 88)),
                stamina: Clamp(_random.Next(70, 88)),
                goalkeeping: Clamp(_random.Next(40, 60)),
                mental: Clamp(_random.Next(70, 88))
            )
        };
    }

    private static int GetUniqueShirtNumber(HashSet<int> usedNumbers, PlayerPosition position)
    {
        List<int> preferredNumbers = position switch
        {
            PlayerPosition.GK => new List<int> { 1, 13, 25, 12, 30 },

            PlayerPosition.CB or PlayerPosition.LB or PlayerPosition.RB or PlayerPosition.LWB or PlayerPosition.RWB =>
                new List<int> { 2, 3, 4, 5, 6, 15, 23, 24, 26 },

            PlayerPosition.CDM or PlayerPosition.CM or PlayerPosition.CAM =>
                new List<int> { 6, 8, 10, 16, 18, 20, 22 },

            PlayerPosition.LM or PlayerPosition.RM or PlayerPosition.LW or PlayerPosition.RW =>
                new List<int> { 7, 11, 17, 19, 21 },

            PlayerPosition.ST or PlayerPosition.CF or PlayerPosition.LF or PlayerPosition.RF =>
                new List<int> { 9, 10, 11, 14, 18 },

            _ => new List<int>()
        };

        foreach (var num in preferredNumbers)
        {
            if (!usedNumbers.Contains(num))
            {
                usedNumbers.Add(num);
                return num;
            }
        }

        for (int i = 1; i <= 99; i++)
        {
            if (!usedNumbers.Contains(i))
            {
                usedNumbers.Add(i);
                return i;
            }
        }

        // fallback (should never happen)
        int fallback = _random.Next(100, 999);
        usedNumbers.Add(fallback);
        return fallback;
    }

    private static PlayerPosition? GetRelatedPosition(PlayerPosition primary)
        => primary switch
        {
            PlayerPosition.CB => _random.Next(2) == 0 ? PlayerPosition.CDM : PlayerPosition.RB,
            PlayerPosition.LB => PlayerPosition.LWB,
            PlayerPosition.RB => PlayerPosition.RWB,
            PlayerPosition.LWB => PlayerPosition.LB,
            PlayerPosition.RWB => PlayerPosition.RB,
            PlayerPosition.CDM => _random.Next(2) == 0 ? PlayerPosition.CM : PlayerPosition.CB,
            PlayerPosition.CM => _random.Next(2) == 0 ? PlayerPosition.CDM : PlayerPosition.CAM,
            PlayerPosition.CAM => PlayerPosition.CM,
            PlayerPosition.LM => PlayerPosition.LW,
            PlayerPosition.RM => PlayerPosition.RW,
            PlayerPosition.LW => PlayerPosition.LM,
            PlayerPosition.RW => PlayerPosition.RM,
            PlayerPosition.CF => PlayerPosition.ST,
            PlayerPosition.ST => PlayerPosition.CF,
            PlayerPosition.LF => PlayerPosition.LW,
            PlayerPosition.RF => PlayerPosition.RW,
            _ => null
        };
}
