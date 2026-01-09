using System.Security.Authentication;
using Aornis;
using Domaincrafters.Application;
using Hattrick.Application.Authentication;
using Hattrick.Application.Authentication.ResultDTOs;
using Hattrick.Application.Contracts;
using Hattrick.Domain.Authentication;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hattrick.UnitTests.Application.Authentication;

public class LoginUserTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock = new();
    private readonly Mock<IPasswordHashingService> _passwordHashingServiceMock = new();
    private readonly Mock<IAuthService> _authServiceMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<ILogger<LoginUser>> _loggerMock = new();

    private readonly LoginUser _sut;

    public LoginUserTests()
    {
        _sut = new LoginUser(
            _userRepositoryMock.Object,
            _passwordHashingServiceMock.Object,
            _authServiceMock.Object,
            _unitOfWorkMock.Object,
            _loggerMock.Object
        );
    }

    private static LoginUserInput CreateInput(
        string email = "test@example.com",
        string password = "password123")
        => new(new Email(email), password);

    private static void VerifyLog(Mock<ILogger<LoginUser>> logger, LogLevel level, string containsMessage, Times times)
    {
        logger.Verify(
            x => x.Log(
                level,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains(containsMessage, StringComparison.Ordinal)),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            times);
    }

    [Fact]
    public async Task Execute_WithValidCredentials_ReturnsAuthenticationResult_AndPersistsTokens()
    {
        // Arrange
        var input = CreateInput();
        var user = User.Create("testuser", input.Email, "hashed-password");

        var expectedTokens = new AuthorizationServiceResult(
            user.Id.ToString(),
            "access-token",
            "refresh-token"
        );

        _userRepositoryMock
            .Setup(r => r.ByEmail(input.Email))
            .ReturnsAsync(new Optional<User>(user));

        _passwordHashingServiceMock
            .Setup(h => h.Verify(user.PasswordHash, input.Password))
            .Returns(true);

        _authServiceMock
            .Setup(a => a.GenerateAndSaveTokensAsync(user, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedTokens);

        _unitOfWorkMock
            .Setup(u => u.Do(It.IsAny<Func<Task>?>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _sut.Execute(input, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(user.Id, result.UserId);
        Assert.Equal("access-token", result.AccessToken);
        Assert.Equal("refresh-token", result.RefreshToken);

        _userRepositoryMock.Verify(r => r.ByEmail(input.Email), Times.Once());
        _passwordHashingServiceMock.Verify(h => h.Verify(user.PasswordHash, input.Password), Times.Once());
        _authServiceMock.Verify(a => a.GenerateAndSaveTokensAsync(user, It.IsAny<CancellationToken>()), Times.Once());
        _unitOfWorkMock.Verify(u => u.Do(null), Times.Once());

        VerifyLog(_loggerMock, LogLevel.Information, $"User logged in successfully with email {input.Email}", Times.Once());
    }

    [Fact]
    public async Task Execute_WhenUserNotFound_ThrowsAuthenticationException_AndDoesNotCallOtherServices()
    {
        // Arrange
        var input = CreateInput();

        _userRepositoryMock
            .Setup(r => r.ByEmail(input.Email))
            .ReturnsAsync(Optional<User>.Empty);

        // Act
        var ex = await Assert.ThrowsAsync<AuthenticationException>(() => _sut.Execute(input, CancellationToken.None));

        // Assert
        Assert.Equal("Invalid Credentials", ex.Message);

        _userRepositoryMock.Verify(r => r.ByEmail(input.Email), Times.Once());
        _passwordHashingServiceMock.Verify(h => h.Verify(It.IsAny<string>(), It.IsAny<string>()), Times.Never());
        _authServiceMock.Verify(a => a.GenerateAndSaveTokensAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never());
        _unitOfWorkMock.Verify(u => u.Do(null), Times.Never());

        VerifyLog(_loggerMock, LogLevel.Warning, $"Login failed: User not found with given email {input.Email}", Times.Once());
    }

    [Fact]
    public async Task Execute_WhenPasswordInvalid_ThrowsAuthenticationException_AndDoesNotGenerateTokens()
    {
        // Arrange
        var input = CreateInput();
        var user = User.Create("testuser", input.Email, "hashed-password");

        _userRepositoryMock
            .Setup(r => r.ByEmail(input.Email))
            .ReturnsAsync(new Optional<User>(user));

        _passwordHashingServiceMock
            .Setup(h => h.Verify(user.PasswordHash, input.Password))
            .Returns(false);

        // Act
        var ex = await Assert.ThrowsAsync<AuthenticationException>(() => _sut.Execute(input, CancellationToken.None));

        // Assert
        Assert.Equal("Invalid Credentials", ex.Message);

        _userRepositoryMock.Verify(r => r.ByEmail(input.Email), Times.Once());
        _passwordHashingServiceMock.Verify(h => h.Verify(user.PasswordHash, input.Password), Times.Once());
        _authServiceMock.Verify(a => a.GenerateAndSaveTokensAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never());
        _unitOfWorkMock.Verify(u => u.Do(null), Times.Never());

        VerifyLog(_loggerMock, LogLevel.Warning, $"Login failed: Invalid password or email {input.Email}", Times.Once());
    }

    [Fact]
    public async Task Execute_PassesCancellationToken_ToAuthService()
    {
        // Arrange
        var ct = new CancellationTokenSource().Token;

        var input = CreateInput();
        var user = User.Create("testuser", input.Email, "hashed-password");

        _userRepositoryMock
            .Setup(r => r.ByEmail(input.Email))
            .ReturnsAsync(new Optional<User>(user));

        _passwordHashingServiceMock
            .Setup(h => h.Verify(user.PasswordHash, input.Password))
            .Returns(true);

        _authServiceMock
            .Setup(a => a.GenerateAndSaveTokensAsync(user, ct))
            .ReturnsAsync(new AuthorizationServiceResult(user.Id.ToString(), "access-token", "refresh-token"));

        _unitOfWorkMock
            .Setup(u => u.Do(It.IsAny<Func<Task>?>()))
            .Returns(Task.CompletedTask);

        // Act
        await _sut.Execute(input, ct);

        // Assert
        _authServiceMock.Verify(a => a.GenerateAndSaveTokensAsync(user, ct), Times.Once());
    }

    [Fact]
    public async Task Execute_WhenRepositoryThrows_LogsError_AndPropagates()
    {
        // Arrange
        var input = CreateInput();
        var expected = new InvalidOperationException("Database error");

        _userRepositoryMock
            .Setup(r => r.ByEmail(input.Email))
            .ThrowsAsync(expected);

        // Act
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.Execute(input, CancellationToken.None));

        // Assert
        Assert.Same(expected, ex);

        _passwordHashingServiceMock.Verify(h => h.Verify(It.IsAny<string>(), It.IsAny<string>()), Times.Never());
        _authServiceMock.Verify(a => a.GenerateAndSaveTokensAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never());
        _unitOfWorkMock.Verify(u => u.Do(null), Times.Never());

        VerifyLog(_loggerMock, LogLevel.Error, $"An error occurred during login for email {input.Email}", Times.Once());
    }

    [Fact]
    public async Task Execute_WhenPasswordHashingThrows_LogsError_AndPropagates()
    {
        // Arrange
        var input = CreateInput();
        var user = User.Create("testuser", input.Email, "hashed-password");
        var expected = new InvalidOperationException("Hashing service error");

        _userRepositoryMock
            .Setup(r => r.ByEmail(input.Email))
            .ReturnsAsync(new Optional<User>(user));

        _passwordHashingServiceMock
            .Setup(h => h.Verify(user.PasswordHash, input.Password))
            .Throws(expected);

        // Act
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.Execute(input, CancellationToken.None));

        // Assert
        Assert.Same(expected, ex);

        _authServiceMock.Verify(a => a.GenerateAndSaveTokensAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never());
        _unitOfWorkMock.Verify(u => u.Do(null), Times.Never());

        VerifyLog(_loggerMock, LogLevel.Error, $"An error occurred during login for email {input.Email}", Times.Once());
    }

    [Fact]
    public async Task Execute_WhenAuthServiceThrows_LogsError_AndPropagates_AndDoesNotCommit()
    {
        // Arrange
        var input = CreateInput();
        var user = User.Create("testuser", input.Email, "hashed-password");
        var expected = new InvalidOperationException("Auth service error");

        _userRepositoryMock
            .Setup(r => r.ByEmail(input.Email))
            .ReturnsAsync(new Optional<User>(user));

        _passwordHashingServiceMock
            .Setup(h => h.Verify(user.PasswordHash, input.Password))
            .Returns(true);

        _authServiceMock
            .Setup(a => a.GenerateAndSaveTokensAsync(user, It.IsAny<CancellationToken>()))
            .ThrowsAsync(expected);

        // Act
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.Execute(input, CancellationToken.None));

        // Assert
        Assert.Same(expected, ex);

        _unitOfWorkMock.Verify(u => u.Do(null), Times.Never());
        VerifyLog(_loggerMock, LogLevel.Error, $"An error occurred during login for email {input.Email}", Times.Once());
    }

    [Fact]
    public async Task Execute_WhenUnitOfWorkThrows_LogsError_AndPropagates()
    {
        // Arrange
        var input = CreateInput();
        var user = User.Create("testuser", input.Email, "hashed-password");
        var expected = new InvalidOperationException("Unit of work failed");

        _userRepositoryMock
            .Setup(r => r.ByEmail(input.Email))
            .ReturnsAsync(new Optional<User>(user));

        _passwordHashingServiceMock
            .Setup(h => h.Verify(user.PasswordHash, input.Password))
            .Returns(true);

        _authServiceMock
            .Setup(a => a.GenerateAndSaveTokensAsync(user, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AuthorizationServiceResult(user.Id.ToString(), "access-token", "refresh-token"));

        _unitOfWorkMock
            .Setup(u => u.Do(It.IsAny<Func<Task>?>()))
            .ThrowsAsync(expected);

        // Act
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.Execute(input, CancellationToken.None));

        // Assert
        Assert.Same(expected, ex);

        _userRepositoryMock.Verify(r => r.ByEmail(input.Email), Times.Once());
        _passwordHashingServiceMock.Verify(h => h.Verify(user.PasswordHash, input.Password), Times.Once());
        _authServiceMock.Verify(a => a.GenerateAndSaveTokensAsync(user, It.IsAny<CancellationToken>()), Times.Once());
        _unitOfWorkMock.Verify(u => u.Do(null), Times.Once());

        VerifyLog(_loggerMock, LogLevel.Error, $"An error occurred during login for email {input.Email}", Times.Once());
    }
}
