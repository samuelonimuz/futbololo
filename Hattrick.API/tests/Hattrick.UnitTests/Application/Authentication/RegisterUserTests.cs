// RegisterNewUserTests.cs
using System;
using System.Threading;
using System.Threading.Tasks;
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

public class RegisterUserTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IPasswordHashingService> _passwordHashingServiceMock;
    private readonly Mock<IAuthService> _authServiceMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<ILogger<RegisterUser>> _loggerMock;
    private readonly RegisterUser _sut;

    public RegisterUserTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _passwordHashingServiceMock = new Mock<IPasswordHashingService>();
        _authServiceMock = new Mock<IAuthService>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _loggerMock = new Mock<ILogger<RegisterUser>>();

        _sut = new RegisterUser(
            _userRepositoryMock.Object,
            _passwordHashingServiceMock.Object,
            _authServiceMock.Object,
            _unitOfWorkMock.Object,
            _loggerMock.Object
        );
    }

    private static RegisterNewUserInput CreateValidInput(
        string? username = "testuser",
        Email? email = null,
        string? password = "password123")
        => new(
            username ?? "testuser",
            email ?? new Email("test@example.com"),
            password ?? "password123"
        );

    private static RegisterNewUserInput CreateValidInputWithOverrides(string? username, Email? email, string? password)
        => new(username!, email!, password!);

    // -------------------------
    // Validation Tests
    // -------------------------

    [Fact]
    public async Task Execute_WithNullUsername_ShouldThrowArgumentException()
    {
        var input = CreateValidInputWithOverrides(username: null, email: new Email("test@example.com"), password: "password123");

        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _sut.Execute(input));

        Assert.Contains("Username is required", ex.Message);
        Assert.Equal(nameof(RegisterNewUserInput.Username), ex.ParamName);
    }

    [Fact]
    public async Task Execute_WithEmptyUsername_ShouldThrowArgumentException()
    {
        var input = CreateValidInputWithOverrides(username: "", email: new Email("test@example.com"), password: "password123");

        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _sut.Execute(input));

        Assert.Contains("Username is required", ex.Message);
        Assert.Equal(nameof(RegisterNewUserInput.Username), ex.ParamName);
    }

    [Fact]
    public async Task Execute_WithWhitespaceUsername_ShouldThrowArgumentException()
    {
        var input = CreateValidInputWithOverrides(username: "   ", email: new Email("test@example.com"), password: "password123");

        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _sut.Execute(input));

        Assert.Contains("Username is required", ex.Message);
        Assert.Equal(nameof(RegisterNewUserInput.Username), ex.ParamName);
    }

    [Fact]
    public async Task Execute_WithNullEmail_ShouldThrowArgumentException()
    {
        var input = CreateValidInputWithOverrides(username: "testuser", email: null, password: "password123");

        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _sut.Execute(input));

        Assert.Contains("Email is required", ex.Message);
        Assert.Equal(nameof(RegisterNewUserInput.Email), ex.ParamName);
    }

    [Fact]
    public async Task Execute_WithNullPassword_ShouldThrowArgumentException()
    {
        var input = CreateValidInputWithOverrides(username: "testuser", email: new Email("test@example.com"), password: null);

        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _sut.Execute(input));

        Assert.Contains("Password is required", ex.Message);
        Assert.Equal(nameof(RegisterNewUserInput.Password), ex.ParamName);
    }

    [Fact]
    public async Task Execute_WithEmptyPassword_ShouldThrowArgumentException()
    {
        var input = CreateValidInputWithOverrides(username: "testuser", email: new Email("test@example.com"), password: "");

        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _sut.Execute(input));

        Assert.Contains("Password is required", ex.Message);
        Assert.Equal(nameof(RegisterNewUserInput.Password), ex.ParamName);
    }

    [Fact]
    public async Task Execute_WithWhitespacePassword_ShouldThrowArgumentException()
    {
        var input = CreateValidInputWithOverrides(username: "testuser", email: new Email("test@example.com"), password: "   ");

        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _sut.Execute(input));

        Assert.Contains("Password is required", ex.Message);
        Assert.Equal(nameof(RegisterNewUserInput.Password), ex.ParamName);
    }

    // -------------------------
    // Success Test
    // -------------------------

    [Fact]
    public async Task Execute_WithValidInput_ShouldReturnAuthenticationResult()
    {
        // Arrange
        var input = CreateValidInput();
        var expectedTokens = new AuthorizationServiceResult("user-id", "access-token", "refresh-token");

        _passwordHashingServiceMock
            .Setup(x => x.Hash(input.Password))
            .Returns("hashed-password");

        _userRepositoryMock
            .Setup(x => x.Save(It.IsAny<User>()))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock
            .Setup(x => x.Do(It.IsAny<Func<Task>?>()))
            .Returns(Task.CompletedTask);

        _authServiceMock
            .Setup(x => x.GenerateAndSaveTokensAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedTokens);

        // Act
        var result = await _sut.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("access-token", result.AccessToken);
        Assert.Equal("refresh-token", result.RefreshToken);

        _passwordHashingServiceMock.Verify(x => x.Hash(input.Password), Times.Once);
        _userRepositoryMock.Verify(x => x.Save(It.IsAny<User>()), Times.Once);
        _authServiceMock.Verify(x => x.GenerateAndSaveTokensAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.Do(It.IsAny<Func<Task>?>()), Times.Exactly(2));

        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("New user registered with ID")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    // -------------------------
    // Exception Propagation Tests
    // -------------------------

    [Fact]
    public async Task Execute_WhenUserRepositoryThrowsException_ShouldPropagateException_AndLogError()
    {
        var input = CreateValidInput();
        var expected = new InvalidOperationException("Database error");

        _passwordHashingServiceMock
            .Setup(x => x.Hash(input.Password))
            .Returns("hashed-password");

        _userRepositoryMock
            .Setup(x => x.Save(It.IsAny<User>()))
            .ThrowsAsync(expected);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.Execute(input));
        Assert.Same(expected, ex);

        _unitOfWorkMock.Verify(x => x.Do(It.IsAny<Func<Task>?>()), Times.Never);
        _authServiceMock.Verify(x => x.GenerateAndSaveTokensAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);

        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("Registration failed")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task Execute_WhenPasswordHashingServiceThrowsException_ShouldPropagateException_AndLogError()
    {
        var input = CreateValidInput();
        var expected = new InvalidOperationException("Hashing service error");

        _passwordHashingServiceMock
            .Setup(x => x.Hash(input.Password))
            .Throws(expected);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.Execute(input));
        Assert.Same(expected, ex);

        _userRepositoryMock.Verify(x => x.Save(It.IsAny<User>()), Times.Never);
        _unitOfWorkMock.Verify(x => x.Do(It.IsAny<Func<Task>?>()), Times.Never);
        _authServiceMock.Verify(x => x.GenerateAndSaveTokensAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);

        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("Registration failed")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task Execute_WhenAuthServiceThrowsException_ShouldPropagateException_AndLogError()
    {
        var input = CreateValidInput();
        var expected = new InvalidOperationException("Auth service error");

        _passwordHashingServiceMock
            .Setup(x => x.Hash(input.Password))
            .Returns("hashed-password");

        _userRepositoryMock
            .Setup(x => x.Save(It.IsAny<User>()))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock
            .Setup(x => x.Do(It.IsAny<Func<Task>?>()))
            .Returns(Task.CompletedTask);

        _authServiceMock
            .Setup(x => x.GenerateAndSaveTokensAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(expected);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.Execute(input));
        Assert.Same(expected, ex);

        // Only the first commit happens; second Do() not reached
        _unitOfWorkMock.Verify(x => x.Do(It.IsAny<Func<Task>?>()), Times.Once);

        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("Registration failed")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task Execute_WhenUnitOfWorkThrowsException_ShouldPropagateException_AndLogError()
    {
        var input = CreateValidInput();
        var expected = new InvalidOperationException("Unit of work failed");

        _passwordHashingServiceMock
            .Setup(x => x.Hash(input.Password))
            .Returns("hashed-password");

        _userRepositoryMock
            .Setup(x => x.Save(It.IsAny<User>()))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock
            .Setup(x => x.Do(It.IsAny<Func<Task>?>()))
            .ThrowsAsync(expected);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.Execute(input));
        Assert.Same(expected, ex);

        _authServiceMock.Verify(x => x.GenerateAndSaveTokensAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWorkMock.Verify(x => x.Do(It.IsAny<Func<Task>?>()), Times.Once);

        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("Registration failed")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}
