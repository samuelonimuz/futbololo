using System;
using Hattrick.Domain.Authentication;

public interface ITokenGenerator
{
	string GenerateAccessToken(User user);
	string GenerateRefreshToken();
    
}
