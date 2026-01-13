using System;
using Hattrick.Domain.Authentication;
using Hattrick.Application.Authentication.ResultDTOs;
using Hattrick.Application.Contracts;
using Hattrick.Application.Shared;
using System.Security.Authentication;
using System.Text;
using Microsoft.Extensions.Logging;
using Domaincrafters.Application;
using Microsoft.Win32.SafeHandles;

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
		try {
			var userResult = await userRepository.ByEmail(input.Email);

			if (!userResult.HasValue)
			{
				logger.LogWarning(new StringBuilder().Append("Login failed: User not found with given email")
					.Append(input.Email)
					.ToString());
				throw new AuthenticationException("Invalid Credentials");
			}

			var user = userResult.Value;
			bool isPasswordValid = passwordHashingService.Verify(user.PasswordHash, input.Password);
			if (!isPasswordValid)
			{
				logger.LogWarning(new StringBuilder().Append("Login failed: Invalid password or email")
					.Append(input.Email)
					.ToString());
				throw new AuthenticationException("Invalid Credentials");
			}

			var authResult = await authService.GenerateAndSaveTokensAsync(user, ct);
			await unitOfWork.Do();

			logger.LogInformation(new StringBuilder().Append("User logged in successfully with email")
				.Append(input.Email)
				.ToString());

			return new AuthenticationResult(user.Id, authResult.AccessToken, authResult.RefreshToken);
		} catch (Exception ex)
		{
			logger.LogError(ex,
				new StringBuilder().Append("An error occurred during login for email").Append(input.Email).ToString());
		}

		return null;
	}
}
