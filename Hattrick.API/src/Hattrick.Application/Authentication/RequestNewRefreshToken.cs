// RequestNewRefreshToken.cs
using System;
using System.Security.Authentication;
using System.Threading;
using System.Threading.Tasks;
using Aornis;
using Domaincrafters.Application;
using Hattrick.Application.Authentication.ResultDTOs;
using Hattrick.Application.Contracts;
using Hattrick.Application.Shared;
using Hattrick.Domain.Authentication;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.Authentication;

public record RefreshTokenRequest(string RefreshToken);

public class RequestNewRefreshToken(
    IRefreshTokenRepository refreshTokenRepository,
    IUserRepository userRepository,
    IAuthService authService,
    IUnitOfWork unitOfWork,
    ILogger<RequestNewRefreshToken> logger
) : IUseCaseCustom<RefreshTokenRequest, Task<AuthenticationResult>>
{
    public async Task<AuthenticationResult> Execute(RefreshTokenRequest input, CancellationToken ct = default)
    {
        var refreshToken = await refreshTokenRepository.GetByTokenAsync(input.RefreshToken, ct);

        IsRefreshTokenStillValid(refreshToken);

        logger.LogInformation(refreshToken.Token);

        refreshToken.IsUsed = true;
        refreshToken.ExpiresAt = DateTime.UtcNow;

        await refreshTokenRepository.Update(refreshToken);

        var userIdFromToken = refreshToken.UserId;

        // Update token even though no user is linked to it: Security best practice
        await unitOfWork.Do();

        var userOptional = await userRepository.ById(userIdFromToken);
        if (!userOptional.HasValue)
        {
            throw new AuthenticationException("User no longer exists");
        }

        var authResult = await authService.GenerateAndSaveTokensAsync(userOptional.Value, ct);
        await unitOfWork.Do();

        var userId = new UserId(authResult.UserId);

        logger.LogInformation("Token successfully refreshed for user");

        return new AuthenticationResult(userId, authResult.AccessToken, authResult.RefreshToken);
    }

    private void IsRefreshTokenStillValid(RefreshToken refreshToken)
    {
        if (refreshToken is null)
        {
            logger.LogWarning("Refresh failed: Token not found");
            throw new AuthenticationException("Invalid RefreshToken");
        }

        if (refreshToken.IsActive) return;

        logger.LogWarning("Refresh failed: Token is not active");
        throw new AuthenticationException("Token already used");
    }
}
