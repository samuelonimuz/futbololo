using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Vendors.Seeders;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Vendors.Seeders;

public static class WorldSeeder
{
    public static async Task SeedAsync(DomainContextBase db)
    {
        // var countries = await CountriesSeeder.SeedAsync(db);
        // var leagues   = await LeaguesSeeder.SeedLeaguesAsync(db, countries);
        // var clubs     = await ClubsSeeder.SeedAsync(db, countries, leagues);
        //
        // await PlayersSeeder.SeedPlayersForAllClubsAsync(db, playersPerClub: 25);

        // NEW:
        // await PlayerStatsSeeder.SeedAsync(db);
    }
}