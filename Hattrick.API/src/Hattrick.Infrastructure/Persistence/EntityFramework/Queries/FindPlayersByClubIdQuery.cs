using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Domain.Clubs;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Queries;

public sealed class FindPlayersByClubIdQuery(
    QueryContextBase context
) : IFindPlayersByClubIdQuery
{
    // public async Task<IReadOnlyList<PlayerData>> Fetch(string clubId)
    // {
    //     return await context.Players
    //         .Where(p => p.CurrentClubId == clubId)
    //         .Include(p => p.CurrentClub)
    //         .Include(p => p.Stats)
    //         .ToListAsync();
    // }
}