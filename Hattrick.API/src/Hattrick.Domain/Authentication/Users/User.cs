using Domaincrafters.Domain;

namespace Hattrick.Domain.Authentication.Users;

public sealed class UserId(string? id = "") : UuidEntityId(id)
{
	public static UserId Create(string id = "") => new UserId(id);
}

public class User : Entity<UserId>
{
	public string Username { get; private set; }
	public Email Email { get; private set; } 
	public string PasswordHash { get; private set; }
	
	// not used yet, kept for later implementation
	private readonly List<RefreshToken> _authTokens = new();
	public IReadOnlyCollection<RefreshToken> AuthTokens => _authTokens.AsReadOnly();
	
    public User() : base(new UserId())
    {
        Username = string.Empty;
        Email = new Email();
        PasswordHash = string.Empty;
        _authTokens = new List<RefreshToken>();
    }

    private User(UserId userId, string username, Email email, string password) : base(userId)
    {
		Username = username;
		Email = email;
		PasswordHash = password;
    }
	public static User Create(string username, Email email, string password)
	{
		User user = new User(new UserId(), username, email, password);

		user.ValidateState();
		return user;
    }

    public override void ValidateState()
    {
		EnsureValidUsername();
		EnsureValidEmail();
		EnsureValidPasswordHash();
    }

    private void EnsureValidPasswordHash()
    {
	    if (string.IsNullOrWhiteSpace(PasswordHash))
	    {
		    throw new ArgumentException("PasswordHash cannot be empty or have whitespace.");
	    }
    }

    private void EnsureValidEmail()
    {
	    if (string.IsNullOrWhiteSpace(Email.Value))
		    throw new ArgumentException("Email cannot be null.");
    }

    private void EnsureValidUsername()
	{
		if (string.IsNullOrWhiteSpace(Username))
		{
			throw new ArgumentException("Username cannot be empty or have whitespace.");
        }
    }
}
