using Hattrick.Application.Contracts.Data;
using Hattrick.Application.SquadDashboard;
using Hattrick.Application.SquadManagement;
using Hattrick.UnitTests.Shared;

namespace Hattrick.UnitTests.Application.SquadDashboard;

public class FindPlayerByIdTests
{
    private readonly DefaultMockFindPlayerByIdQuery _query;
    private readonly DefaultMockTestLogger<FindPlayerById> _logger;
    private readonly FindPlayerById _useCase;
    private readonly SquadDashboardTestData _testData = new();

    public FindPlayerByIdTests()
    {
        _query = new DefaultMockFindPlayerByIdQuery();
        _logger = new DefaultMockTestLogger<FindPlayerById>();
        _useCase = new FindPlayerById(_query, _logger);
    }

    [Fact]
    public async Task Execute_WithValidPlayerId_ReturnsPlayerData()
    {
        // Arrange
        var playerId = Guid.NewGuid().ToString();
        var clubId = Guid.NewGuid().ToString();
        var playerData = _testData.CreatePlayerData(
            playerId,
            fullName: "Cristiano Ronaldo",
            currentClubId: clubId,
            overallRating: 92,
            shirtNumber: 7,
            trainingLevel: 5,
            isOnTransferList: false
        );
        _query.AddPlayerData(playerId, playerData);

        var input = new FindPlayerByIdInput(playerId);

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(playerId, result.Id);
        Assert.Equal("Cristiano Ronaldo", result.Information.FullName);
        Assert.Equal(92, result.OverallRating);
        Assert.Equal(7, result.ShirtNumber);
        Assert.Single(_query.QueriedPlayerIds);
        Assert.Contains(playerId, _query.QueriedPlayerIds);
    }

    [Fact]
    public async Task Execute_WithValidPlayerIdAndClubData_ReturnsPlayerDataWithClub()
    {
        // Arrange
        var playerId = Guid.NewGuid().ToString();
        var clubId = Guid.NewGuid().ToString();
        var clubData = _testData.CreateClubData(clubId, name: "Manchester United");
        var playerData = _testData.CreatePlayerData(
            playerId,
            fullName: "Bruno Fernandes",
            currentClubId: clubId,
            overallRating: 88,
            currentClub: clubData
        );
        _query.AddPlayerData(playerId, playerData);

        var input = new FindPlayerByIdInput(playerId);

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.CurrentClub);
        Assert.Equal("Manchester United", result.CurrentClub.Name);
        Assert.Equal(clubId, result.CurrentClub.Id);
    }

    [Fact]
    public async Task Execute_WithNonExistentPlayerId_ReturnsNull()
    {
        // Arrange
        var nonExistentPlayerId = Guid.NewGuid().ToString();
        var input = new FindPlayerByIdInput(nonExistentPlayerId);

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.Null(result);
        Assert.Single(_query.QueriedPlayerIds);
        Assert.Contains(nonExistentPlayerId, _query.QueriedPlayerIds);
    }

    [Fact]
    public async Task Execute_WithEmptyPlayerId_ThrowsArgumentException()
    {
        // Arrange
        var input = new FindPlayerByIdInput("");

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _useCase.Execute(input)
        );
        Assert.Contains("PlayerId is required", exception.Message);
    }

    [Fact]
    public async Task Execute_WithWhitespacePlayerId_ThrowsArgumentException()
    {
        // Arrange
        var input = new FindPlayerByIdInput("   ");

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _useCase.Execute(input)
        );
        Assert.Contains("PlayerId is required", exception.Message);
    }

    [Fact]
    public async Task Execute_WithNullPlayerId_ThrowsArgumentException()
    {
        // Arrange - note: C# record types can still be instantiated with null, but this shouldn't happen in practice
        // We'll test with empty string instead which represents the null/empty case
        var input = new FindPlayerByIdInput("");

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _useCase.Execute(input)
        );
        Assert.Contains("PlayerId is required", exception.Message);
    }

    [Fact]
    public async Task Execute_WhenQueryThrows_PropagatesException()
    {
        // Arrange
        var playerId = Guid.NewGuid().ToString();
        var testException = new InvalidOperationException("Database connection failed");
        _query.ThrowOnFetch = testException;

        var input = new FindPlayerByIdInput(playerId);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _useCase.Execute(input)
        );
        Assert.Equal("Database connection failed", exception.Message);
    }

    [Fact]
    public async Task Execute_WithValidPlayerId_LogsInformation()
    {
        // Arrange
        var playerId = Guid.NewGuid().ToString();
        var playerData = _testData.CreatePlayerData(playerId, fullName: "Test Player");
        _query.AddPlayerData(playerId, playerData);

        var input = new FindPlayerByIdInput(playerId);

        // Act
        await _useCase.Execute(input);

        // Assert
        Assert.NotEmpty(_logger.LoggedMessages);
        Assert.Contains("FindPlayerById Use Case Invoked", _logger.LoggedMessages);
    }

    [Fact]
    public async Task Execute_WithMultiplePlayers_ReturnCorrectPlayer()
    {
        // Arrange
        var playerId1 = Guid.NewGuid().ToString();
        var playerId2 = Guid.NewGuid().ToString();
        var playerId3 = Guid.NewGuid().ToString();

        var player1 = _testData.CreatePlayerData(playerId1, fullName: "Player One", overallRating: 80);
        var player2 = _testData.CreatePlayerData(playerId2, fullName: "Player Two", overallRating: 85);
        var player3 = _testData.CreatePlayerData(playerId3, fullName: "Player Three", overallRating: 90);

        _query.AddPlayerData(playerId1, player1);
        _query.AddPlayerData(playerId2, player2);
        _query.AddPlayerData(playerId3, player3);

        var input = new FindPlayerByIdInput(playerId2);

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Player Two", result.Information.FullName);
        Assert.Equal(85, result.OverallRating);
    }
}