using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.World;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Queries;

public class FindStandingsByLeagueIdQuery(QueryContextBase context): IFindStandingsByLeagueIdQuery
{

    public async Task<List<TableEntryData>?> Fetch(string leagueId, int year)
    {
        var season = await context.Seasons
            .Where(s => s.LeagueId == leagueId)
            .Where(s => s.StartYear == year)
            .OrderByDescending(s => s.StartYear)
            .FirstOrDefaultAsync();
        
        if (season == null) return null;
        
        var clubsInLeague = await context.Clubs
            .Where(c => c.LeagueId == leagueId)
            .ToDictionaryAsync(c => ClubId.Create(c.Id), c => c.Name);
        
        return season.TableEntries.Select(e => new TableEntryData{
            ClubId = e.ClubId,
            ClubName = clubsInLeague.GetValueOrDefault<ClubId, string>(ClubId.Create(e.ClubId), "Unknown Club"),
            Position = e.Position,
            Won = e.Won,
            Drawn = e.Drawn,
            Lost = e.Lost,
            GoalsFor = e.GoalsFor,
            GoalsAgainst = e.GoalsAgainst,
            Points = e.Points,
        }).ToList();
    }
}