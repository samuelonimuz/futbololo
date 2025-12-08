using System;
using Hattrick.Domain.Authentication;
using Hattrick.Application.Authentication.Contracts;
using Hattrick.Application.Security;
using Hattrick.Application.Shared;
using System.Security.Authentication;
using Microsoft.Extensions.Logging;
using Domaincrafters.Application;
using Microsoft.Win32.SafeHandles;

namespace Hattrick.Application.Authentication;

public record LoginUserRequest(string Email, string Password);

public class LoginUser(
        IUserRepository userRepository,
		IPasswordHashingService passwordHashingService,
		IAuthService authService,
		IUnitOfWork unitOfWork,
		ILogger<LoginUser> logger 
        ) : IUseCaseCustom<LoginUserRequest, Task<AuthenticationResponse>>
{
	public async Task<AuthenticationResponse> Execute(LoginUserRequest input, CancellationToken ct)
	{
		try {
			var user = await userRepository.ByEmail(input.Email);

			if (user is null)
			{
				logger.LogWarning($"Login failed: User not found with given email {input.Email}");
				throw new AuthenticationException("Invalid Credentials");
			}

			bool isPasswordValid = passwordHashingService.Verify(user.PasswordHash, input.Password);
			if (!isPasswordValid)
			{
				logger.LogWarning($"Login failed: Invalid password or email {input.Email}");
				throw new AuthenticationException("Invalid Credentials");
			}

			var authResult = await authService.GenerateAndSaveTokensAsync(user, ct);
			await unitOfWork.Do();

			logger.LogInformation($"User logged in successfully with email {input.Email}");

			return new AuthenticationResponse(user.Id, authResult.AccessToken, authResult.RefreshToken);
		} catch (Exception ex)
		{
			logger.LogError(ex, $"An error occurred during login for email {input.Email}");
			throw;
		}
	}
}
