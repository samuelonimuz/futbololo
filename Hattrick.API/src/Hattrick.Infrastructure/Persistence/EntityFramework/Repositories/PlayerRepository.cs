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
        throw new NotImplementedException();
    }

    public Task Save(Player entity)
    {
        throw new NotImplementedException();
    }

    public Task Remove(Player entity)
    {
        throw new NotImplementedException();
    }
}