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
        if (exists) 
            throw new InvalidOperationException($"Manager with ID {entity.Id} already exists.");
        context.Matches.Add(entity);
    }

    public Task Remove(Match entity)
    {
        context.Remove(entity);
        return Task.CompletedTask;
    }
}