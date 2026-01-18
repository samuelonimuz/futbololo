using Aornis;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Authentication.Managers;
using Hattrick.Domain.Authentication.Users;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Repositories;

public class ManagerRepository(DomainContextBase context) : IManagerRepository
{
    public Task<Optional<Manager>> ById(ManagerId id)
    {
        return context.Managers
            .FirstOrDefaultAsync(m => m.Id == id)
            .ContinueWith(t => Optional.Of(t.Result));
    }

    public Task<Optional<Manager>> GetByUserIdAsync(UserId userId)
    {
        return context.Managers
            .FirstOrDefaultAsync(m => m.UserId == userId)
            .ContinueWith(t => Optional.Of(t.Result));
    }

    public Task Remove(Manager entity)
    {
        context.Remove(entity);
        return Task.CompletedTask;
    }

    public async Task Save(Manager entity)
    {
        bool exists = await context.Managers.AnyAsync(m => m.Id == entity.Id);

        if (exists)
            throw new InvalidOperationException($"Manager with ID {entity.Id} already exists.");

        context.Managers.Add(entity);
    }
}