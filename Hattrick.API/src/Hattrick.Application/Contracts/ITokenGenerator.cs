using System;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Authentication.Users;

namespace Hattrick.Application.Contracts;
public interface ITokenGenerator
{
	string GenerateAccessToken(User user);
	string GenerateRefreshToken();
    
}
