using Hattrick.Domain.World;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Vendors.Seeders;

public static class CountriesSeeder
{
    // public static async Task<List<Country>> SeedAsync(DomainContextBase db)
    // {
    //     if (await db.Countries.AnyAsync())
    //         return await db.Countries.ToListAsync();
    //
    //     var countries = CountrySeedData.AllCountries.ToList();
    //
    //     db.Countries.AddRange(countries);
    //     await db.SaveChangesAsync();
    //
    //     return countries;
    // }
}