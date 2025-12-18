using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Expressions;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Vendors;


namespace Hattrick.Infrastructure.Persistence.EntityFramework.Queries;

public sealed class FindAllLeaguesQuery(
    QueryContextBase context
) : IFindAllLeaguesQuery
{
    private readonly QueryContextBase _context = context;

    public async Task<IReadOnlyList<LeagueData>> Fetch(
        CancellationToken ct = default
    )
    {
        return await _context.Leagues
            .AsNoTracking()
            .OrderBy(l => l.Name)
            .Select(l => new LeagueData(
                l.Id,
                l.Name,
                l.ShortName,
                l.CountryName,
                l.CountryCode,
                l.FlagUrl,
                l.DifficultyLevel.ToString(),
                l.Type.ToString(),
                l.MaxTeams,
                l.PromotionSlots,
                l.RelegationSlots
            ))
            .ToListAsync(ct);
    }
}