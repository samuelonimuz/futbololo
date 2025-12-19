using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.World;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Queries;

public class FindStandingsByLeagueIdQuery(DomainContextBase context): IFindStandingsByLeagueIdQuery
{
    public async Task<List<TableEntryData>?> Fetch(string leagueId)
    {
        var leagueIdValue = new LeagueId(leagueId); 

        var season = await context.Seasons
            // 2. Compare the object directly; EF Core uses the ValueConverter defined in your configuration
            .Where(s => s.LeagueId.Equals(leagueIdValue)) 
            .OrderByDescending(s => s.StartYear)
            .FirstOrDefaultAsync();

        if (season == null) return null;

        return season.TableEntries.Select(e => new TableEntryData{
            LeagueId = season.LeagueId.Value,
            ClubId = e.ClubId.Value,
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