using Aornis;
using Hattrick.Domain.Matches;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Repositories;

public class MatchRepository(DomainContextBase context) : IMatchRepository
{
    public Task<Optional<Match>> ById(MatchId id)
    {
        return context.Matches
            .FirstOrDefaultAsync(m => m.Id == id)
            .ContinueWith(t => Optional.Of(t.Result));
    }

    public async Task Save(Match entity)
    {
        bool exists = await context.Matches.AnyAsync(m => m.Id == entity.Id);
        if (!exists) await  context.Matches.AddAsync(entity);
        else context.Matches.Update(entity);
    }

    public Task Remove(Match entity)
    {
        context.Remove(entity);
        return Task.CompletedTask;
    }

    public async Task<Optional<List<Match>>> AllMatchesByRoundNumber(int roundNumber, MatchId excludeId)
    {
        return await context.Matches.Where(m => m.RoundNumber == roundNumber && m.Id != excludeId).ToListAsync();
    }
}