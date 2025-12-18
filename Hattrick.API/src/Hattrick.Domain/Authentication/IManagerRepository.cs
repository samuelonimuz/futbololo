using Aornis;
using Domaincrafters.Domain;

namespace Hattrick.Domain.Authentication;

public interface IManagerRepository : IRepository<Manager, ManagerId>
{
    Task<Optional<Manager>> GetByUserIdAsync(UserId userId);
}