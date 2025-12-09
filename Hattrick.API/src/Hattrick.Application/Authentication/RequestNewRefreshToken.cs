using System.Security.Authentication;
using Domaincrafters.Application;
using Hattrick.Application.Authentication.ResultDTOs;
using Hattrick.Application.Contracts;
using Hattrick.Application.Shared;
using Hattrick.Domain.Authentication;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.Authentication;

public record RefreshTokenRequest(string RefreshToken);

public class RequestRefreshToken(
    IRefreshTokenRepository refreshTokenRepository,
    IAuthService authService,
    IUnitOfWork unitOfWork,
    ILogger<RequestRefreshToken> logger
): IUseCaseCustom<RefreshTokenRequest, Task<AuthenticationResult>>
{

    public async Task<AuthenticationResult> Execute(RefreshTokenRequest input, CancellationToken ct = default)
    {
        var refreshToken = await refreshTokenRepository.GetByTokenAsync(input.RefreshToken, ct);

        IsRefreshTokenStillValid(refreshToken);
        
        refreshToken.IsUsed = true;
        refreshToken.ExpiresAt = DateTime.Now;

        var authResult = await authService.GenerateAndSaveTokensAsync(refreshToken.User, ct);
        await unitOfWork.Do();
        var userId = new UserId(authResult.UserId);
        
        logger.LogInformation($"Token successfully refreshed for user");

        return new AuthenticationResult(userId, authResult.AccessToken, authResult.RefreshToken);
    }

    private void IsRefreshTokenStillValid(RefreshToken refreshToken)
    {
        if (refreshToken is null)
        {
            logger.LogWarning("Refresh failed: Token not found");
            throw new AuthenticationException("Invalid RefreshToken");
        }

        if (!refreshToken.IsActive)
        {
            logger.LogWarning("Refresh failed: Token is not active");
            throw new AuthenticationException("Token already used");
        }
    }
}