using Domaincrafters.Domain;
using Hattrick.Domain.Authentication;
using System;

namespace Hattrick.Domain.Authentication;

public interface IManagerRepository : IRepository<Manager, ManagerId>
{
}
