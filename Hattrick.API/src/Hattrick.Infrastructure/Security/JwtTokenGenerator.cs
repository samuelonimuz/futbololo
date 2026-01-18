using System.Text;
using System;
using System.Security.Claims;
using Microsoft.Extensions.Configuration;
using Hattrick.Application.Contracts;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Authentication.Users;

namespace Hattrick.Infrastructure.Security;

public class JwtTokenGenerator : ITokenGenerator
{
	private readonly IConfiguration _config;

	public JwtTokenGenerator(IConfiguration config)
	{
		_config = config;
    }

	public string GenerateAccessToken(User user)
	{
		var claims = new[]
		{
			new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
			new Claim(JwtRegisteredClaimNames.Email, user.Email.ToString()),
        };

		var secret = _config["JwtSettings:Secret"] ?? throw new InvalidOperationException("JwtSettings:Secret not found in configuration");
		var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
		var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

		var token = new JwtSecurityToken(
			issuer: _config["JwtSettings:Issuer"],
			audience: _config["JwtSettings:Audience"],
			claims: claims,
			expires: DateTime.UtcNow.AddMinutes(15),
			signingCredentials: creds);
		
		return new JwtSecurityTokenHandler().WriteToken(token);
    }

	public string GenerateRefreshToken()
	{
        return Convert.ToBase64String(Guid.NewGuid().ToByteArray());
    }
}
