using Aornis;
using Domaincrafters.Domain;

namespace Hattrick.Domain.Clubs;

public interface IClubRepository : IRepository<Club, ClubId>
{
    public Task Update(Club entity);
}