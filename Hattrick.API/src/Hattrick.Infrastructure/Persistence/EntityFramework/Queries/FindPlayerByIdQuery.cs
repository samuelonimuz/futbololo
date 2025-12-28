using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Queries;

public sealed class FindPlayerByIdQuery(QueryContextBase ctx) : IFindPlayerByIdQuery
{
    public async Task<PlayerData?> Fetch(string playerId, CancellationToken ct = default)
    {
        return await ctx.Players
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == playerId, ct);
    }
    
}