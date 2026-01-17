using Hattrick.Domain.Authentication;
using Hattrick.Domain.Authentication.Users;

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

        Assert.Contains("Email cannot be empty or whitespace", ex.Message);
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
    public void NewUser_AuthTokens_ShouldNeverBeNull()
    {
        // Arrange & Act
        User user = CreateValidUser();

        // Assert
        Assert.NotNull(user.AuthTokens);
    }

    // Email class tests
    [Fact]
    public void Email_Create_WithValidEmail_ShouldCreateEmail()
    {
        // Arrange & Act
        Email email = new Email("test@example.com");

        // Assert
        Assert.Equal("test@example.com", email.Value);
    }

    [Fact]
    public void Email_Create_WithValidEmailWithUppercase_ShouldNormalizeToLowercase()
    {
        // Arrange & Act
        Email email = new Email("TEST@EXAMPLE.COM");

        // Assert
        Assert.Equal("test@example.com", email.Value);
    }

    [Fact]
    public void Email_ToString_ShouldReturnValue()
    {
        // Arrange
        Email email = new Email("test@example.com");

        // Act
        string result = email.ToString();

        // Assert
        Assert.Equal("test@example.com", result);
    }

    [Fact]
    public void Email_Create_WithTooLongEmail_ShouldThrowArgumentException()
    {
        // Arrange
        string longEmail = new string('a', 255) + "@example.com";

        // Act & Assert
        Exception ex = Assert.Throws<ArgumentException>(() => new Email(longEmail));
        Assert.Contains("Email is not valid", ex.Message);
    }

    // RefreshToken tests
    [Fact]
    public void RefreshToken_Create_WithValidData_ShouldCreateRefreshToken()
    {
        // Arrange
        UserId userId = UserId.Create();
        string token = "valid-token";
        DateTime expiresAt = DateTime.UtcNow.AddHours(1);

        // Act
        RefreshToken refreshToken = RefreshToken.Create(userId, token, expiresAt);

        // Assert
        Assert.Equal(userId, refreshToken.UserId);
        Assert.Equal(token, refreshToken.Token);
        Assert.Equal(expiresAt, refreshToken.ExpiresAt);
        Assert.False(refreshToken.IsRevoked);
        Assert.False(refreshToken.IsUsed);
        Assert.True(refreshToken.IsActive);
    }

    [Fact]
    public void RefreshToken_Create_WithEmptyToken_ShouldThrowInvalidOperationException()
    {
        // Arrange
        UserId userId = UserId.Create();
        DateTime expiresAt = DateTime.UtcNow.AddHours(1);

        // Act & Assert
        Exception ex = Assert.Throws<InvalidOperationException>(() => 
            RefreshToken.Create(userId, "", expiresAt));
        Assert.Contains("Token cannot be empty", ex.Message);
    }

    [Fact]
    public void RefreshToken_Create_WithWhitespaceToken_ShouldThrowInvalidOperationException()
    {
        // Arrange
        UserId userId = UserId.Create();
        DateTime expiresAt = DateTime.UtcNow.AddHours(1);

        // Act & Assert
        Exception ex = Assert.Throws<InvalidOperationException>(() => 
            RefreshToken.Create(userId, "   ", expiresAt));
        Assert.Contains("Token cannot be empty", ex.Message);
    }

    [Fact]
    public void RefreshToken_Create_WithExpirationBeforeCreation_ShouldThrowInvalidOperationException()
    {
        // Arrange
        UserId userId = UserId.Create();
        string token = "valid-token";
        DateTime expiresAt = DateTime.UtcNow.AddHours(-1);

        // Act & Assert
        Exception ex = Assert.Throws<InvalidOperationException>(() => 
            RefreshToken.Create(userId, token, expiresAt));
        Assert.Contains("Expiration date must be after creation date", ex.Message);
    }

    [Fact]
    public void RefreshToken_Revoke_ShouldSetIsRevokedToTrue()
    {
        // Arrange
        UserId userId = UserId.Create();
        RefreshToken refreshToken = RefreshToken.Create(userId, "token", DateTime.UtcNow.AddHours(1));

        // Act
        refreshToken.Revoke();

        // Assert
        Assert.True(refreshToken.IsRevoked);
        Assert.False(refreshToken.IsActive);
    }

    [Fact]
    public void RefreshToken_Revoke_WhenAlreadyRevoked_ShouldNotThrow()
    {
        // Arrange
        UserId userId = UserId.Create();
        RefreshToken refreshToken = RefreshToken.Create(userId, "token", DateTime.UtcNow.AddHours(1));
        refreshToken.Revoke();

        // Act & Assert - Should not throw
        refreshToken.Revoke();
        Assert.True(refreshToken.IsRevoked);
    }

    [Fact]
    public void RefreshToken_IsActive_WhenExpired_ShouldReturnFalse()
    {
        // Arrange
        UserId userId = UserId.Create();
        RefreshToken refreshToken = RefreshToken.Create(userId, "token", DateTime.UtcNow.AddHours(1));
        
        // Manually set expiration to past to test IsActive logic
        refreshToken.ExpiresAt = DateTime.UtcNow.AddSeconds(-1);

        // Act & Assert
        Assert.False(refreshToken.IsActive);
    }

    [Fact]
    public void RefreshToken_IsActive_WhenUsed_ShouldReturnFalse()
    {
        // Arrange
        UserId userId = UserId.Create();
        RefreshToken refreshToken = RefreshToken.Create(userId, "token", DateTime.UtcNow.AddHours(1));
        refreshToken.IsUsed = true;

        // Act & Assert
        Assert.False(refreshToken.IsActive);
    }

    // Additional User tests
    [Fact]
    public void Create_WithEmptyPasswordHash_ShouldCreateUser()
    {
        // Arrange
        string username = "testuser";
        Email email = new Email("test@example.com");

        // Act
        User user = User.Create(username, email, "");

        // Assert
        Assert.NotNull(user);
        Assert.Equal(username, user.Username);
        Assert.Equal(email, user.Email);
        Assert.Equal("", user.PasswordHash);
    }

    [Fact]
    public void Create_WithNullPasswordHash_ShouldCreateUser()
    {
        // Arrange
        string username = "testuser";
        Email email = new Email("test@example.com");

        // Act
        User user = User.Create(username, email, null!);

        // Assert
        Assert.NotNull(user);
        Assert.Equal(username, user.Username);
        Assert.Equal(email, user.Email);
        Assert.Null(user.PasswordHash);
    }

    // UserId tests
    [Fact]
    public void UserId_Create_WithNoParameters_ShouldCreateUserId()
    {
        // Act
        UserId userId = UserId.Create();

        // Assert
        Assert.NotNull(userId);
        Assert.NotEmpty(userId.ToString());
    }

    [Fact]
    public void UserId_Create_WithEmptyString_ShouldCreateUserId()
    {
        // Act
        UserId userId = UserId.Create("");

        // Assert
        Assert.NotNull(userId);
    }

    [Fact]
    public void UserId_Create_WithValidId_ShouldCreateUserId()
    {
        // Arrange
        string validId = "550e8400-e29b-41d4-a716-446655440000";

        // Act
        UserId userId = UserId.Create(validId);

        // Assert
        Assert.NotNull(userId);
        Assert.Equal(validId, userId.ToString());
    }

    // EF Constructor tests
    [Fact]
    public void User_EFConstructor_ShouldCreateInstance()
    {
        // Arrange & Act - Use reflection to call parameterless constructor
        var constructor = typeof(User).GetConstructor(
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance,
            null, 
            Type.EmptyTypes, 
            null);

        var user = (User)constructor!.Invoke(null);

        // Assert
        Assert.NotNull(user);
        Assert.NotNull(user.Id);
        Assert.Equal(string.Empty, user.Username);
        Assert.NotNull(user.Email);
        Assert.Equal(string.Empty, user.Email.Value);
        Assert.Equal(string.Empty, user.PasswordHash);
        Assert.NotNull(user.AuthTokens);
        Assert.Empty(user.AuthTokens);
    }

    [Fact]
    public void RefreshToken_EFConstructor_ShouldCreateInstance()
    {
        // Arrange & Act - Use reflection to call parameterless constructor
        var constructor = typeof(RefreshToken).GetConstructor(
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance,
            null, 
            Type.EmptyTypes, 
            null);

        var refreshToken = (RefreshToken)constructor!.Invoke(null);

        // Assert
        Assert.NotNull(refreshToken);
        Assert.NotNull(refreshToken.Id);
        Assert.NotNull(refreshToken.UserId);
        Assert.Equal(string.Empty, refreshToken.Token);
        Assert.False(refreshToken.IsRevoked);
        Assert.False(refreshToken.IsUsed);
        Assert.NotNull(refreshToken.CreatedAt);
        Assert.NotNull(refreshToken.ExpiresAt);
        Assert.Null(refreshToken.User); // This covers the User property
    }
}