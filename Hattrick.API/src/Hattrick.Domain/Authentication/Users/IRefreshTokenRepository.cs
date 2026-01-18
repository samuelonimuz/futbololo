using Domaincrafters.Domain;

namespace Hattrick.Domain.Authentication.Users;
public interface IRefreshTokenRepository : IRepository<RefreshToken, RefreshTokenId>
{
    Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken ct);

    Task AddAsync(RefreshToken refreshToken, CancellationToken ct);

    Task DeleteAllForUserAsync(UserId userId, CancellationToken ct);
    Task Update(RefreshToken refreshToken);
}
