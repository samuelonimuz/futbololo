using System;
using Hattrick.Domain.Authentication;
using Hattrick.Application.Security;

namespace Hattrick.Application.Services;

public class AuthService(
    ITokenGenerator _tokenGenerator,
    IRefreshTokenRepository _refreshTokenRepository
    )
{
    public async Task<AuthenticationResponse> GenerateAndSaveTokensAsync(User user, CancellationToken ct)
    {
        var accessToken = _tokenGenerator.GenerateAccessToken(user);

        var refreshTokenString = _tokenGenerator.GenerateRefreshToken();
        var refreshTokenExpiry = DateTime.UtcNow.AddDays(7);

        var refreshTokenEntity = RefreshToken.Create(
            user.Id,
            refreshTokenString,
            refreshTokenExpiry
        );

        await _refreshTokenRepository.AddAsync(refreshTokenEntity, ct);

        return new AuthenticationResponse(accessToken, refreshTokenString);
    }
}
