using System;
using System.Threading;
using System.Threading.Tasks;
using System.Security.Authentication;
using Microsoft.Extensions.Logging;
using Hattrick.Domain.Authentication;
using Hattrick.Application.Authentication.ResultDTOs;
using Hattrick.Application.Contracts;
using Hattrick.Application.Shared;
using Domaincrafters.Application;

namespace Hattrick.Application.Authentication;

public record LoginUserInput(Email Email, string Password);

public class LoginUser(
    IUserRepository userRepository,
    IPasswordHashingService passwordHashingService,
    IAuthService authService,
    IUnitOfWork unitOfWork,
    ILogger<LoginUser> logger
) : IUseCaseCustom<LoginUserInput, Task<AuthenticationResult>>
{
    public async Task<AuthenticationResult> Execute(LoginUserInput input, CancellationToken ct = default)
    {
        try
        {
            var userResult = await userRepository.ByEmail(input.Email);

            if (!userResult.HasValue)
            {
                logger.LogWarning($"Login failed: User not found with given email {input.Email}");
                throw new AuthenticationException("Invalid Credentials");
            }

            var user = userResult.Value;
            bool isPasswordValid = passwordHashingService.Verify(user.PasswordHash, input.Password);
            if (!isPasswordValid)
            {
                logger.LogWarning($"Login failed: Invalid password or email {input.Email}");
                throw new AuthenticationException("Invalid Credentials");
            }

            var authResult = await authService.GenerateAndSaveTokensAsync(user, ct);
            await unitOfWork.Do();

            logger.LogInformation($"User logged in successfully with email {input.Email}");

            return new AuthenticationResult(user.Id, authResult.AccessToken, authResult.RefreshToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, $"An error occurred during login for email {input.Email}");
            throw;
        }
    }
}
