using Aornis;
using Domaincrafters.Domain;
using Hattrick.Domain.Clubs;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Repositories;

public class ClubRepository(DomainContextBase context) : IClubRepository
{
    public Task<Optional<Club>> ById(ClubId id)
    {
        return context.Clubs
            .FirstOrDefaultAsync(c => c.Id == id)
            .ContinueWith(t => Optional.Of(t.Result));
    }

    public Task Remove(Club entity)
    {
        context.Remove(entity);
        return Task.CompletedTask;
    }
    
    public async Task Update(Club entity)
    {
        bool exists = await context.Clubs.AnyAsync(m => m.Id == entity.Id);
        if(!exists)
        {
            throw new InvalidOperationException($"Club with ID {entity.Id} does not exist.");
        }
        context.Clubs.Update(entity);
    }

    public async Task Save(Club entity)
    {
        bool exists = await context.Clubs.AnyAsync(c => c.Id == entity.Id);
        if (exists)
            throw new InvalidOperationException($"Club with ID {entity.Id} already exists.");

        context.Clubs.Add(entity);
    }
}