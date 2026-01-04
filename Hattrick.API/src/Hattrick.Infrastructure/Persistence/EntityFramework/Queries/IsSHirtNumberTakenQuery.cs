using Hattrick.Application.Contracts.Ports;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Queries;

public sealed class IsShirtNumberTakenQuery(QueryContextBase context) : IIsShirtNumberTakenQuery
{
    public Task<bool> Fetch(string clubId, int shirtNumber, CancellationToken ct = default)
    {
        return context.Players
            .AsNoTracking()
            .AnyAsync(p => p.CurrentClubId == clubId && p.ShirtNumber == shirtNumber, ct);
    }
}