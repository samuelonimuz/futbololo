using Aornis;
using Domaincrafters.Domain;
using Hattrick.Domain.Clubs;

namespace Hattrick.Domain.Players;

public interface IPlayerRepository : IRepository<Player, PlayerId>
{
    public Task Update(Player entity);
}