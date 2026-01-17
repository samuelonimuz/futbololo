using System;
using Hattrick.Domain.Authentication;
using Hattrick.Application.Contracts;
using Hattrick.Application.Authentication.ResultDTOs;
using Hattrick.Domain.Authentication.Users;

namespace Hattrick.Application.Services;

public class AuthService(
    ITokenGenerator tokenGenerator,
    IRefreshTokenRepository refreshTokenRepository
    ) : IAuthService
{
    private string? AccessToken { get; set; }
    private string? RefreshTokenString { get; set; }
    public async Task<AuthorizationServiceResult> GenerateAndSaveTokensAsync(User user, CancellationToken ct)
    {
        AccessToken = tokenGenerator.GenerateAccessToken(user);

        RefreshTokenString = tokenGenerator.GenerateRefreshToken();
        var refreshTokenExpiry = DateTime.UtcNow.AddDays(7);

        var refreshTokenEntity = RefreshToken.Create(
            user.Id,
            RefreshTokenString,
            refreshTokenExpiry
        );

        await refreshTokenRepository.AddAsync(refreshTokenEntity, ct);

        return new AuthorizationServiceResult(user.Id.ToString(), AccessToken, RefreshTokenString);
    }
}
