using Microsoft.Extensions.Logging;
using Domaincrafters.Application;
using Hattrick.Application.Authentication.Contracts;
using Hattrick.Domain.Authentication;
using Hattrick.Application.Security;
using Hattrick.Application.Shared;

namespace Hattrick.Application.Authentication;

public record RegisterNewUserRequest(string Username, string Email, string Password);


public class RegisterNewUser(
    IUserRepository userRepository,
    IPasswordHashingService passwordHashingService,
    IAuthService authService,
    IUnitOfWork unitOfWork,
    ILogger<RegisterNewUser> logger
    ) : IUseCaseCustom<RegisterNewUserRequest, Task<AuthenticationResponse>>
{
    public async Task<AuthenticationResponse> Execute(RegisterNewUserRequest input, CancellationToken ct = default)
    {
        var passwordHash = passwordHashingService.Hash(input.Password);
        try
        {
            User user = User.Create(input.Username, input.Email, passwordHash);

            await userRepository.Save(user);
            await unitOfWork.Do();

            var authResult = await authService.GenerateAndSaveTokensAsync(user, ct);
            
            await unitOfWork.Do();
            logger.LogInformation("New user registered with ID: {UserId}", user.Id);
            return new AuthenticationResponse(user.Id, authResult.AccessToken, authResult.RefreshToken);
        }
        catch (Exception ex)
        {
            logger.LogInformation(ex.Message);
            throw;
        }
    }
}
