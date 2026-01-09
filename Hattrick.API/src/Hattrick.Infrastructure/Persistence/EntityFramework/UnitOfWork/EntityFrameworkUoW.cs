using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Domaincrafters.Application;
using System;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;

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