using Hattrick.Domain.Clubs;
using Hattrick.Domain.Players;
using Hattrick.Domain.World;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Vendors.Seeders;

public static class PlayersSeeder
{
    public static async Task SeedPlayersForAllClubsAsync(
        DomainContextBase db,
        int playersPerClub = 25)
    {
        // 1) Get tracked clubs from DB
        var clubs = await db.Clubs.ToListAsync();
        if (clubs.Count == 0) return;

        // 2) Load countryIds once
        var countryIds = await db.Countries.Select(c => c.Id).ToListAsync();
        if (countryIds.Count == 0) return;

        // 3) Existing player counts per club
        var existingCounts = await db.Players
            .GroupBy(p => p.CurrentClubId)
            .Select(g => new { ClubId = g.Key, Count = g.Count() })
            .ToListAsync();

        var existingByClub = existingCounts.ToDictionary(x => x.ClubId, x => x.Count);

        var playersToAdd = new List<Player>();
        var statsToAdd = new List<PlayerStats>();

        foreach (var club in clubs)
        {
            int existing = existingByClub.GetValueOrDefault(club.Id, 0);
            if (existing >= playersPerClub) continue;

            var random = new Random(HashCode.Combine(club.Id.Value));
            var positions = BuildPositionListForSquad(playersPerClub);

            var usedNumbers = new HashSet<int>(
                await db.Players
                    .Where(p => p.CurrentClubId == club.Id)
                    .Select(p => p.ShirtNumber)
                    .ToListAsync()
            );

            for (int i = existing; i < playersPerClub; i++)
            {
                var fullName = $"{PickRandom(PlayerNamePools.FirstNames, random)} {PickRandom(PlayerNamePools.LastNames, random)}";
                var faceUrl = $"faces/{club.Id.Value}_{i + 1}.png";

                var dob = RandomDob(18, 34, random);
                var nationalityId = PickRandom(countryIds, random);

                var height = random.Next(168, 201);
                var weight = random.Next(60, 96);

                var foot = PickRandom(PlayerNamePools.FeetOptions, random);
                var naturalPosition = positions[i];
                PlayerPosition? secondary = random.NextDouble() < 0.3
                    ? PickSecondaryPosition(naturalPosition, random)
                    : null;

                int shirtNumber = PickUniqueShirtNumber(usedNumbers, random);

                var contractStart = new DateOnly(2025, 7, 1);
                var contractEnd = contractStart.AddYears(3);
                
<<<<<<< HEAD
                // 1. Player aanmaken
=======
                // Stats worden automatisch gegenereerd door Player.Create()
>>>>>>> origin/main
                var player = Player.Create(
                    fullName: fullName,
                    faceUrl: faceUrl,
                    dateOfBirth: dob,
                    nationalityId: nationalityId,
                    heightCm: height,
                    weightKg: weight,
                    preferredFoot: foot,
                    naturalPosition: naturalPosition,
                    secondaryPosition: secondary,
                    currentClubId: club.Id,
                    overallRating: 0,
                    contractDurationSeasons: 3,
                    contractStart: contractStart,
                    contractEnd: contractEnd,
                    marketValue: 0m,
                    shirtNumber: shirtNumber
                );
                
<<<<<<< HEAD
                // Player.Create() maakt AL PlayerStats aan! 
                // Dus je hoeft geen extra stats te maken!
                // Alleen als Player.Create() dat niet doet, dan dit:
                
                // var stats = PlayerStats.Create(
                //     player.Id,
                //     attacking: 0,
                //     defending: 0,
                //     passing: 0,
                //     dribbling: 0,
                //     pace: 0,
                //     stamina: 0,
                //     goalkeeping: 0,
                //     mental: 0
                // );
                // statsToAdd.Add(stats);
                // player.AssignStats(stats);

                playersToAdd.Add(player);
            }
        }

        // ALLEEN Players opslaan (Stats worden via cascade opgeslagen)
        if (playersToAdd.Count > 0)
        {
            await db.Players.AddRangeAsync(playersToAdd);
            await db.SaveChangesAsync();
        }
=======
                playersToAdd.Add(player);
            }
        }
>>>>>>> origin/main

        // Verwijder deze: stats worden al opgeslagen via cascade
        // if (statsToAdd.Count > 0)
        // {
        //     await db.PlayerStats.AddRangeAsync(statsToAdd);
        //     await db.SaveChangesAsync();
        // }

        // Update PlayerCount on clubs
        var counts = await db.Players
            .GroupBy(p => p.CurrentClubId)
            .Select(g => new { ClubId = g.Key, Count = g.Count() })
            .ToListAsync();

        var countByClub = counts.ToDictionary(x => x.ClubId, x => x.Count);

        foreach (var club in clubs)
        {
            club.SetPlayerCount(countByClub.GetValueOrDefault(club.Id, 0));
        }

        await db.SaveChangesAsync();
    }

    private static T PickRandom<T>(IReadOnlyList<T> list, Random random)
        => list[random.Next(list.Count)];

    private static DateOnly RandomDob(int minAge, int maxAge, Random random)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        int age = random.Next(minAge, maxAge + 1);
        int year = today.Year - age;
        int month = random.Next(1, 13);
        int day = random.Next(1, DateTime.DaysInMonth(year, month) + 1);
        return new DateOnly(year, month, day);
    }

    private static List<PlayerPosition> BuildPositionListForSquad(int size)
    {
        if (size == 25)
        {
            return new List<PlayerPosition>
            {
                PlayerPosition.GK, PlayerPosition.GK,
                PlayerPosition.CB, PlayerPosition.CB, PlayerPosition.CB, PlayerPosition.CB,
                PlayerPosition.LB, PlayerPosition.RB, PlayerPosition.LWB, PlayerPosition.RWB,
                PlayerPosition.CM, PlayerPosition.CM, PlayerPosition.CM, PlayerPosition.CM,
                PlayerPosition.CDM, PlayerPosition.CDM, PlayerPosition.CAM, PlayerPosition.CAM,
                PlayerPosition.ST, PlayerPosition.ST, PlayerPosition.ST,
                PlayerPosition.LW, PlayerPosition.RW, PlayerPosition.CF, PlayerPosition.CF
            };
        }

        var list = new List<PlayerPosition>();
        while (list.Count < size) list.Add(PlayerPosition.CM);
        return list;
    }

    private static PlayerPosition? PickSecondaryPosition(PlayerPosition primary, Random random)
    {
        if (primary == PlayerPosition.GK) return null;

        if (PlayerNamePools.DefenderPositions.Contains(primary))
            return PickRandom(PlayerNamePools.DefenderPositions, random);

        if (PlayerNamePools.MidfieldPositions.Contains(primary))
            return PickRandom(PlayerNamePools.MidfieldPositions, random);

        return PickRandom(PlayerNamePools.ForwardPositions, random);
    }

    private static int PickUniqueShirtNumber(HashSet<int> used, Random random)
    {
        while (true)
        {
            int n = random.Next(1, 100);
            if (used.Add(n))
                return n;
        }
    }
}