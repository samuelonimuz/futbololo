using Hattrick.Domain.Leagues;
using Hattrick.Domain.Shared;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Vendors.Seeders;

public class LeaguesSeeder
{
    public static async Task<List<League>> SeedLeaguesAsync(
        DomainContextBase db,
        List<Country> countries)
    {
        if (await db.Leagues.AnyAsync())
            return await db.Leagues.ToListAsync();
    
        var countryByName = countries.ToDictionary(c => c.Name);
        
        var leagues = new List<League>
        {
            League.Create(
                "Kings & Queens Division",
                "EN",
                countryByName["England"],
                DifficultyLevel.Hard,
                LeagueType.League,
                12, 2, 2
            ),
            League.Create(
                "Siesta Superliga",
                "ES",
                countryByName["Spain"],
                DifficultyLevel.Hard,
                LeagueType.League,
                12, 2, 2
            ),
            League.Create(
                "Pasta Power League",
                "IT",
                countryByName["Italy"],
                DifficultyLevel.Medium,
                LeagueType.League,
                10, 1, 2
            ),
            League.Create(
                "Croissant Championship",
                "FR",
                countryByName["France"],
                DifficultyLevel.Medium,
                LeagueType.League,
                10, 1, 2
            ),
            League.Create(
                "Bratwurst Bundesliga",
                "GE",
                countryByName["Germany"],
                DifficultyLevel.Medium,
                LeagueType.League,
                10, 1, 2
            ),
            League.Create(
                "Howest League",
                "BE",
                countryByName["Belgium"],
                DifficultyLevel.Easy,
                LeagueType.League,
                8, 1, 2
            )
        };
    
        db.Leagues.AddRange(leagues);
        await db.SaveChangesAsync();
        
        return leagues;
    }
}