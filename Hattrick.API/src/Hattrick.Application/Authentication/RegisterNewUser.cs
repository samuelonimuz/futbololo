using Microsoft.Extensions.Logging;
using Domaincrafters.Application;
using System;
using Hattrick.Domain.Authentication;
using Hattrick.Application.Security;

namespace Hattrick.Application.Authentication;

public record RegisterNewUserRequest(string Username, string Email, string Password);


public class RegisterNewUser(
    IUserRepository _userRepository,
    IPasswordHashingService _passwordHashingService,
    IUnitOfWork _unitOfWork,
    ILogger<RegisterNewUser> _logger

    ) : IUseCase<RegisterNewUserRequest, Task<string>>
{
    public async Task<string> Execute(RegisterNewUserRequest input)
    {
        var passwordHash = _passwordHashingService.Hash(input.Password);
        try
        {
            User user = User.Create(input.Username, input.Email, passwordHash);

            await _userRepository.Save(user);
            await _unitOfWork.Do();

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
