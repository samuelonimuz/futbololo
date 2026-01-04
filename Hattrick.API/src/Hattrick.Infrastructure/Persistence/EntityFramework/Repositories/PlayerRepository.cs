using Aornis;
using Domaincrafters.Domain;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Players;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Repositories;

public class PlayerRepository(DomainContextBase context) : IPlayerRepository
{
    // public Task<Optional<Player>> ById(PlayerId id)
    // {
    //     return context.Players.FirstOrDefaultAsync(p => p.Id == id).ContinueWith(t => Optional.Of(t.Result));
    // }

    public Task<Optional<Player>> ById(PlayerId id)
    {
        return context.Players.FirstOrDefaultAsync(p => p.Id == id).ContinueWith(t => Optional.Of(t.Result));
    }

    public async Task Save(Player entity)
    {
        bool exists = await context.Players.AnyAsync(m => m.Id == entity.Id);
        if(exists)
        {
            throw new InvalidOperationException($"Player with ID {entity.Id} already exists.");
        }
        context.Players.Add(entity);
    }
    public async Task Update(Player entity)
    {
        bool exists = await context.Players.AnyAsync(m => m.Id == entity.Id);
        if(!exists)
        {
            throw new InvalidOperationException($"Player with ID {entity.Id} does not exist.");
        }
        context.Players.Update(entity);
    }



    public Task Remove(Player entity)
    {
        throw new NotImplementedException();
    }
    
    public Task<bool> IsShirtNumberTaken(ClubId clubId, int shirtNumber)
    {
        return context.Players
            .AsNoTracking()
            .AnyAsync(p => p.CurrentClubId == clubId && p.ShirtNumber == shirtNumber);
    }

}