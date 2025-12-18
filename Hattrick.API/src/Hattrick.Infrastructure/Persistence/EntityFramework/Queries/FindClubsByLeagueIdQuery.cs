using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Queries;

public sealed class FindClubsByLeagueIdQuery(QueryContextBase context) : IFindClubsByLeagueIdQuery
{
    public async Task<IReadOnlyList<ClubData>> Fetch(string leagueId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(leagueId))
            return Array.Empty<ClubData>();

        // Your ClubData has Players navigation; if you want them, Include.
        // If you only want club list (faster), remove Include.
        return await context.Clubs
            .AsNoTracking()
            .Where(c => c.LeagueId == leagueId)
            .OrderBy(c => c.Name)
            .ToListAsync(ct);
    }
}