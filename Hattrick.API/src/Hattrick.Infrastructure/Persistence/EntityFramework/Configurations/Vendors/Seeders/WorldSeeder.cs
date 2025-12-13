using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Vendors.Seeders;

public static class WorldSeeder
{
    public static async Task SeedAsync(DomainContextBase db)
    {
        // Idempotent coordinator
        var countries = await CountriesSeeder.SeedAsync(db);
        var leagues   = await LeaguesSeeder.SeedLeaguesAsync(db, countries);
        var clubs     = await ClubsSeeder.SeedAsync(db, countries, leagues);

        // For now: only SS-tier playable clubs → 25 players each (test)
        await PlayersSeeder.SeedPlayersForAllClubsAsync(db, playersPerClub: 25);
    }
}