using System;

namespace Hattrick.Application.Contracts;

public interface IPasswordHashingService
{
    string Hash(string password);
    bool Verify(string hashedPassword, string password);
}
