using System;
using Hattrick.Domain.Authentication;

namespace Hattrick.Application.Contracts;
public interface ITokenGenerator
{
	string GenerateAccessToken(User user);
	string GenerateRefreshToken();
    
}
