using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Queries;

public class FindLeagueByManagerIdQuery(
    QueryContextBase context
) : IFindLeagueByManagerIdQuery
{
    public async Task<LeagueData?> Fetch(string managerId)
    {
        string? leagueId = await context.Managers.Where(m => m.Id == managerId).Select(m => m.CurrentLeagueId).FirstOrDefaultAsync();
        return await context.Leagues.Where(league => league.Id == leagueId).FirstOrDefaultAsync();
    }
}