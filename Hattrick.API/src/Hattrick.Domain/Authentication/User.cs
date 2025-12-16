using Domaincrafters.Domain;
using Hattrick.Domain.Clubs;

namespace Hattrick.Domain.Authentication;
public sealed class UserId(string? id = "") : UuidEntityId(id);

public class User : Entity<UserId>
{
	public string Username { get; private set; }
	public Email Email { get; private set; } 
	public string PasswordHash { get; private set; }
	public Manager? Manager { get; set; }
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

	public void CreateManager(string displayName, List<string> titles, Status status, ClubId? currentClubId = null)
	{
		if (Manager != null)
			throw new InvalidOperationException("User already has a manager.");
		Manager = Manager.Create(displayName, titles, status, currentClubId);
	}

    public override void ValidateState()
    {
		EnsureValidUsername();
		EnsureEmailNotNull();
		// Email validates itself on creation
    }

    private void EnsureEmailNotNull()
    {
	    if (Email is null)
		    throw new ArgumentNullException(nameof(Email));
    }

    private void EnsureValidUsername()
	{
		if (string.IsNullOrWhiteSpace(Username))
		{
			throw new ArgumentException("Username cannot be empty or have whitespace.");
        }
    }
}
