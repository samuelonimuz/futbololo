using Aornis;
using Hattrick.Domain.Players;
using Hattrick.Domain.World;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Repositories;

public class SeasonRepository(DomainContextBase context) : ISeasonRepository
{
    public Task<Optional<Season>> ByLeagueId(LeagueId id)
    {
        return context.Seasons.FirstOrDefaultAsync(s => s.LeagueId == id).ContinueWith(t => Optional.Of(t.Result));
    }

    public async Task Save(Season entity)
    {
        bool exists = await context.Seasons.AnyAsync(s => s.Id == entity.Id);
        if(exists)
        {
            throw new InvalidOperationException($"Season with ID {entity.Id} already exists.");
        }
        context.Seasons.Add(entity);
    }
    public async Task Update(Season entity)
    {
        bool exists = await context.Seasons.AnyAsync(s => s.Id == entity.Id);
        if(!exists)
        {
            throw new InvalidOperationException($"Season with ID {entity.Id} does not exist.");
        }
        context.Seasons.Update(entity);
    }
}