using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Queries;

public class FindClubById(
    QueryContextBase context
) : IFindClubByIdQuery
{
    public async Task<ClubData?> Fetch(string clubId)
    {
        return await context.Clubs
            .Where(c => c.Id == clubId)
            .Include(c => c.Players)
            .FirstOrDefaultAsync();
    }
}