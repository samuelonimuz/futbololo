using Aornis;
using Hattrick.Domain.Authentication;
using Microsoft.EntityFrameworkCore;
using System;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Repositories;
public class RefreshTokenRepository(DomainContextBase context): IRefreshTokenRepository
{
   public async Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken ct)
    {
        return await context.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.Token == token, ct);
    }

    public async Task AddAsync(RefreshToken refreshToken, CancellationToken ct)
    {
        await context.RefreshTokens.AddAsync(refreshToken, ct);
    }

    public async Task DeleteAllForUserAsync(UserId userId, CancellationToken ct)
    {
        var tokens = context.RefreshTokens.Where(rt => rt.UserId == userId);
        context.RefreshTokens.RemoveRange(tokens);
        await Task.CompletedTask;
    }
}
