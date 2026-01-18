using Aornis;
using Domaincrafters.Domain;

namespace Hattrick.Domain.Authentication.Users;
public interface IUserRepository : IRepository<User, UserId>
{
    public Task<Optional<User>> ByEmail(Email email);
}
