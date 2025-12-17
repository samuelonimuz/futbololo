using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Application.SquadDashboard;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Queries;

public class FindClubByIdQuery(
    QueryContextBase context
) : IFindClubByIdQuery
{
    public async Task<IReadOnlyList<ClubData>> Fetch(string managerId)
    {
        var clubId = context.Managers.Where(m => m.Id == managerId)
            .Select(m => m.CurrentClubId)
            .FirstOrDefault()!;
        
        
        return await context.Clubs.Where(c => c.Id == clubId)
            .ToListAsync();
    }
}