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
        ValidateInput(password);
        return _passwordHasher.HashPassword(new object(), password);
    }

    public bool Verify(string hashedPassword, string password)
    {
        ValidateInput(password);
        var result = _passwordHasher.VerifyHashedPassword(new object(), hashedPassword, password);

        return result == PasswordVerificationResult.Success ||
               result == PasswordVerificationResult.SuccessRehashNeeded;
    }
    private static void ValidateInput(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException("Password cannot be null or whitespace.", nameof(password));
        }
    }
}