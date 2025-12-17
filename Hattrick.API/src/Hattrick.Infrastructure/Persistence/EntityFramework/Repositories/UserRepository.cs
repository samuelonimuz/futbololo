using Aornis;
using Hattrick.Domain.Authentication;
using Microsoft.EntityFrameworkCore;
using System;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Repositories;

public class UserRepository(DomainContextBase context) : IUserRepository
{
    // public Task<Optional<User>> ById(UserId id)
    // {
    //     return context.Users.FirstOrDefaultAsync(u => u.Id == id)
    //         .ContinueWith(t => Optional.Of(t.Result));
    // }
    //
    // public async Task<User> ByEmail(Email email)
    // {
    //     var user = await context.Users.FirstOrDefaultAsync(u => u.Email == email);
    //     return user ?? throw new InvalidOperationException($"User with email {email} not found");
    // }
    //
    // public Task Remove(User entity)
    // {
    //     context.Remove(entity);
    //     return Task.CompletedTask;
    // }
    //
    // public async Task Save(User entity)
    // {
    //     bool exists = await context.Users.AnyAsync(u => u.Id == entity.Id);
    //
    //     if (exists)
    //     {
    //         throw new InvalidOperationException($"User with ID {entity.Id} already exists.");
    //     }
    //     context.Users.Add(entity);
    // }
    public Task<Optional<User>> ById(UserId id)
    {
        throw new NotImplementedException();
    }

    public Task Save(User entity)
    {
        throw new NotImplementedException();
    }

    public Task Remove(User entity)
    {
        throw new NotImplementedException();
    }

    public Task<User> ByEmail(Email email)
    {
        throw new NotImplementedException();
    }
}