using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.World;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Queries;

public class FindStandingsByLeagueIdQuery(QueryContextBase context): IFindStandingsByLeagueIdQuery
{
    public async Task<List<TableEntryData>?> Fetch(string leagueId)
    {
        var matches = context.Matches.AsQueryable();
        var season = await context.Seasons
            .Where(s => s.LeagueId == leagueId)
            .OrderByDescending(s => s.StartYear)
            .FirstOrDefaultAsync();


        if (season == null) return null;

        return season.TableEntries.Select(e => new TableEntryData{
            ClubId = e.ClubId,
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