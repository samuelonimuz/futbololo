using Aornis;
using Hattrick.Domain.Authentication;
using Microsoft.EntityFrameworkCore;
using System;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Repositories;
public class RefreshTokenRepository(DomainContextBase context): IRefreshTokenRepository
{
    public Task<Optional<RefreshToken>> ById(RefreshTokenId id)
    {
        return context.RefreshTokens.FirstOrDefaultAsync(u => u.Id == id)
            .ContinueWith(t => Optional.Of(t.Result));
    }

    public Task Remove(RefreshToken entity)
    {
        context.Remove(entity);
        return Task.CompletedTask;
    }

    public async Task Save(RefreshToken entity)
    {
        bool exists = await context.RefreshTokens.AnyAsync(u => u.Id == entity.Id);

        if (exists)
        {
            context.RefreshTokens.Update(entity);
            return;
        }
        context.RefreshTokens.Add(entity);
    }
}
