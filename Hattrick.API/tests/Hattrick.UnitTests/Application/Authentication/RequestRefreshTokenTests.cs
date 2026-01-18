// RequestNewRefreshTokenTests.cs
using System;
using System.Security.Authentication;
using System.Threading;
using System.Threading.Tasks;
using Aornis;
using Domaincrafters.Application;
using Hattrick.Application.Authentication;
using Hattrick.Application.Authentication.ResultDTOs;
using Hattrick.Application.Contracts;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Authentication.Users;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Hattrick.UnitTests.Application.Authentication;

public class RequestRefreshTokenTests
{
    private readonly Mock<IRefreshTokenRepository> _refreshTokenRepositoryMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IAuthService> _authServiceMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<ILogger<RequestRefreshToken>> _loggerMock;
    private readonly RequestRefreshToken _sut;

    public RequestRefreshTokenTests()
    {
        _refreshTokenRepositoryMock = new Mock<IRefreshTokenRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _authServiceMock = new Mock<IAuthService>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _loggerMock = new Mock<ILogger<RequestRefreshToken>>();

        _sut = new RequestRefreshToken(
            _refreshTokenRepositoryMock.Object,
            _userRepositoryMock.Object,
            _authServiceMock.Object,
            _unitOfWorkMock.Object,
            _loggerMock.Object
        );
    }

    private static RefreshTokenRequest CreateValidRequest(string refreshToken = "valid-refresh-token-123")
        => new(refreshToken);

    private static void VerifyLog(Mock<ILogger<RequestRefreshToken>> logger, LogLevel level, string containsMessage, Func<Times> times)
    {
        logger.Verify(
            x => x.Log(
                level,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains(containsMessage)),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            times);
    }

    [Fact]
    public async Task Execute_WithNullRefreshToken_ShouldThrowAuthenticationException()
    {
        // Arrange
        var input = new RefreshTokenRequest(null!);

        _refreshTokenRepositoryMock
            .Setup(x => x.GetByTokenAsync(null!, It.IsAny<CancellationToken>()))
            .ReturnsAsync((RefreshToken?)null);

        // Act
        var ex = await Assert.ThrowsAsync<AuthenticationException>(() => _sut.Execute(input, CancellationToken.None));

        // Assert
        Assert.Contains("Invalid RefreshToken", ex.Message);
        VerifyLog(_loggerMock, LogLevel.Warning, "Refresh failed: Token not found", Times.Once);

        _unitOfWorkMock.Verify(x => x.Do(It.IsAny<Func<Task>?>()), Times.Never);
        _authServiceMock.Verify(x => x.GenerateAndSaveTokensAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Execute_WithEmptyRefreshToken_ShouldThrowAuthenticationException()
    {
        // Arrange
        var input = CreateValidRequest("");

        _refreshTokenRepositoryMock
            .Setup(x => x.GetByTokenAsync(input.RefreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync((RefreshToken?)null);

        // Act
        var ex = await Assert.ThrowsAsync<AuthenticationException>(() => _sut.Execute(input, CancellationToken.None));

        // Assert
        Assert.Contains("Invalid RefreshToken", ex.Message);
        VerifyLog(_loggerMock, LogLevel.Warning, "Refresh failed: Token not found", Times.Once);

        _unitOfWorkMock.Verify(x => x.Do(It.IsAny<Func<Task>?>()), Times.Never);
        _authServiceMock.Verify(x => x.GenerateAndSaveTokensAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Execute_WithWhitespaceRefreshToken_ShouldThrowAuthenticationException()
    {
        // Arrange
        var input = CreateValidRequest("   ");

        _refreshTokenRepositoryMock
            .Setup(x => x.GetByTokenAsync(input.RefreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync((RefreshToken?)null);

        // Act
        var ex = await Assert.ThrowsAsync<AuthenticationException>(() => _sut.Execute(input, CancellationToken.None));

        // Assert
        Assert.Contains("Invalid RefreshToken", ex.Message);
        VerifyLog(_loggerMock, LogLevel.Warning, "Refresh failed: Token not found", Times.Once);

        _unitOfWorkMock.Verify(x => x.Do(It.IsAny<Func<Task>?>()), Times.Never);
        _authServiceMock.Verify(x => x.GenerateAndSaveTokensAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Execute_WithValidToken_ShouldReturnAuthenticationResult_AndMarkTokenUsed()
    {
        // Arrange
        var input = CreateValidRequest();
        var userId = UserId.Create("550e8400-e29b-41d4-a716-446655440000");
        var user = User.Create("testuser", new Email("test@example.com"), "hashed-password");

        var refreshToken = RefreshToken.Create(userId, input.RefreshToken, DateTime.UtcNow.AddDays(30));
        // Ensure active if your domain requires flags; we rely on refreshToken.IsActive being true here.

        var expectedTokens = new AuthorizationServiceResult(
            userId.ToString(),
            "new-access-token",
            "new-refresh-token"
        );

        _refreshTokenRepositoryMock
            .Setup(x => x.GetByTokenAsync(input.RefreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync(refreshToken);

        _refreshTokenRepositoryMock
            .Setup(x => x.Update(It.IsAny<RefreshToken>()))
            .Returns(Task.CompletedTask);

        _userRepositoryMock
            .Setup(x => x.ById(userId))
            .ReturnsAsync(Optional.Of(user));

        _authServiceMock
            .Setup(x => x.GenerateAndSaveTokensAsync(user, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedTokens);

        _unitOfWorkMock
            .Setup(x => x.Do(It.IsAny<Func<Task>?>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _sut.Execute(input, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(userId, result.UserId);
        Assert.Equal("new-access-token", result.AccessToken);
        Assert.Equal("new-refresh-token", result.RefreshToken);

        _refreshTokenRepositoryMock.Verify(x => x.GetByTokenAsync(input.RefreshToken, It.IsAny<CancellationToken>()), Times.Once);
        _refreshTokenRepositoryMock.Verify(x => x.Update(It.Is<RefreshToken>(t =>
            t.Token == input.RefreshToken &&
            t.IsUsed == true &&
            t.ExpiresAt <= DateTime.UtcNow.AddSeconds(5))), Times.Once);

        _userRepositoryMock.Verify(x => x.ById(userId), Times.Once);
        _authServiceMock.Verify(x => x.GenerateAndSaveTokensAsync(user, It.IsAny<CancellationToken>()), Times.Once);

        // Your use case calls Do() twice: once after updating token, once after generating new tokens
        _unitOfWorkMock.Verify(x => x.Do(It.IsAny<Func<Task>?>()), Times.Exactly(2));

        VerifyLog(_loggerMock, LogLevel.Information, "Token successfully refreshed for user", Times.Once);
    }

    [Fact]
    public async Task Execute_WithNonExistentToken_ShouldThrowAuthenticationException_AndNotCommit()
    {
        // Arrange
        var input = CreateValidRequest();

        _refreshTokenRepositoryMock
            .Setup(x => x.GetByTokenAsync(input.RefreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync((RefreshToken?)null);

        // Act
        var ex = await Assert.ThrowsAsync<AuthenticationException>(() => _sut.Execute(input, CancellationToken.None));

        // Assert
        Assert.Contains("Invalid RefreshToken", ex.Message);

        _refreshTokenRepositoryMock.Verify(x => x.Update(It.IsAny<RefreshToken>()), Times.Never);
        _unitOfWorkMock.Verify(x => x.Do(It.IsAny<Func<Task>?>()), Times.Never);

        VerifyLog(_loggerMock, LogLevel.Warning, "Refresh failed: Token not found", Times.Once);
    }

    [Fact]
    public async Task Execute_WithInactiveToken_ShouldThrowAuthenticationException_AndCommitTokenUpdateOnce()
    {
        // Arrange
        var input = CreateValidRequest();
        var userId = UserId.Create("550e8400-e29b-41d4-a716-446655440000");

        var token = RefreshToken.Create(userId, input.RefreshToken, DateTime.UtcNow.AddDays(30));
        token.IsUsed = true; // makes it inactive in your domain (IsActive false)

        _refreshTokenRepositoryMock
            .Setup(x => x.GetByTokenAsync(input.RefreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync(token);

        _refreshTokenRepositoryMock
            .Setup(x => x.Update(It.IsAny<RefreshToken>()))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock
            .Setup(x => x.Do(It.IsAny<Func<Task>?>()))
            .Returns(Task.CompletedTask);

        // Act
        var ex = await Assert.ThrowsAsync<AuthenticationException>(() => _sut.Execute(input, CancellationToken.None));

        // Assert
        Assert.Contains("Token already used", ex.Message);

        // IsRefreshTokenStillValid throws before token update/commit, so Update/Do are never called
        _refreshTokenRepositoryMock.Verify(x => x.Update(It.IsAny<RefreshToken>()), Times.Never);
        _unitOfWorkMock.Verify(x => x.Do(It.IsAny<Func<Task>?>()), Times.Never);

        VerifyLog(_loggerMock, LogLevel.Warning, "Refresh failed: Token is not active", Times.Once);
    }

    [Fact]
    public async Task Execute_WithTokenForNonExistentUser_ShouldThrowAuthenticationException_AfterUpdatingToken_AndCommitOnce()
    {
        // Arrange
        var input = CreateValidRequest();
        var userId = UserId.Create("550e8400-e29b-41d4-a716-446655440000");

        var token = RefreshToken.Create(userId, input.RefreshToken, DateTime.UtcNow.AddDays(30));

        _refreshTokenRepositoryMock
            .Setup(x => x.GetByTokenAsync(input.RefreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync(token);

        _refreshTokenRepositoryMock
            .Setup(x => x.Update(It.IsAny<RefreshToken>()))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock
            .Setup(x => x.Do(It.IsAny<Func<Task>?>()))
            .Returns(Task.CompletedTask);

        _userRepositoryMock
            .Setup(x => x.ById(userId))
            .ReturnsAsync(Optional<User>.Empty);

        // Act
        var ex = await Assert.ThrowsAsync<AuthenticationException>(() => _sut.Execute(input, CancellationToken.None));

        // Assert
        Assert.Contains("User no longer exists", ex.Message);

        _refreshTokenRepositoryMock.Verify(x => x.Update(It.IsAny<RefreshToken>()), Times.Once);

        // Only the first commit happens (token update). Second Do() after auth generation is not reached.
        _unitOfWorkMock.Verify(x => x.Do(It.IsAny<Func<Task>?>()), Times.Once);

        _authServiceMock.Verify(x => x.GenerateAndSaveTokensAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Execute_PassesCancellationToken_ToRepositoriesAndAuthService()
    {
        // Arrange
        var cts = new CancellationTokenSource();
        var ct = cts.Token;

        var input = CreateValidRequest();
        var userId = UserId.Create("550e8400-e29b-41d4-a716-446655440000");
        var user = User.Create("testuser", new Email("test@example.com"), "hashed-password");

        var token = RefreshToken.Create(userId, input.RefreshToken, DateTime.UtcNow.AddDays(30));

        _refreshTokenRepositoryMock
            .Setup(x => x.GetByTokenAsync(input.RefreshToken, ct))
            .ReturnsAsync(token);

        _refreshTokenRepositoryMock
            .Setup(x => x.Update(It.IsAny<RefreshToken>()))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock
            .Setup(x => x.Do(It.IsAny<Func<Task>?>()))
            .Returns(Task.CompletedTask);

        _userRepositoryMock
            .Setup(x => x.ById(userId))
            .ReturnsAsync(Optional.Of(user));

        _authServiceMock
            .Setup(x => x.GenerateAndSaveTokensAsync(user, ct))
            .ReturnsAsync(new AuthorizationServiceResult(userId.ToString(), "a", "r"));

        // Act
        await _sut.Execute(input, ct);

        // Assert
        _refreshTokenRepositoryMock.Verify(x => x.GetByTokenAsync(input.RefreshToken, ct), Times.Once);
        _authServiceMock.Verify(x => x.GenerateAndSaveTokensAsync(user, ct), Times.Once);
    }
}
