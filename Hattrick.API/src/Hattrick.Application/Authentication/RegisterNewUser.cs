using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Domaincrafters.Application;
using System;
using Hattrick.Domain.Authentication;

namespace Hattrick.Application.Authentication;

public record RegisterNewUserRequest(string Username, string Email, string Password);


public class RegisterNewUser(
    IUserRepository userRepository,
    IPasswordHasher<string> passwordHasher,
    IUnitOfWork unitOfWork,
    ILogger<RegisterNewUser> _logger

    ) : IUseCase<RegisterNewUserRequest, Task<string>>
{
    public async Task<string> Execute(RegisterNewUserRequest input)
    {
        User user = User.Create(input.Username, input.Email, passwordHasher.HashPassword(input.Username, input.Password));

        await userRepository.Save(user);
        await unitOfWork.Do();

        _logger.LogInformation("New user registered with ID: {UserId}", user.Id);
        return user.Id.ToString();
    }
}
