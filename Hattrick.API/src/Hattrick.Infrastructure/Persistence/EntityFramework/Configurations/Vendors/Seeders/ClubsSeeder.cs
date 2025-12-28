using Hattrick.Domain.Clubs;
using Hattrick.Domain.World;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Vendors.Seeders;

public static class ClubsSeeder
{
    private const int TotalClubsPerLeague = 15; // should be dynamically reasigned based on max clubs per league
    
    private static readonly List<Tier> TierPattern =
    [
        Tier.SS, Tier.SS,
        Tier.S, Tier.S, Tier.S,
        Tier.A, Tier.A, Tier.A, Tier.A,
        Tier.B, Tier.B, Tier.B,
        Tier.C, Tier.C,
        Tier.D
    ];
    
    public static async Task<List<Club>> SeedClubsAsync(
        DomainContextBase db,
        List<League> leagues)
    {
        if (await db.Clubs.AnyAsync())
            return await db.Clubs.ToListAsync();
    
        var leaguesByShort = leagues.ToDictionary(l => l.ShortName);
    
        var clubs = new List<Club>();
    
        var england = leaguesByShort["EN"];
        var spain   = leaguesByShort["ES"];
        var italy   = leaguesByShort["IT"];
        var germany = leaguesByShort["GE"];
        var france  = leaguesByShort["FR"];
        var belgium = leaguesByShort["BE"];
    
        clubs.AddRange(CreateClubsForLeague(
            england, maxClubs: 12, ClubNamePools.EnglandClubNames));
    
        clubs.AddRange(CreateClubsForLeague(
            spain, maxClubs: 12, ClubNamePools.SpainClubNames));
    
        clubs.AddRange(CreateClubsForLeague(
            italy, maxClubs: 10, ClubNamePools.ItalyClubNames));
    
        clubs.AddRange(CreateClubsForLeague(
            germany, maxClubs: 10, ClubNamePools.GermanyClubNames));
    
        clubs.AddRange(CreateClubsForLeague(
            france, maxClubs: 10, ClubNamePools.FranceClubNames));
    
        clubs.AddRange(CreateClubsForLeague(
            belgium, maxClubs: 8, ClubNamePools.BelgiumClubNames));
    
        await db.Clubs.AddRangeAsync(clubs);
        await db.SaveChangesAsync();
    
        return clubs;
    }
    
    private static IEnumerable<Club> CreateClubsForLeague(
        League league,
        int maxClubs,
        string[] namePool)
    {
        string howestCustomTeam = "Howest FC";
        List<Club> clubs = new List<Club>();
    
        
        if (namePool is null || namePool.Length == 0)
            throw new InvalidOperationException($"Name pool is empty for league {league.ShortName}");

        if (TierPattern.Count < TotalClubsPerLeague)
            throw new InvalidOperationException(
                $"TierPattern has {TierPattern.Count} items but TotalClubsPerLeague is {TotalClubsPerLeague}");

        var clubs = new List<Club>();

        for (int i = 0; i < maxClubs; i++)
        {
            string clubName = namePool.Length >= TotalClubsPerLeague
                ? namePool[i]
                : namePool[i % namePool.Length];

            if (clubName == "Howest FC")
            {
                string shieldUrl = $"images/shields/{league.Country.Name}/{league.ShortName}100.png";

                var club = Club.Create(
                    name: "Howest FC",
                    shieldUrl: shieldUrl,
                    leagueId: league.Id,
                    tier: Tier.SS,
                    tShirtColor: "#1f77b4",
                    stadiumName: "Howest FC Stadium",
                    isBackgroundClub: false,
                    setupPolicy: new DefaultClubSetupPolicy()
                );

                clubs.Add(club);
                continue;
            }

            bool isBackground = i >= maxClubs;
            Tier tier = TierPattern[i];

            int colorIndex = Math.Abs(HashCode.Combine(league.ShortName, i)) % ClubNamePools.ShirtColors.Length;
            string shirtColor = ClubNamePools.ShirtColors[colorIndex];

            string shieldUrl2 = $"images/shields/{league.Country.Name}/{league.ShortName}{i + 1}.png";
            string stadiumName = $"{clubName} Stadium";

            var club2 = Club.Create(
                name: clubName,
                shieldUrl: shieldUrl2,
                leagueId: league.Id,
                tier: tier,
                tShirtColor: shirtColor,
                stadiumName: stadiumName,
                isBackgroundClub: isBackground,
                setupPolicy: new DefaultClubSetupPolicy()
            );

            clubs.Add(club2);
        }

        return clubs;
    }
}
