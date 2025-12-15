using Aornis;
using Domaincrafters.Domain;
using Hattrick.Domain.Clubs;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Repositories;

public class ClubRepository(DomainContextBase context) : IClubRepository
{
    // public Task<Optional<Club>> ById(ClubId id)
    // {
    //     return context.Clubs.FirstOrDefaultAsync(c => c.Id == id)
    //         .ContinueWith(t => Optional.Of(t.Result));
    // }

    public Task<Optional<Club>> ById(ClubId id)
    {
        throw new NotImplementedException();
    }

    public Task Save(Club entity)
    {
        throw new NotImplementedException();
    }

    public Task Remove(Club entity)
    {
        throw new NotImplementedException();
    }
}