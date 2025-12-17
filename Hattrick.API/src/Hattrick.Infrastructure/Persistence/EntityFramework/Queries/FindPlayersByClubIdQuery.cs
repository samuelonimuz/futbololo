using Aornis;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Queries;

public sealed class FindClubWithPlayersByIdQuery(
    QueryContextBase context
) : IFindClubWithPlayersByIdQuery
{
    public async Task<ClubData?> Fetch(string clubId)
    {
        return await context.Clubs
            .Include(c => c.Players)
            .FirstOrDefaultAsync(c => c.Id == clubId);
    }
}