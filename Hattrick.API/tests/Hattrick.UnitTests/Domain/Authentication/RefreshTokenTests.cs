using Hattrick.Domain.Authentication;
using Hattrick.Domain.Authentication.Users;

namespace Hattrick.UnitTests.Domain.Authentication;

public class RefreshTokenTests
{
    private static RefreshToken CreateValidRefreshToken(
        UserId? userId = null,
        string token = "valid-refresh-token",
        DateTime? expiresAt = null)
    {
        return RefreshToken.Create(
            userId ?? new UserId(),
            token,
            expiresAt ?? DateTime.UtcNow.AddDays(7)
        );
    }
    
    [Fact]
    public void Create_WithValidData_ShouldCreateRefreshToken()
    {
        // Arrange
        UserId userId = new UserId();
        string token = "valid-token";
        DateTime expiresAt = DateTime.UtcNow.AddDays(1);

        // Act
        RefreshToken refreshToken = RefreshToken.Create(userId, token, expiresAt);

        // Assert
        Assert.NotNull(refreshToken);
        Assert.Equal(userId, refreshToken.UserId);
        Assert.Equal(token, refreshToken.Token);
        Assert.False(refreshToken.IsRevoked);
        Assert.False(refreshToken.IsUsed);
        Assert.True(refreshToken.ExpiresAt > refreshToken.CreatedAt);
        Assert.True(refreshToken.IsActive);
    }

    [Fact]
    public void Create_WithEmptyToken_ShouldThrowException()
    {
        // Arrange
        UserId userId = new UserId();
        string token = "";
        DateTime expiresAt = DateTime.UtcNow.AddDays(1);

        // Act & Assert
        Exception ex = Assert.Throws<InvalidOperationException>(
            () => RefreshToken.Create(userId, token, expiresAt));

        Assert.Contains("Token cannot be empty", ex.Message);
    }

    [Fact]
    public void Create_WithExpirationBeforeCreation_ShouldThrowException()
    {
        // Arrange
        UserId userId = new UserId();
        DateTime expiresAt = DateTime.UtcNow.AddSeconds(-1);

        // Act & Assert
        Exception ex = Assert.Throws<InvalidOperationException>(
            () => RefreshToken.Create(userId, "token", expiresAt));

        Assert.Contains("Expiration date must be after creation date", ex.Message);
    }

    [Fact]
    public void Revoke_ShouldSetIsRevokedToTrue()
    {
        // Arrange
        RefreshToken refreshToken = CreateValidRefreshToken();

        // Act
        refreshToken.Revoke();

        // Assert
        Assert.True(refreshToken.IsRevoked);
        Assert.False(refreshToken.IsActive);
    }

    [Fact]
    public void Revoke_WhenAlreadyRevoked_ShouldDoNothing()
    {
        // Arrange
        RefreshToken refreshToken = CreateValidRefreshToken();
        refreshToken.Revoke();

        // Act
        refreshToken.Revoke();

        // Assert
        Assert.True(refreshToken.IsRevoked);
    }
}