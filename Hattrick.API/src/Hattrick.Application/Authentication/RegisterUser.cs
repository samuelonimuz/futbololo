// RegisterNewUser.cs
using Microsoft.Extensions.Logging;
using Domaincrafters.Application;
using Hattrick.Application.Authentication.ResultDTOs;
using Hattrick.Domain.Authentication;
using Hattrick.Application.Contracts;
using Hattrick.Application.Shared;
using Hattrick.Domain.Authentication.Users;

namespace Hattrick.Application.Authentication;

public record RegisterNewUserInput(string Username, Email Email, string Password);

public class RegisterUser(
    IUserRepository userRepository,
    IPasswordHashingService passwordHashingService,
    IAuthService authService,
    IUnitOfWork unitOfWork,
    ILogger<RegisterUser> logger
) : IUseCaseCustom<RegisterNewUserInput, Task<AuthenticationResult>>
{
    public async Task<AuthenticationResult> Execute(RegisterNewUserInput input, CancellationToken ct = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(input.Username))
                throw new ArgumentException("Username is required", nameof(input.Username));

            if (input.Email is null)
                throw new ArgumentException("Email is required", nameof(input.Email));

            if (string.IsNullOrWhiteSpace(input.Password))
                throw new ArgumentException("Password is required", nameof(input.Password));

            var passwordHash = passwordHashingService.Hash(input.Password);

            var user = User.Create(input.Username, input.Email, passwordHash);

            await userRepository.Save(user);
            await unitOfWork.Do();

            var authResult = await authService.GenerateAndSaveTokensAsync(user, ct);

            await unitOfWork.Do();

            logger.LogInformation("New user registered with ID: {UserId}", user.Id);

            return new AuthenticationResult(user.Id, authResult.AccessToken, authResult.RefreshToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Registration failed for email {Email}", input.Email);
            throw;
        }
    }
}