using Domaincrafters.Domain;
using System;

namespace Hattrick.Domain.Authentication;
public interface IUserRepository : IRepository<User, UserId>
{
}
