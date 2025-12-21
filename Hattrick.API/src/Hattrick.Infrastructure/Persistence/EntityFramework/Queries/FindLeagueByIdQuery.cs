using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Queries;

public class FindLeagueByIdQuery(
    QueryContextBase context
) : IFindLeagueByIdQuery
{
    public async Task<LeagueData?> Fetch(string leagueId)
    {
        return await context.Leagues.Where(league => league.Id == leagueId).FirstOrDefaultAsync();
    }
}