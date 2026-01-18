using System.Security.Authentication;
using Domaincrafters.Application;
using Hattrick.Application.Authentication.ResultDTOs;
using Hattrick.Application.Contracts;
using Hattrick.Application.Shared;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Authentication.Users;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.Authentication;

public record RefreshTokenRequest(string RefreshToken);

public class RequestRefreshToken(
    IRefreshTokenRepository refreshTokenRepository, // Moeten eigenlijk de tokens opslaan bij de users... geen tijd meer voor en was niet MVP. Dit gaat in tegen DDD van 1 aggregate aanpassen per opperatie
    IUserRepository userRepository,
    IAuthService authService,
    IUnitOfWork unitOfWork,
    ILogger<RequestRefreshToken> logger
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
