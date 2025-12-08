using System;
using Microsoft.AspNetCore.Identity;
using Hattrick.Application.Contracts;

namespace Hattrick.Infrastructure.Security;

public class PasswordHashingService : IPasswordHashingService
{
    private readonly IPasswordHasher<object> _passwordHasher;

    public PasswordHashingService(IPasswordHasher<object> passwordHasher)
    {
        _passwordHasher = passwordHasher;
    }

    public string Hash(string password)
    {
        return _passwordHasher.HashPassword(new object(), password);
    }

    public bool Verify(string hashedPassword, string password)
    {
        var result = _passwordHasher.VerifyHashedPassword(new object(), hashedPassword, password);

        return result == PasswordVerificationResult.Success ||
               result == PasswordVerificationResult.SuccessRehashNeeded;
    }
}