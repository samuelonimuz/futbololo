using Microsoft.Extensions.Logging;
using Domaincrafters.Application;
using System;
using Hattrick.Domain.Authentication;
using Hattrick.Application.Security;
using Hattrick.Application.Shared;

namespace Hattrick.Application.Authentication;

public record RegisterNewUserRequest(string Username, string Email, string Password);


public class RegisterNewUser(
    IUserRepository _userRepository,
    IPasswordHashingService _passwordHashingService,
    IAuthService _authService,
    IUnitOfWork _unitOfWork,
    ILogger<RegisterNewUser> _logger

    ) : IUseCaseCustom<RegisterNewUserRequest, Task<AuthenticationResponse>>
{
    public async Task<string> Execute(RegisterNewUserRequest input)
    {
        var passwordHash = _passwordHashingService.Hash(input.Password);
        try
        {
            User user = User.Create(input.Username, input.Email, passwordHash);

            await _userRepository.Save(user);
            await _unitOfWork.Do();

            var authResult = await _authService.GenerateAndSaveTokensAsync(user, ct)

            _logger.LogInformation("New user registered with ID: {UserId}", user.Id);
            return user.Id.ToString();
        }
        catch (Exception ex)
        {
            _logger.LogInformation(ex.Message);
            throw;

        }
    }
}
