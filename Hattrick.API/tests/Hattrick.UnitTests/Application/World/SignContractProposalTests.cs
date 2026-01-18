using Hattrick.Application.Managers;
using Hattrick.Application.World;
using Hattrick.UnitTests.Shared;
using Xunit;

namespace Hattrick.UnitTests.Application.World;

public class SignContractProposalTests
{
    private readonly WorldTestData _testData = new();
    private readonly DefaultMockManagerRepository _managerRepository = new();
    private readonly DefaultMockClubRepository _clubRepository = new();
    private readonly MockUnitOfWork _unitOfWork = new();
    private readonly DefaultMockTestLogger<SignContract> _logger = new();
    private readonly SignContract _useCase;

    public SignContractProposalTests()
    {
        _useCase = new SignContract(_managerRepository, _clubRepository, _unitOfWork, _logger);
    }

    [Fact]
    public async Task Execute_WithValidManagerAndClub_SignsContract()
    {
        // Arrange
        var club = _testData.CreateClub("Test Club", transferBudget: 1_000_000m);
        var manager = _testData.CreateManager();
        
        await _managerRepository.Save(manager);
        await _clubRepository.Seed(club);

        var input = new SignContractProposalInput(manager.Id.Value, club.Id.Value);

        // Act
        await _useCase.Execute(input);

        // Assert
        Assert.NotNull(manager.CurrentLeagueId);
        Assert.NotNull(manager.CurrentClubId);
    }

    [Fact]
    public async Task Execute_WithValidManagerAndClub_UpdatesManagerContract()
    {
        // Arrange
        var club = _testData.CreateClub("Test Club", transferBudget: 1_000_000m);
        var manager = _testData.CreateManager();
        
        await _managerRepository.Save(manager);
        await _clubRepository.Seed(club);

        var input = new SignContractProposalInput(manager.Id.Value, club.Id.Value);

        // Act
        await _useCase.Execute(input);

        // Assert
        Assert.NotNull(manager);
    }

    [Fact]
    public async Task Execute_WithValidManagerAndClub_LogsInformation()
    {
        // Arrange
        var club = _testData.CreateClub("Test Club", transferBudget: 1_000_000m);
        var manager = _testData.CreateManager();
        
        await _managerRepository.Save(manager);
        await _clubRepository.Seed(club);

        var input = new SignContractProposalInput(manager.Id.Value, club.Id.Value);

        // Act
        await _useCase.Execute(input);

        // Assert
        Assert.NotEmpty(_logger.LoggedMessages);
    }

    [Fact]
    public async Task Execute_WithNullManagerId_ThrowsArgumentException()
    {
        // Arrange
        var input = new SignContractProposalInput(null, "club-1");

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _useCase.Execute(input));
    }

    [Fact]
    public async Task Execute_WithEmptyManagerId_ThrowsArgumentException()
    {
        // Arrange
        var input = new SignContractProposalInput("", "club-1");

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _useCase.Execute(input));
    }

    [Fact]
    public async Task Execute_WithWhitespaceManagerId_ThrowsArgumentException()
    {
        // Arrange
        var input = new SignContractProposalInput("   ", "club-1");

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _useCase.Execute(input));
    }

    [Fact]
    public async Task Execute_WithNullClubId_ThrowsArgumentException()
    {
        // Arrange
        var input = new SignContractProposalInput("manager-1", null);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _useCase.Execute(input));
    }

    [Fact]
    public async Task Execute_WithEmptyClubId_ThrowsArgumentException()
    {
        // Arrange
        var input = new SignContractProposalInput("manager-1", "");

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _useCase.Execute(input));
    }

    [Fact]
    public async Task Execute_WithWhitespaceClubId_ThrowsArgumentException()
    {
        // Arrange
        var input = new SignContractProposalInput("manager-1", "   ");

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _useCase.Execute(input));
    }

    [Fact]
    public async Task Execute_WithNonExistentManager_ThrowsInvalidOperationException()
    {
        // Arrange
        var club = _testData.CreateClub("Test Club", transferBudget: 1_000_000m);
        await _clubRepository.Seed(club);

        var input = new SignContractProposalInput("550e8400-e29b-41d4-a716-446655440000", club.Id.Value);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.Execute(input));
        Assert.Contains("Manager not found", ex.Message);
    }

    [Fact]
    public async Task Execute_WithNonExistentClub_ThrowsInvalidOperationException()
    {
        // Arrange
        var manager = _testData.CreateManager();
        await _managerRepository.Save(manager);

        var input = new SignContractProposalInput(manager.Id.Value, "550e8400-e29b-41d4-a716-446655440001");

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.Execute(input));
        Assert.Contains("Club not found", ex.Message);
    }

    [Fact]
    public async Task Execute_WithValidInputs_SetsLeagueAndClubOnManager()
    {
        // Arrange
        var club = _testData.CreateClub("Test Club", transferBudget: 1_000_000m);
        var manager = _testData.CreateManager();
        
        await _managerRepository.Save(manager);
        await _clubRepository.Seed(club);

        var input = new SignContractProposalInput(manager.Id.Value, club.Id.Value);

        // Act
        await _useCase.Execute(input);

        // Assert
        Assert.Equal(club.LeagueId.Value, manager.CurrentLeagueId?.Value);
        Assert.Equal(club.Id.Value, manager.CurrentClubId?.Value);
    }

    [Fact]
    public async Task Execute_WithMultipleDifferentCalls_AllSucceed()
    {
        // Arrange
        var manager1 = _testData.CreateManager();
        var manager2 = _testData.CreateManager();
        
        var club1 = _testData.CreateClub("Club 1", transferBudget: 1_000_000m);
        var club2 = _testData.CreateClub("Club 2", transferBudget: 1_000_000m);

        await _managerRepository.Save(manager1);
        await _managerRepository.Save(manager2);
        await _clubRepository.Seed(club1);
        await _clubRepository.Seed(club2);

        // Act
        await _useCase.Execute(new SignContractProposalInput(manager1.Id.Value, club1.Id.Value));
        await _useCase.Execute(new SignContractProposalInput(manager2.Id.Value, club2.Id.Value));

        // Assert
        Assert.NotNull(manager1.CurrentLeagueId);
        Assert.NotNull(manager2.CurrentLeagueId);
    }

    [Fact]
    public async Task Execute_WithMultipleDifferentManagers_EachSignsToCorrectClub()
    {
        // Arrange
        var manager1 = _testData.CreateManager();
        var manager2 = _testData.CreateManager();
        var club1 = _testData.CreateClub("Club 1", transferBudget: 1_000_000m);
        var club2 = _testData.CreateClub("Club 2", transferBudget: 1_000_000m);

        await _managerRepository.Save(manager1);
        await _managerRepository.Save(manager2);
        await _clubRepository.Seed(club1);
        await _clubRepository.Seed(club2);

        // Act
        await _useCase.Execute(new SignContractProposalInput(manager1.Id.Value, club1.Id.Value));
        await _useCase.Execute(new SignContractProposalInput(manager2.Id.Value, club2.Id.Value));

        // Assert - Verify each manager is signed to their respective club
        var retrievedManager1Opt = await _managerRepository.ById(manager1.Id);
        var retrievedManager2Opt = await _managerRepository.ById(manager2.Id);
        
        Assert.True(retrievedManager1Opt.HasValue);
        Assert.True(retrievedManager2Opt.HasValue);
        
        var retrievedManager1 = retrievedManager1Opt.Value;
        var retrievedManager2 = retrievedManager2Opt.Value;
        
        Assert.Equal(club1.LeagueId.Value, retrievedManager1.CurrentLeagueId?.Value);
        Assert.Equal(club1.Id.Value, retrievedManager1.CurrentClubId?.Value);
        Assert.Equal(club2.LeagueId.Value, retrievedManager2.CurrentLeagueId?.Value);
        Assert.Equal(club2.Id.Value, retrievedManager2.CurrentClubId?.Value);
    }

    [Fact]
    public async Task Execute_WithValidInputs_LogsContractSigningDetails()
    {
        // Arrange
        var club = _testData.CreateClub("Test Club", transferBudget: 1_000_000m);
        var manager = _testData.CreateManager();
        
        await _managerRepository.Save(manager);
        await _clubRepository.Seed(club);

        var input = new SignContractProposalInput(manager.Id.Value, club.Id.Value);

        // Act
        await _useCase.Execute(input);

        // Assert
        Assert.NotEmpty(_logger.LoggedMessages);
        var logEntry = _logger.LoggedMessages.First();
        Assert.Contains(manager.Id.Value, logEntry);
    }

    [Fact]
    public async Task Execute_WithValidInputs_UpdatesManagerCurrentClub()
    {
        // Arrange
        var club = _testData.CreateClub("Test Club", transferBudget: 1_000_000m);
        var manager = _testData.CreateManager();
        
        Assert.Null(manager.CurrentClubId); // Initially null
        
        await _managerRepository.Save(manager);
        await _clubRepository.Seed(club);

        var input = new SignContractProposalInput(manager.Id.Value, club.Id.Value);

        // Act
        await _useCase.Execute(input);

        // Assert
        Assert.NotNull(manager.CurrentClubId);
        Assert.Equal(club.Id.Value, manager.CurrentClubId.Value);
    }

    [Fact]
    public async Task Execute_WithValidInputs_UpdatesManagerCurrentLeague()
    {
        // Arrange
        var club = _testData.CreateClub("Test Club", transferBudget: 1_000_000m);
        var manager = _testData.CreateManager();
        
        Assert.Null(manager.CurrentLeagueId); // Initially null
        
        await _managerRepository.Save(manager);
        await _clubRepository.Seed(club);

        var input = new SignContractProposalInput(manager.Id.Value, club.Id.Value);

        // Act
        await _useCase.Execute(input);

        // Assert
        Assert.NotNull(manager.CurrentLeagueId);
        Assert.Equal(club.LeagueId.Value, manager.CurrentLeagueId.Value);
    }
}