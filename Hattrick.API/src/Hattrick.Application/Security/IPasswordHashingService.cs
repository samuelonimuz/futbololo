using System;

namespace Hattrick.Application.Security;

public interface IPasswordHashingService
{
    string Hash(string password);
    bool Verify(string hashedPassword, string password);
}
