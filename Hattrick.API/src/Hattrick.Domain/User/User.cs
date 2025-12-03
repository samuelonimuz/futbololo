using Domaincrafters.Domain;
using System;
using System.Security.Cryptography.X509Certificates;
public sealed class UserId(string? id = "") : UuidEntityId(id)
{
}

public class User
{
	public User()
	{
	}
}
