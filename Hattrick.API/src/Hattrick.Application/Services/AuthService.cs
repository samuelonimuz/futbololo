using System;
using Hattrick.Domain.Authentication;
using Hattrick.Application.Security;
using Hattrick.Application.Authentication.Contracts;

namespace Hattrick.Application.Services;

public class AuthService(
    ITokenGenerator tokenGenerator,
    IRefreshTokenRepository refreshTokenRepository
    ) : IAuthService
{
    public string? AccessToken { get; private set; }
    public string? RefreshTokenString { get; private set; }
    public async Task<AuthorizationServiceResponse> GenerateAndSaveTokensAsync(User user, CancellationToken ct)
    {
        var AccessToken = tokenGenerator.GenerateAccessToken(user);

        var RefreshTokenString = tokenGenerator.GenerateRefreshToken();
        var refreshTokenExpiry = DateTime.UtcNow.AddDays(7);

        var refreshTokenEntity = RefreshToken.Create(
            user.Id,
            RefreshTokenString,
            refreshTokenExpiry
        );

        await refreshTokenRepository.AddAsync(refreshTokenEntity, ct);

        return new AuthorizationServiceResponse(user.Id.ToString(), AccessToken, RefreshTokenString);
    }
}
