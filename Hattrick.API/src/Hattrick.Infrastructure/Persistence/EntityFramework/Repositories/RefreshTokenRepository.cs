using Aornis;
using Hattrick.Domain.Authentication;
using Microsoft.EntityFrameworkCore;
using System;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Repositories;
public class RefreshTokenRepository(DomainContextBase context): IRefreshTokenRepository
{
   // public async Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken ct)
   //  {
   //      return await context.RefreshTokens
   //          .FirstOrDefaultAsync(rt => rt.Token == token, ct);
   //  }
   //
   //  public async Task AddAsync(RefreshToken refreshToken, CancellationToken ct)
   //  {
   //      await context.RefreshTokens.AddAsync(refreshToken, ct);
   //  }
   //
   //  public async Task DeleteAllForUserAsync(UserId userId, CancellationToken ct)
   //  {
   //      var tokens = await context.RefreshTokens
   //      .Where(rt => rt.UserId == userId)
   //      .ToListAsync(ct); 
   //
   //      if (tokens.Any())
   //      {
   //          context.RefreshTokens.RemoveRange(tokens);
   //      }
   //  }
   //
   //  public Task<Optional<RefreshToken>> ById(RefreshTokenId id)
   //  {
   //      return context.RefreshTokens.FirstOrDefaultAsync(rt => rt.Id == id)
   //          .ContinueWith(t => Optional.Of(t.Result));
   //  }
   //
   //  public Task Remove(RefreshToken entity)
   //  {
   //      context.Remove(entity);
   //      return Task.CompletedTask;
   //  }
   //
   //  public async Task Save(RefreshToken entity)
   //  {
   //      bool exists = await context.RefreshTokens.AnyAsync(rt => rt.Id == entity.Id);
   //
   //      if (exists)
   //      {
   //          throw new InvalidOperationException($"RefreshToken with ID {entity.Id} already exists.");
   //      }
   //      context.RefreshTokens.Add(entity);
   //  }
   //
   //  public Task Update(RefreshToken entity)
   //  {
   //      context.RefreshTokens.Update(entity);
   //  
   //      return Task.CompletedTask;
   //  }
   public Task<Optional<RefreshToken>> ById(RefreshTokenId id)
   {
      throw new NotImplementedException();
   }

   public Task Save(RefreshToken entity)
   {
      throw new NotImplementedException();
   }

   public Task Remove(RefreshToken entity)
   {
      throw new NotImplementedException();
   }

   public Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken ct)
   {
      throw new NotImplementedException();
   }

   public Task AddAsync(RefreshToken refreshToken, CancellationToken ct)
   {
      throw new NotImplementedException();
   }

   public Task DeleteAllForUserAsync(UserId userId, CancellationToken ct)
   {
      throw new NotImplementedException();
   }

   public Task Update(RefreshToken refreshToken)
   {
      throw new NotImplementedException();
   }
}
