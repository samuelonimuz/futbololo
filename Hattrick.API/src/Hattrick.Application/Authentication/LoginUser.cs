using System.Security.Authentication;
using Aornis;
using Microsoft.Extensions.Logging;
using Hattrick.Domain.Authentication;
using Hattrick.Application.Authentication.ResultDTOs;
using Hattrick.Application.Contracts;
using Hattrick.Application.Shared;
using Domaincrafters.Application;
using Hattrick.Domain.Authentication.Users;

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
        var userResult = await userRepository.ByEmail(input.Email);

        UserExists(input.Email, userResult);

        var user = userResult.Value;
        ValidatePassword(input, user);

        // CancellationToken = used to stop or interupt tasks (db queries, processes) when
        //   cacellation is requested task stops if user closes tab, cancels request, network disconnets
        var authResult = await authService.GenerateAndSaveTokensAsync(user, ct); 
        await unitOfWork.Do();

        logger.LogInformation("User logged in successfully with email {Email}", input.Email);

        return new AuthenticationResult(user.Id, authResult.AccessToken, authResult.RefreshToken);
    }

    private void ValidatePassword(LoginUserInput input, User user)
    {
        bool isPasswordValid = passwordHashingService.Verify(user.PasswordHash, input.Password);
        if (!isPasswordValid)
        {
            logger.LogWarning("Login failed: Invalid password or email {Email}", input.Email);
            throw new AuthenticationException("Invalid Credentials");
        }
    }

    private void UserExists(Email email, Optional<User> userResult)
    {
        if (!userResult.HasValue)
        {
            logger.LogWarning("Login failed: User not found with given email {Email}", email);
            throw new AuthenticationException("Invalid Credentials");
        }
    }
}
