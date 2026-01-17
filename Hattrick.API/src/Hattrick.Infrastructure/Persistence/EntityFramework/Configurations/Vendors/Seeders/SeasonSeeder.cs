using Hattrick.Application.Services;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Leagues;
using Hattrick.Domain.Seasons;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Vendors.Seeders;

public class SeasonSeeder
{
    public static async Task SeedSeasonsAsync(DomainContextBase db, List<League> leagues, List<Club> allClubs)
    {
        if (await db.Seasons.AnyAsync())
            return;
        var seasons = new List<Season>();
        int currentYear = DateTime.Now.Year;
        
        // Get all clubs from database grouped by league
        var clubsByLeague = allClubs.GroupBy(c => c.LeagueId).ToDictionary(g => g.Key, g => g.ToList());
        
        foreach (var league in leagues)
        {
            // Create current season (2024-2025) for each league
            var season = await CreateSeasonForLeagueAsync(db, league, currentYear, clubsByLeague);
            if (season != null)
            {
                seasons.Add(season);
            }
        }
        
        await db.Seasons.AddRangeAsync(seasons);
        await db.SaveChangesAsync();
    }
    
    private static async Task<Season?> CreateSeasonForLeagueAsync(
        DomainContextBase db, 
        League league, 
        int startYear,
        Dictionary<LeagueId, List<Club>> clubsByLeague)
    {
        // Get clubs for this league
        if (!clubsByLeague.TryGetValue(league.Id, out var clubs))
            return null;

        // Filter to only real clubs (not background clubs) up to MaxTeams
        var participatingClubs = clubs
            .Where(c => !c.IsBackgroundClub)
            .Take(league.MaxTeams)
            .ToList();

        if (participatingClubs.Count == 0)
            return null;
    
        List<ClubId> participatingClubIds = participatingClubs.Select(c => c.Id).ToList();

        // Create empty fixtures list (will be populated later by fixture scheduling)
        var fixtures = FixtureSchedulingService.GenerateFixtures(participatingClubIds);
    
        // Add matches to their table
        await db.Matches.AddRangeAsync(fixtures);

        // Create season
        var season = Season.Create(league.Id, startYear, fixtures.Select(m => m.Id).ToList());

        // Register clubs to create table entries
        var clubIds = participatingClubs.Select(c => c.Id).ToList();
        season.RegisterClubs(clubIds);

        return season;
    }
}