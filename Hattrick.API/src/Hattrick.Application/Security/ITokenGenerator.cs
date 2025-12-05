using System;

public interface ITokenGenerator
{
	public ITokenGenerator()
	{
		string GenerateAccesssToken(User user);
		string GenerateRefreshToken();
    }
}
