using Aornis;
using Domaincrafters.Domain;
using Hattrick.Domain.Authentication.Users;

namespace Hattrick.Domain.Authentication.Managers;

public interface IManagerRepository : IRepository<Manager, ManagerId>
{
    Task<Optional<Manager>> GetByUserIdAsync(UserId userId);
}