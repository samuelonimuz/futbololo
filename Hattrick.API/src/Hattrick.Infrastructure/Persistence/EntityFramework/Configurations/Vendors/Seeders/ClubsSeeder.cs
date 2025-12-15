using Hattrick.Domain.Authentication;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.World;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Vendors.Seeders;

public static class ClubsSeeder
{
    // private const int TotalClubsPerLeague = 15;
    //
    // private static readonly List<Tier> TierPattern =
    // [
    //     Tier.SS, Tier.SS,
    //     Tier.S, Tier.S, Tier.S,
    //     Tier.A, Tier.A, Tier.A, Tier.A,
    //     Tier.B, Tier.B, Tier.B,
    //     Tier.C, Tier.C,
    //     Tier.D
    // ];
    //
    // public static async Task<List<Club>> SeedAsync(
    //     DomainContextBase db,
    //     List<Country> countries,
    //     List<League> leagues)
    // {
    //     if (await db.Clubs.AnyAsync())
    //         return await db.Clubs.ToListAsync();
    //
    //     var leaguesByShort = leagues.ToDictionary(l => l.ShortName);
    //     var countriesById  = countries.ToDictionary(c => c.Id);
    //
    //     var clubs = new List<Club>();
    //
    //     var england = leaguesByShort["ENG1"];
    //     var spain   = leaguesByShort["ESP1"];
    //     var italy   = leaguesByShort["ITA1"];
    //     var germany = leaguesByShort["GER1"];
    //     var france  = leaguesByShort["FRA1"];
    //     var belgium = leaguesByShort["BEL1"];
    //
    //     clubs.AddRange(CreateClubsForLeague(
    //         england, countriesById[england.CountryId], playableCount: 12, ClubNamePools.EnglandClubNames));
    //
    //     clubs.AddRange(CreateClubsForLeague(
    //         spain, countriesById[spain.CountryId], playableCount: 12, ClubNamePools.SpainClubNames));
    //
    //     clubs.AddRange(CreateClubsForLeague(
    //         italy, countriesById[italy.CountryId], playableCount: 10, ClubNamePools.ItalyClubNames));
    //
    //     clubs.AddRange(CreateClubsForLeague(
    //         germany, countriesById[germany.CountryId], playableCount: 10, ClubNamePools.GermanyClubNames));
    //
    //     clubs.AddRange(CreateClubsForLeague(
    //         france, countriesById[france.CountryId], playableCount: 10, ClubNamePools.FranceClubNames));
    //
    //     clubs.AddRange(CreateClubsForLeague(
    //         belgium, countriesById[belgium.CountryId], playableCount: 8, ClubNamePools.BelgiumClubNames));
    //
    //     await db.Clubs.AddRangeAsync(clubs);
    //     await db.SaveChangesAsync();
    //
    //     return clubs;
    // }
    //
    // private static IEnumerable<Club> CreateClubsForLeague(
    //     League league,
    //     Country country,
    //     int playableCount,
    //     string[] namePool)
    // {
    //     var clubs = new List<Club>();
    //
    //     for (int i = 0; i < TotalClubsPerLeague; i++)
    //     {
    //         bool isBackground = i >= playableCount;
    //         var tier          = TierPattern[i];
    //
    //         string clubName = namePool.Length >= TotalClubsPerLeague
    //             ? namePool[i]
    //             : namePool[i % namePool.Length];
    //
    //         int colorIndex   = Math.Abs(HashCode.Combine(league.ShortName, i)) % ClubNamePools.ShirtColors.Length;
    //         string shirtColor = ClubNamePools.ShirtColors[colorIndex];
    //
    //         string shieldUrl   = $"shields/{league.ShortName.ToLowerInvariant()}_{i + 1}.svg";
    //         string stadiumName = $"{clubName} Stadium";
    //         
    //
    //         var club = Club.Create(
    //             name: clubName,
    //             shieldUrl: shieldUrl,
    //             countryId: country.Id,
    //             leagueId: league.Id,
    //             tier: tier,
    //             tShirtColor: shirtColor,
    //             stadiumName: stadiumName,
    //             isBackgroundClub: isBackground,
    //             clubStats: new ClubStats());
    //
    //         clubs.Add(club);
    //     }
    //
    //     return clubs;
    // }
}