using Domaincrafters.Domain;
using Aornis;

namespace Hattrick.Domain.Authentication;
public interface IUserRepository : IRepository<User, UserId>
{
    public Task<Optional<User>> ByEmail(Email email);
}
