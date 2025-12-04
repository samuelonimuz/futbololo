using Domaincrafters.Domain;
using System;

namespace Hattrick.Domain.Authentication;
public sealed class UserId(string? id = "") : UuidEntityId(id);

public class User : Entity<UserId>
{
	public string Username { get; private set; }
	public string Email { get; private set; }
	public string PasswordHash { get; private set; }
	public Manager? Manager { get; set; }
    public ICollection<RefreshToken> AuthTokens { get; set; } = new List<RefreshToken>();

    public User() : base(new UserId())
    {
        Username = string.Empty;
        Email = string.Empty;
        PasswordHash = string.Empty;
        AuthTokens = new List<RefreshToken>();
    }

    private User(UserId userId, string username, string email, string password) : base(userId)
    {
		Username = username;
		Email = email;
		PasswordHash = password;
    }
	public static User Create(string username, string email, string password)
	{
		User user = new User(new UserId(), username, email, password);

		user.ValidateState();
		return user;
    }

    public override void ValidateState()
    {
		EnsureValidUsername();
		EnsureValidEmail();
    }
	private void EnsureValidUsername()
	{
		if (string.IsNullOrWhiteSpace(Username))
		{
			throw new InvalidOperationException("Username cannot be empty.");
        }
    }
	private void EnsureValidEmail()
	{
		if (string.IsNullOrWhiteSpace(Email) || !Email.Contains("@"))
		{
			throw new InvalidOperationException("Email is not valid.");
        }
    }
}
