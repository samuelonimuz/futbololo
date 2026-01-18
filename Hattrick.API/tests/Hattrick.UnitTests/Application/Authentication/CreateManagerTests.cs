using Aornis;
using Domaincrafters.Application;
using Hattrick.Application.Authentication;
using Hattrick.Application.Authentication.ResultDTOs;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Authentication.Managers;
using Hattrick.Domain.Authentication.Users;
using Hattrick.Domain.Shared;
using Microsoft.Extensions.Logging;
using Moq;

namespace Hattrick.UnitTests.Application.Authentication;

public class CreateManagerTests
{
    private readonly Mock<IManagerRepository> _managerRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<ILogger<CreateManager>> _loggerMock;
    private readonly CreateManager _createManager;

    public CreateManagerTests()
    {
        _managerRepositoryMock = new Mock<IManagerRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _loggerMock = new Mock<ILogger<CreateManager>>();
        
        _createManager = new CreateManager(
            _managerRepositoryMock.Object,
            _unitOfWorkMock.Object,
            _loggerMock.Object
        );
    }

    private static CreateManagerInput CreateValidInput(
        string? userId = "550e8400-e29b-41d4-a716-446655440000",
        string? displayName = "Test Manager",
        string? countryCode = "BE",
        string? countryName = "Belgium",
        string? profilePictureUrl = null)
    {
        return new CreateManagerInput(
            userId ?? "550e8400-e29b-41d4-a716-446655440000",
            displayName ?? "Test Manager",
            countryCode ?? "BE",
            countryName ?? "Belgium",
            profilePictureUrl
        );
    }

    private static CreateManagerInput CreateValidInputWithOverrides(
        string? userId,
        string? displayName,
        string? countryCode,
        string? countryName,
        string? profilePictureUrl = null)
    {
        return new CreateManagerInput(
            userId,
            displayName,
            countryCode,
            countryName,
            profilePictureUrl
        );
    }

    // Validation Tests
    [Fact]
    public async Task Execute_WithNullUserId_ShouldThrowArgumentException()
    {
        // Arrange
        var input = CreateValidInputWithOverrides(userId: null!, displayName: "Test Manager", countryCode: "BE", countryName: "Belgium");

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _createManager.Execute(input));
        Assert.Contains("UserId is required", ex.Message);
        Assert.Equal("UserId", ex.ParamName);
    }

    [Fact]
    public async Task Execute_WithEmptyUserId_ShouldThrowArgumentException()
    {
        // Arrange
        var input = CreateValidInputWithOverrides(userId: "", displayName: "Test Manager", countryCode: "BE", countryName: "Belgium");

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _createManager.Execute(input));
        Assert.Contains("UserId is required", ex.Message);
        Assert.Equal("UserId", ex.ParamName);
    }

    [Fact]
    public async Task Execute_WithWhitespaceUserId_ShouldThrowArgumentException()
    {
        // Arrange
        var input = CreateValidInputWithOverrides(userId: "   ", displayName: "Test Manager", countryCode: "BE", countryName: "Belgium");

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _createManager.Execute(input));
        Assert.Contains("UserId is required", ex.Message);
        Assert.Equal("UserId", ex.ParamName);
    }

    [Fact]
    public async Task Execute_WithInvalidGuidUserId_ShouldThrowArgumentException()
    {
        // Arrange
        var input = CreateValidInputWithOverrides(userId: "invalid-guid", displayName: "Test Manager", countryCode: "BE", countryName: "Belgium");

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _createManager.Execute(input));
        Assert.Contains("UserId must be a valid GUID", ex.Message);
        Assert.Equal("UserId", ex.ParamName);
    }

    [Fact]
    public async Task Execute_WithMalformedGuidUserId_ShouldThrowArgumentException()
    {
        // Arrange
        var input = CreateValidInputWithOverrides(userId: "550e8400-e29b-41d4-a716", displayName: "Test Manager", countryCode: "BE", countryName: "Belgium");

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _createManager.Execute(input));
        Assert.Contains("UserId must be a valid GUID", ex.Message);
        Assert.Equal("UserId", ex.ParamName);
    }

    [Fact]
    public async Task Execute_WithValidGuidUserId_ShouldPassValidation()
    {
        // Arrange
        var validGuid = Guid.NewGuid().ToString();
        var input = CreateValidInput(userId: validGuid);
        var userId = UserId.Create(input.UserId);

        _managerRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync(Optional.Empty);

        // Act
        var result = await _createManager.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.ManagerId);
        
        _managerRepositoryMock.Verify(x => x.GetByUserIdAsync(userId), Times.Once);
        _managerRepositoryMock.Verify(x => x.Save(It.IsAny<Manager>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.Do(It.IsAny<Func<Task>?>()), Times.Once);
    }

    [Fact]
    public async Task Execute_WithNullDisplayName_ShouldThrowArgumentException()
    {
        // Arrange
        var input = CreateValidInputWithOverrides(userId: "550e8400-e29b-41d4-a716-446655440000", displayName: null!, countryCode: "BE", countryName: "Belgium");

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _createManager.Execute(input));
        Assert.Contains("DisplayName is required", ex.Message);
        Assert.Equal("DisplayName", ex.ParamName);
    }

    [Fact]
    public async Task Execute_WithEmptyDisplayName_ShouldThrowArgumentException()
    {
        // Arrange
        var input = CreateValidInputWithOverrides(userId: "550e8400-e29b-41d4-a716-446655440000", displayName: "", countryCode: "BE", countryName: "Belgium");

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _createManager.Execute(input));
        Assert.Contains("DisplayName is required", ex.Message);
        Assert.Equal("DisplayName", ex.ParamName);
    }

    [Fact]
    public async Task Execute_WithWhitespaceDisplayName_ShouldThrowArgumentException()
    {
        // Arrange
        var input = CreateValidInputWithOverrides(userId: "550e8400-e29b-41d4-a716-446655440000", displayName: "   ", countryCode: "BE", countryName: "Belgium");

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _createManager.Execute(input));
        Assert.Contains("DisplayName is required", ex.Message);
        Assert.Equal("DisplayName", ex.ParamName);
    }

    [Fact]
    public async Task Execute_WithNullCountryCode_ShouldThrowArgumentException()
    {
        // Arrange
        var input = CreateValidInputWithOverrides(userId: "550e8400-e29b-41d4-a716-446655440000", displayName: "Test Manager", countryCode: null!, countryName: "Belgium");

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _createManager.Execute(input));
        Assert.Contains("CountryCode is required", ex.Message);
        Assert.Equal("CountryCode", ex.ParamName);
    }

    [Fact]
    public async Task Execute_WithEmptyCountryCode_ShouldThrowArgumentException()
    {
        // Arrange
        var input = CreateValidInputWithOverrides(userId: "550e8400-e29b-41d4-a716-446655440000", displayName: "Test Manager", countryCode: "", countryName: "Belgium");

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _createManager.Execute(input));
        Assert.Contains("CountryCode is required", ex.Message);
        Assert.Equal("CountryCode", ex.ParamName);
    }

    [Fact]
    public async Task Execute_WithWhitespaceCountryCode_ShouldThrowArgumentException()
    {
        // Arrange
        var input = CreateValidInputWithOverrides(userId: "550e8400-e29b-41d4-a716-446655440000", displayName: "Test Manager", countryCode: "   ", countryName: "Belgium");

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _createManager.Execute(input));
        Assert.Contains("CountryCode is required", ex.Message);
        Assert.Equal("CountryCode", ex.ParamName);
    }

    [Fact]
    public async Task Execute_WithNullCountryName_ShouldThrowArgumentException()
    {
        // Arrange
        var input = CreateValidInputWithOverrides(userId: "550e8400-e29b-41d4-a716-446655440000", displayName: "Test Manager", countryCode: "BE", countryName: null!);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _createManager.Execute(input));
        Assert.Contains("CountryName is required", ex.Message);
        Assert.Equal("CountryName", ex.ParamName);
    }

    [Fact]
    public async Task Execute_WithEmptyCountryName_ShouldThrowArgumentException()
    {
        // Arrange
        var input = CreateValidInputWithOverrides(userId: "550e8400-e29b-41d4-a716-446655440000", displayName: "Test Manager", countryCode: "BE", countryName: "");

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _createManager.Execute(input));
        Assert.Contains("CountryName is required", ex.Message);
        Assert.Equal("CountryName", ex.ParamName);
    }

    [Fact]
    public async Task Execute_WithWhitespaceCountryName_ShouldThrowArgumentException()
    {
        // Arrange
        var input = CreateValidInputWithOverrides(userId: "550e8400-e29b-41d4-a716-446655440000", displayName: "Test Manager", countryCode: "BE", countryName: "   ");

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _createManager.Execute(input));
        Assert.Contains("CountryName is required", ex.Message);
        Assert.Equal("CountryName", ex.ParamName);
    }

    // Existing Manager Tests
    [Fact]
    public async Task Execute_WhenManagerAlreadyExists_ShouldReturnExistingManagerId()
    {
        // Arrange
        var input = CreateValidInput();
        var userId = UserId.Create(input.UserId);
        var existingManager = Manager.Create(userId, input.DisplayName, Country.Create(input.CountryName, input.CountryCode));

        _managerRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync(Optional.Of(existingManager));

        // Act
        var result = await _createManager.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.ManagerId);
        
        // Verify repository was called but Save and Do were not called
        _managerRepositoryMock.Verify(x => x.GetByUserIdAsync(userId), Times.Once);
        _managerRepositoryMock.Verify(x => x.Save(It.IsAny<Manager>()), Times.Never);
        _unitOfWorkMock.Verify(x => x.Do(It.IsAny<Func<Task>?>()), Times.Never);
        
        // Verify logging
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Manager already exists for user")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task Execute_WithValidData_ShouldCreateNewManager()
    {
        // Arrange
        var input = CreateValidInput();
        var userId = UserId.Create(input.UserId);

        _managerRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync(Optional.Empty);

        // Act
        var result = await _createManager.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.ManagerId);
        
        // Verify repository interactions
        _managerRepositoryMock.Verify(x => x.GetByUserIdAsync(userId), Times.Once);
        _managerRepositoryMock.Verify(x => x.Save(It.Is<Manager>(m => 
            m.UserId == userId &&
            m.DisplayName == input.DisplayName &&
            m.Nationality.Name == input.CountryName &&
            m.Nationality.IsoCode == input.CountryCode.ToUpperInvariant() &&
            m.ProfilePictureUrl == input.ProfilePictureUrl &&
            m.Status == Status.Jobless &&
            m.Titles.Count == 0)), Times.Once);
        
        _unitOfWorkMock.Verify(x => x.Do(It.IsAny<Func<Task>?>()), Times.Once);
        
        // Verify logging
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Manager created")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task Execute_WithValidDataAndProfilePicture_ShouldCreateNewManagerWithProfilePicture()
    {
        // Arrange
        var profilePictureUrl = "https://example.com/avatar.jpg";
        var input = CreateValidInput(profilePictureUrl: profilePictureUrl);
        var userId = UserId.Create(input.UserId);

        _managerRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync(Optional.Empty);

        // Act
        var result = await _createManager.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.ManagerId);
        
        _managerRepositoryMock.Verify(x => x.Save(It.Is<Manager>(m => 
            m.ProfilePictureUrl == profilePictureUrl)), Times.Once);
    }

    [Fact]
    public async Task Execute_WithValidDataAndEmptyProfilePicture_ShouldCreateNewManagerWithEmptyProfilePicture()
    {
        // Arrange
        var input = CreateValidInput(profilePictureUrl: "");
        var userId = UserId.Create(input.UserId);

        _managerRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync(Optional.Empty);

        // Act
        var result = await _createManager.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.ManagerId);
        
        _managerRepositoryMock.Verify(x => x.Save(It.Is<Manager>(m => 
            m.ProfilePictureUrl == "")), Times.Once);
    }

    // Country Creation Tests
    [Fact]
    public async Task Execute_WithLowerCaseCountryCode_ShouldNormalizeToUpperCase()
    {
        // Arrange
        var input = CreateValidInput(countryCode: "be", countryName: "Belgium");
        var userId = UserId.Create(input.UserId);

        _managerRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync(Optional.Empty);

        // Act
        var result = await _createManager.Execute(input);

        // Assert
        Assert.NotNull(result);
        
        _managerRepositoryMock.Verify(x => x.Save(It.Is<Manager>(m => 
            m.Nationality.IsoCode == "BE" && // Should be normalized to uppercase
            m.Nationality.Name == "Belgium" &&
            m.Nationality.FlagUrl == "images/flags/be.svg")), Times.Once);
    }

    [Fact]
    public async Task Execute_WithMixedCaseCountryCode_ShouldNormalizeToUpperCase()
    {
        // Arrange
        var input = CreateValidInput(countryCode: "Us", countryName: "United States");
        var userId = UserId.Create(input.UserId);

        _managerRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync(Optional.Empty);

        // Act
        var result = await _createManager.Execute(input);

        // Assert
        Assert.NotNull(result);
        
        _managerRepositoryMock.Verify(x => x.Save(It.Is<Manager>(m => 
            m.Nationality.IsoCode == "US" && // Should be normalized to uppercase
            m.Nationality.FlagUrl == "images/flags/us.svg")), Times.Once);
    }

    // Edge Case Tests
    [Fact]
    public async Task Execute_WithMinimumValidData_ShouldCreateManager()
    {
        // Arrange
        var input = new CreateManagerInput(
            "00000000-0000-0000-0000-000000000001", // Minimum valid UserId (valid GUID)
            "b", // Minimum valid DisplayName
            "BE", // Minimum valid CountryCode (2 characters)
            "d", // Minimum valid CountryName
            null // ProfilePictureUrl (optional)
        );
        var userId = UserId.Create(input.UserId);

        _managerRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync(Optional.Empty);

        // Act
        var result = await _createManager.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.ManagerId);
        
        _managerRepositoryMock.Verify(x => x.Save(It.IsAny<Manager>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.Do(It.IsAny<Func<Task>?>()), Times.Once);
    }

    [Fact]
    public async Task Execute_WithLongValidData_ShouldCreateManager()
    {
        // Arrange
        var longUserId = "550e8400-e29b-41d4-a716-446655440000"; // Valid GUID format
        var longDisplayName = new string('y', 1000);
        var longCountryCode = "BE"; // Country code has max length constraint
        var longCountryName = new string('z', 1000);
        var longProfilePictureUrl = new string('w', 2000);

        var input = new CreateManagerInput(
            longUserId,
            longDisplayName,
            longCountryCode,
            longCountryName,
            longProfilePictureUrl
        );
        var userId = UserId.Create(input.UserId);

        _managerRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync(Optional.Empty);

        // Act
        var result = await _createManager.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.ManagerId);
        
        _managerRepositoryMock.Verify(x => x.Save(It.Is<Manager>(m => 
            m.DisplayName == longDisplayName &&
            m.Nationality.Name == longCountryName &&
            m.ProfilePictureUrl == longProfilePictureUrl)), Times.Once);
    }

    // Repository Exception Tests
    [Fact]
    public async Task Execute_WhenRepositoryThrowsException_ShouldPropagateException()
    {
        // Arrange
        var input = CreateValidInput();
        var userId = UserId.Create(input.UserId);
        var expectedException = new InvalidOperationException("Database error");

        _managerRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId))
            .ThrowsAsync(expectedException);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _createManager.Execute(input));
        Assert.Equal(expectedException, ex);
        
        _managerRepositoryMock.Verify(x => x.GetByUserIdAsync(userId), Times.Once);
        _managerRepositoryMock.Verify(x => x.Save(It.IsAny<Manager>()), Times.Never);
        _unitOfWorkMock.Verify(x => x.Do(It.IsAny<Func<Task>?>()), Times.Never);
    }

    [Fact]
    public async Task Execute_WhenSaveThrowsException_ShouldNotCallUnitOfWorkDo()
    {
        // Arrange
        var input = CreateValidInput();
        var userId = UserId.Create(input.UserId);
        var expectedException = new InvalidOperationException("Save failed");

        _managerRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync(Optional.Empty);

        _managerRepositoryMock
            .Setup(x => x.Save(It.IsAny<Manager>()))
            .ThrowsAsync(expectedException);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _createManager.Execute(input));
        Assert.Equal(expectedException, ex);
        
        _managerRepositoryMock.Verify(x => x.GetByUserIdAsync(userId), Times.Once);
        _managerRepositoryMock.Verify(x => x.Save(It.IsAny<Manager>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.Do(It.IsAny<Func<Task>?>()), Times.Never);
    }

    [Fact]
    public async Task Execute_WhenUnitOfWorkThrowsException_ShouldPropagateException()
    {
        // Arrange
        var input = CreateValidInput();
        var userId = UserId.Create(input.UserId);
        var expectedException = new InvalidOperationException("Unit of work failed");

        _managerRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync(Optional.Empty);

        _unitOfWorkMock
            .Setup(x => x.Do(It.IsAny<Func<Task>?>()))
            .ThrowsAsync(expectedException);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _createManager.Execute(input));
        Assert.Equal(expectedException, ex);
        
        _managerRepositoryMock.Verify(x => x.GetByUserIdAsync(userId), Times.Once);
        _managerRepositoryMock.Verify(x => x.Save(It.IsAny<Manager>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.Do(It.IsAny<Func<Task>?>()), Times.Once);
    }

    // ManagerCreationResult Tests
    [Fact]
    public async Task Execute_WhenCreatingNewManager_ShouldReturnManagerCreationResultWithCorrectId()
    {
        // Arrange
        var input = CreateValidInput();
        var userId = UserId.Create(input.UserId);

        _managerRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync(Optional.Empty);

        // Act
        var result = await _createManager.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.IsType<ManagerCreationResult>(result);
        Assert.NotEmpty(result.ManagerId);
        
        // Verify it's a valid GUID format (ManagerId is based on UuidEntityId)
        Assert.True(Guid.TryParse(result.ManagerId, out _));
    }

    [Fact]
    public async Task Execute_WhenReturningExistingManager_ShouldReturnManagerCreationResultWithExistingId()
    {
        // Arrange
        var input = CreateValidInput();
        var userId = UserId.Create(input.UserId);
        var existingManager = Manager.Create(userId, input.DisplayName, Country.Create(input.CountryName, input.CountryCode));

        _managerRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync(Optional.Of(existingManager));

        // Act
        var result = await _createManager.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.ManagerId);
        
        // Verify repository was called but Save and Do were not called
        _managerRepositoryMock.Verify(x => x.GetByUserIdAsync(userId), Times.Once);
        _managerRepositoryMock.Verify(x => x.Save(It.IsAny<Manager>()), Times.Never);
        _unitOfWorkMock.Verify(x => x.Do(It.IsAny<Func<Task>?>()), Times.Never);
        
        // Verify logging
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Manager already exists for user")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}