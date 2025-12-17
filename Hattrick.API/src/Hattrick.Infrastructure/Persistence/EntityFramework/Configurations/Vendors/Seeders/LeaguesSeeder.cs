using Hattrick.Domain.World;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Vendors.Seeders;

public class LeaguesSeeder
{
    // public static async Task<List<League>> SeedLeaguesAsync(
    //     DomainContextBase db,
    //     List<Country> countries)
    // {
    //     if (await db.Leagues.AnyAsync())
    //         return await db.Leagues.ToListAsync();
    //
    //     var countryByName = countries.ToDictionary(c => c.Name);
    //     
    //     var leagues = new List<League>
    //     {
    //         League.Create(
    //             "English League",
    //             "ENG1",
    //             countryByName["England"].Id,   // CountryId from the saved entity
    //             DifficultyLevel.Hard,
    //             LeagueType.League,
    //             12, 2, 2
    //         ),
    //         League.Create(
    //             "Spanish League",
    //             "ESP1",
    //             countryByName["Spain"].Id,
    //             DifficultyLevel.Hard,
    //             LeagueType.League,
    //             12, 2, 2
    //         ),
    //         League.Create(
    //             "Italian League",
    //             "ITA1",
    //             countryByName["Italy"].Id,
    //             DifficultyLevel.Medium,
    //             LeagueType.League,
    //             10, 1, 2
    //         ),
    //         League.Create(
    //             "French League",
    //             "FRA1",
    //             countryByName["France"].Id,
    //             DifficultyLevel.Medium,
    //             LeagueType.League,
    //             10, 1, 2
    //         ),
    //         League.Create(
    //             "German League",
    //             "GER1",
    //             countryByName["Germany"].Id,
    //             DifficultyLevel.Medium,
    //             LeagueType.League,
    //             10, 1, 2
    //         ),
    //         League.Create(
    //             "Belgian League",
    //             "BEL1",
    //             countryByName["Belgium"].Id,
    //             DifficultyLevel.Easy,
    //             LeagueType.League,
    //             8, 1, 2
    //         )
    //     };
    //
    //     db.Leagues.AddRange(leagues);
    //     await db.SaveChangesAsync();
    //     
    //     return leagues;
    // }
}