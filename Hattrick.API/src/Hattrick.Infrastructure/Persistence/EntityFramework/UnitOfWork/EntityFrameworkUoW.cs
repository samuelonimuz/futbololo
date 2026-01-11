using Domaincrafters.Application;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.UnitOfWork;

public class EntityFrameworkUoW(
    DomainContextBase domainContext,
    ILogger<EntityFrameworkUoW> logger
) : IUnitOfWork
{
    private readonly DbContext _domainContext = domainContext;
    private readonly ILogger<EntityFrameworkUoW> _logger = logger;

    public async Task Do(Func<Task>? action = null)
    {
        if (action is not null)
        {
            await action();
        }
        await _domainContext.SaveChangesAsync();
    }
}