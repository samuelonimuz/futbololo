using System;
using Hattrick.Domain.Authentication;
using Hattrick.Application.Authentication.Contracts;
using Hattrick.Application.Security;
using Hattrick.Application.Shared;
using System.Security.Authentication;
using Microsoft.Extensions.Logging;
using Domaincrafters.Application;

public record LoginUserRequest(string Email, string Password);

public class LoginUser(
        IUserRepository _userRepository,
		IRefreshTokenRepository _refreshTokenRepository,
		IPasswordHashingService _passwordHashingService,
		ITokenGenerator _tokenGenerator,
		IUnitOfWork _unitOfWork,
		ILogger<LoginUser> _logger 
        ) : IUseCaseCustom<LoginUserRequest, Task<AuthenticationResponse>>
{
	public async Task<AuthenticationResponse> Execute(LoginUserRequest input, CancellationToken ct)
	{
		try {
			var user = await _userRepository.ByEmail(input.Email);

			if (user is null)
			{
				_logger.LogWarning("Login failed: User not found with given email {Email}", input.Email);
				throw new AuthenticationException("Invalid Credentials");
			}

			bool isPasswordValid = _passwordHashingService.Verify(user.PasswordHash, input.Password);
			if (!isPasswordValid)
			{
				_logger.LogWarning("Login failed: Invalid password for email {Email}", input.Email);
				throw new AuthenticationException("Invalid Credentials");
			}

			var accessToken = _tokenGenerator.GenerateAccessToken(user);

			var refreshTokenString = _tokenGenerator.GenerateRefreshToken();
            var refreshTokenExpiry = DateTime.UtcNow.AddDays(7);

            var refreshTokenEntity = RefreshToken.Create(
				user.Id,
                refreshTokenString,
                refreshTokenExpiry
                );

			await _refreshTokenRepository.AddAsync(refreshTokenEntity, ct);
			await _unitOfWork.Do();

			_logger.LogInformation("User logged in successfully with email {Email}", input.Email);

			return new AuthenticationResponse(accessToken, refreshTokenString);
		} catch (Exception ex)
		{
			_logger.LogError(ex, "An error occurred during login for email {Email}", input.Email);
			throw;
		}
	}
}
