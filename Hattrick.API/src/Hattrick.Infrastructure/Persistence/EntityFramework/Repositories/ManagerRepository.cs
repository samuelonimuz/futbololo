using Aornis;
using Hattrick.Domain.Authentication;
using Microsoft.EntityFrameworkCore;
using System;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;

public class ManagerRepository(DomainContextBase context) : IManagerRepository
{ 
    public Task<Optional<Manager>> ById(ManagerId id)
    {

        return context.Managers.FirstOrDefaultAsync(u => u.Id == id)
            .ContinueWith(t => Optional.Of(t.Result));
    }

    public Task Remove(Manager entity)
    {
        context.Remove(entity);
        return Task.CompletedTask;
    }

    public async Task Save(Manager entity)
    {
        bool exists = await context.Managers.AnyAsync(u => u.Id == entity.Id);

        if (exists)
        {
            context.Managers.Update(entity);
            return;
        }
        context.Managers.Add(entity);
    }
}
