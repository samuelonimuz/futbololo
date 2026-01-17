using System.Threading;
using System.Threading.Tasks;
using Hattrick.Application.Services;
using Hattrick.Application.Contracts;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Authentication.Users;
using Moq;
using Xunit;

namespace Hattrick.UnitTests.Application.Services;

public class AuthServiceTests
{
    [Fact]
    public async Task GenerateAndSaveTokensAsync_GeneratesTokensAndSavesRefreshToken()
    {
        // Arrange
        var tokenGenMock = new Mock<ITokenGenerator>();
        var refreshRepoMock = new Mock<IRefreshTokenRepository>();

        var user = User.Create("tester", new Email("a@b.com"), "pwd");

        tokenGenMock.Setup(t => t.GenerateAccessToken(user)).Returns("access-token");
        tokenGenMock.Setup(t => t.GenerateRefreshToken()).Returns("refresh-token-xyz");

        refreshRepoMock.Setup(r => r.AddAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var sut = new AuthService(tokenGenMock.Object, refreshRepoMock.Object);

        // Act
        var result = await sut.GenerateAndSaveTokensAsync(user, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(user.Id.ToString(), result.UserId);
        Assert.Equal("access-token", result.AccessToken);
        Assert.Equal("refresh-token-xyz", result.RefreshToken);

        refreshRepoMock.Verify(r => r.AddAsync(It.Is<RefreshToken>(t =>
            t.Token == "refresh-token-xyz" &&
            t.UserId == user.Id &&
            t.ExpiresAt > System.DateTime.UtcNow.AddDays(6)
        ), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GenerateAndSaveTokensAsync_PassesCancellationTokenToRepository()
    {
        // Arrange
        var tokenGenMock = new Mock<ITokenGenerator>();
        var refreshRepoMock = new Mock<IRefreshTokenRepository>();

        var user = User.Create("tester2", new Email("x@y.com"), "pwd");

        tokenGenMock.Setup(t => t.GenerateAccessToken(user)).Returns("a");
        tokenGenMock.Setup(t => t.GenerateRefreshToken()).Returns("r");

        var cts = new CancellationTokenSource();
        var ct = cts.Token;

        refreshRepoMock.Setup(r => r.AddAsync(It.IsAny<RefreshToken>(), ct)).Returns(Task.CompletedTask);

        var sut = new AuthService(tokenGenMock.Object, refreshRepoMock.Object);

        // Act
        await sut.GenerateAndSaveTokensAsync(user, ct);

        // Assert
        refreshRepoMock.Verify(r => r.AddAsync(It.IsAny<RefreshToken>(), ct), Times.Once);
    }
}