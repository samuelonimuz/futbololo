using Hattrick.Domain.Authentication;

namespace Hattrick.UnitTests.Domain.Authentication;

public class UserTests
{
    private static User CreateValidUser(
        string username = "testuser",
        string email = "test@example.com",
        string passwordHash = "hashed-password")
    {
        return User.Create(
            username,
            new Email(email),
            passwordHash
        );
    }
    
    [Fact]
    public void Create_WithValidData_ShouldCreateUser()
    {
        // Arrange
        string username = "john_doe";
        Email email = new Email("john@example.com");
        string passwordHash = "hashed-password";

        // Act
        User user = User.Create(username, email, passwordHash);

        // Assert
        Assert.NotNull(user);
        Assert.Equal(username, user.Username);
        Assert.Equal(email, user.Email);
        Assert.Equal(passwordHash, user.PasswordHash);
        Assert.Null(user.Manager);
        Assert.Empty(user.AuthTokens);
    }
    
    [Fact]
    public void Create_WithEmptyUsername_ShouldThrowInvalidOperationException()
    {
        // Arrange
        Email email = new Email("john@example.com");

        // Act & Assert
        Exception ex = Assert.Throws<ArgumentException>(() =>
            User.Create("", email, "hash"));

        Assert.Contains("Username cannot be empty or have whitespace.", ex.Message);
    }

    [Fact]
    public void Create_WithWhitespaceUsername_ShouldThrowInvalidOperationException()
    {
        // Arrange
        Email email = new Email("john@example.com");

        // Act & Assert
        Exception ex = Assert.Throws<ArgumentException>(() =>
            User.Create("   ", email, "hash"));

        Assert.Contains("Username cannot be empty or have whitespace.", ex.Message);
    }
    
    [Fact]
    public void Create_WithInvalidEmail_ShouldThrowArgumentException()
    {
        // Act & Assert
        Exception ex = Assert.Throws<ArgumentException>(() =>
            new Email("invalid-email"));

        Assert.Contains("Email is not valid", ex.Message);
    }

    [Fact]
    public void Create_WithEmptyEmail_ShouldThrowArgumentException()
    {
        // Act & Assert
        Exception ex = Assert.Throws<ArgumentException>(() =>
            new Email(""));

        Assert.Contains("Email is not valid", ex.Message);
    }

    [Fact]
    public void Create_WithNullEmail_ShouldThrowException()
    {
        // Act & Assert
        Exception ex = Assert.Throws<ArgumentNullException>(() =>
            User.Create("john", null!, "hash"));

        Assert.NotNull(ex);
    }
    
    [Fact]
    public void CreateManager_WithValidData_ShouldAssignManager()
    {
        // Arrange
        User user = CreateValidUser();
        string displayName = "Sir Alex";
        List<string> titles = new() { "Champion" };
        Status status = Status.Hired;

        // Act
        user.CreateManager(displayName, titles, status);

        // Assert
        Assert.NotNull(user.Manager);
        Assert.Equal(displayName, user.Manager.DisplayName);
        Assert.Equal(status, user.Manager.Status);
    }

    [Fact]
    public void CreateManager_WhenManagerAlreadyExists_ShouldNotBeAllowed()
    {
        // Arrange
        User user = CreateValidUser();
        user.CreateManager("Manager 1", new List<string>(), Status.Hired);

        // Act
        Exception ex = Assert.Throws<InvalidOperationException>(() => 
                user.CreateManager("Manager 2", new List<string>(), Status.Hired)
            );

        // Assert
        Assert.Equal("Manager 1", user.Manager!.DisplayName);
        Assert.Contains("User already has a manager.", ex.Message);
    }
    
    [Fact]
    public void NewUser_AuthTokens_ShouldNeverBeNull()
    {
        // Arrange & Act
        User user = CreateValidUser();

        // Assert
        Assert.NotNull(user.AuthTokens);
    }


}