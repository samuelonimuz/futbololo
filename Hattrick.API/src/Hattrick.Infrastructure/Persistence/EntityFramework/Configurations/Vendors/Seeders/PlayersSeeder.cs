using Hattrick.Domain.Clubs;
using Hattrick.Domain.Players;
using Hattrick.Domain.World;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Vendors.Seeders;

public static class PlayersSeeder
{
    private static readonly Random _random = new Random();
    
    public static async Task SeedPlayersForAllClubsAsync(
    DomainContextBase db,
    List<Country> countries,
    List<Club> clubs,
    int playersPerClub = 25)
{
    if (await db.Players.AnyAsync())
        return;

    var players = new List<Player>();
    var usedShirtNumbers = new Dictionary<ClubId, HashSet<int>>();

    // Queue of specific names to use for the first few "filler" spots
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
            // --- 1. Create the 3 Fixed Stars (Specific Positions) ---
            players.Add(CreatePlayerForClub(club, PlayerPosition.RB, countries, usedShirtNumbers[club.Id], forcedName: "Robert Apostol"));
            players.Add(CreatePlayerForClub(club, PlayerPosition.ST, countries, usedShirtNumbers[club.Id], forcedName: "Xander Detruyer"));
            players.Add(CreatePlayerForClub(club, PlayerPosition.LW, countries, usedShirtNumbers[club.Id], forcedName: "Samuel Ojeda", forcedNumber: 10));

            // --- 2. Fill the rest (Friends first, then Random) ---
            
            // Calculate remaining spots (e.g. 25 - 3 = 22)
            var remainingCount = playersPerClub - 3;
            
            // Get positions for everyone else
            var positionDistribution = GeneratePositionDistribution(remainingCount);

            foreach (var position in positionDistribution)
            {
                string? nameToUse = null;

                // If we still have friends in the queue, use one.
                if (friendQueue.Count > 0)
                {
                    nameToUse = friendQueue.Dequeue();
                }
                // Else: nameToUse stays null, triggering standard random names.

                var player = CreatePlayerForClub(club, position, countries, usedShirtNumbers[club.Id], forcedName: nameToUse);
                players.Add(player);
            }
        }
        else
        {
            // --- Standard Logic for other clubs ---
            var positionDistribution = GeneratePositionDistribution(playersPerClub);
            foreach (var position in positionDistribution)
            {
                var player = CreatePlayerForClub(club, position, countries, usedShirtNumbers[club.Id]);
                players.Add(player);
            }
        }
    }

    await db.Players.AddRangeAsync(players);
    await db.SaveChangesAsync();
}
    private static List<PlayerPosition> GeneratePositionDistribution(int totalPlayers)
    {
        var positions = new List<PlayerPosition>();
        
        // Typical squad composition:
        // 3 goalkeepers
        for (int i = 0; i < 3 && positions.Count < totalPlayers; i++)
            positions.Add(PlayerPosition.GK);
        
        // 8-9 defenders (mix of CB, LB, RB, wingbacks)
        var defenderCount = Math.Min(9, totalPlayers - positions.Count);
        for (int i = 0; i < defenderCount; i++)
            positions.Add(PlayerNamePools.DefenderPositions[_random.Next(PlayerNamePools.DefenderPositions.Length)]);
        
        // 8-9 midfielders
        var midfielderCount = Math.Min(9, totalPlayers - positions.Count);
        for (int i = 0; i < midfielderCount; i++)
            positions.Add(PlayerNamePools.MidfieldPositions[_random.Next(PlayerNamePools.MidfieldPositions.Length)]);
        
        // Fill remaining with forwards
        while (positions.Count < totalPlayers)
            positions.Add(PlayerNamePools.ForwardPositions[_random.Next(PlayerNamePools.ForwardPositions.Length)]);
        
        return positions;
    }

    private static Player CreatePlayerForClub(
    Club club,
    PlayerPosition position,
    List<Country> countries,
    HashSet<int> usedShirtNumbers,
    string? forcedName = null,   // Optional: Force a specific name
    int? forcedNumber = null)    // Optional: Force a specific shirt number
{
    string firstName;
    string lastName;
    Country nationality;
    int overallRating;
    
    // 1. Handle Name Generation
    if (!string.IsNullOrEmpty(forcedName))
    {
        // Split the provided full name into First and Last
        var nameParts = forcedName.Split(' ');
        firstName = nameParts[0];
        // Join the rest in case of "Matthias de waele" -> "de waele"
        lastName = nameParts.Length > 1 ? string.Join(" ", nameParts.Skip(1)) : "";
        
        // Force Belgian nationality for Howest players
        var belgium = countries.FirstOrDefault(c => c.IsoCode == "BE") ?? countries.First();
        nationality = Country.Create(belgium.Name, belgium.IsoCode);
        
        // Boost stats for Howest players
        overallRating = _random.Next(80, 95); 
    }
    else
    {
        // Random Name
        firstName = PlayerNamePools.FirstNames[_random.Next(PlayerNamePools.FirstNames.Length)];
        lastName = PlayerNamePools.LastNames[_random.Next(PlayerNamePools.LastNames.Length)];
        
        // Random Nationality & Rating
        var countryTemplate = countries[_random.Next(countries.Count)];
        nationality = Country.Create(countryTemplate.Name, countryTemplate.IsoCode);
        overallRating = GenerateOverallRating(club.Tier, position);
    }

    string fullName = $"{firstName} {lastName}";

    // 2. Handle Shirt Number
    int shirtNumber;
    if (forcedNumber.HasValue)
    {
        shirtNumber = forcedNumber.Value;
        usedShirtNumbers.Add(shirtNumber); // Mark as taken
    }
    else
    {
        shirtNumber = GetUniqueShirtNumber(usedShirtNumbers, position);
    }

    // --- The rest acts as standard generation ---

    int heightCm = position == PlayerPosition.GK ? _random.Next(185, 200) : _random.Next(168, 195);
    int weightKg = _random.Next(65, 90);
    PreferredFoot preferredFoot = PlayerNamePools.FeetOptions[_random.Next(PlayerNamePools.FeetOptions.Length)];
    
    PlayerPosition? secondaryPosition = _random.Next(100) < 30 ? GetRelatedPosition(position) : null;
    
    // Age
    int ageYears = !string.IsNullOrEmpty(forcedName) ? _random.Next(18, 25) : _random.Next(17, 36);
    DateOnly dateOfBirth = DateOnly.FromDateTime(DateTime.Now.AddYears(-ageYears));
    
    // Contract
    DateOnly contractStart = DateOnly.FromDateTime(DateTime.Now.AddYears(-_random.Next(0, 3)));
    int contractDurationSeasons = _random.Next(1, 6);
    DateOnly contractEnd = contractStart.AddYears(contractDurationSeasons);
    
    decimal marketValue = CalculateMarketValue(overallRating, ageYears);
    int trainingLevel = _random.Next(1, 11);
    string faceUrl = $"faces/player_{_random.Next(1, 1000)}.png";
    bool isOnTransferList = _random.Next(100) < 5;
    
    return Player.Create(
        fullName: fullName,
        faceUrl: faceUrl,
        dateOfBirth: dateOfBirth,
        nationality: nationality,
        heightCm: heightCm,
        weightKg: weightKg,
        preferredFoot: preferredFoot,
        naturalPosition: position,
        secondaryPosition: secondaryPosition,
        currentClubId: club.Id,
        overallRating: overallRating,
        contractDurationSeasons: contractDurationSeasons,
        contractStart: contractStart,
        contractEnd: contractEnd,
        marketValue: marketValue,
        shirtNumber: shirtNumber,
        trainingLevel: trainingLevel,
        isOnTransferList: isOnTransferList
    );
}
    private static int GenerateOverallRating(Tier tier, PlayerPosition position)
    {
        // Base rating ranges by tier
        int minRating = tier switch
        {
            Tier.SS => 78,
            Tier.S  => 72,
            Tier.A  => 65,
            Tier.B  => 58,
            Tier.C  => 52,
            Tier.D  => 45,
            _       => 50
        };
        
        int maxRating = tier switch
        {
            Tier.SS => 92,
            Tier.S  => 85,
            Tier.A  => 78,
            Tier.B  => 70,
            Tier.C  => 63,
            Tier.D  => 56,
            _       => 60
        };
        
        return _random.Next(minRating, maxRating + 1);
    }

    private static decimal CalculateMarketValue(int overallRating, int age)
    {
        // Base value from rating
        decimal baseValue = overallRating switch
        {
            >= 85 => _random.Next(40_000_000, 100_000_000),
            >= 80 => _random.Next(20_000_000, 50_000_000),
            >= 75 => _random.Next(10_000_000, 25_000_000),
            >= 70 => _random.Next(5_000_000, 15_000_000),
            >= 65 => _random.Next(2_000_000, 8_000_000),
            >= 60 => _random.Next(500_000, 3_000_000),
            >= 55 => _random.Next(200_000, 1_000_000),
            _     => _random.Next(50_000, 500_000)
        };
        
        // Age multiplier (peak value at 24-28 years old)
        decimal ageMultiplier = age switch
        {
            <= 20 => 1.2m,  // Young talent premium
            <= 23 => 1.3m,
            <= 28 => 1.0m,  // Peak years
            <= 30 => 0.8m,
            <= 32 => 0.6m,
            _     => 0.4m   // Veteran discount
        };
        
        return Math.Round(baseValue * ageMultiplier, 0);
    }

    private static int GetUniqueShirtNumber(HashSet<int> usedNumbers, PlayerPosition position)
    {
        // Preferred numbers by position
        List<int> preferredNumbers = position switch
        {
            PlayerPosition.GK => new List<int> { 1, 13, 25, 12, 30 },
            PlayerPosition.CB or PlayerPosition.LB or PlayerPosition.RB => 
                new List<int> { 2, 3, 4, 5, 6, 15, 23, 24, 26 },
            PlayerPosition.CDM or PlayerPosition.CM or PlayerPosition.CAM => 
                new List<int> { 6, 8, 10, 16, 18, 20, 22 },
            PlayerPosition.LM or PlayerPosition.RM or PlayerPosition.LW or PlayerPosition.RW => 
                new List<int> { 7, 11, 17, 19, 21 },
            PlayerPosition.ST or PlayerPosition.CF => 
                new List<int> { 9, 10, 11, 14, 18 },
            _ => new List<int>()
        };
        
        // Try preferred numbers first
        foreach (var num in preferredNumbers)
        {
            if (!usedNumbers.Contains(num))
            {
                usedNumbers.Add(num);
                return num;
            }
        }
        
        // Fall back to any available number (1-99)
        for (int i = 1; i <= 99; i++)
        {
            if (!usedNumbers.Contains(i))
            {
                usedNumbers.Add(i);
                return i;
            }
        }
        
        // Edge case: if somehow all numbers are taken, use a random high number
        return _random.Next(100, 999);
    }

    private static PlayerPosition? GetRelatedPosition(PlayerPosition primary)
    {
        return primary switch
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
}