using Domaincrafters.Domain;
using System;


namespace Hattrick.Domain.Authentication;
public interface IRefreshTokenRepository : IRepository<RefreshToken, RefreshTokenId>
{
    Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken ct);

    Task AddAsync(RefreshToken refreshToken, CancellationToken ct);

    Task DeleteAllForUserAsync(UserId userId, CancellationToken ct);
    Task Update(RefreshToken refreshToken);
}
