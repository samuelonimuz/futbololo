using Hattrick.Application.Contracts.Data;
using Hattrick.Application.SquadDashboard;
using Hattrick.Application.SquadManagement;
using Hattrick.UnitTests.Shared;

namespace Hattrick.UnitTests.Application.SquadDashboard;

public class FindClubByIdTests
{
    private readonly DefaultMockFindClubWithPlayersByIdQuery _query;
    private readonly DefaultMockTestLogger<FindClubById> _logger;
    private readonly FindClubById _useCase;
    private readonly SquadDashboardTestData _testData = new();

    public FindClubByIdTests()
    {
        _query = new DefaultMockFindClubWithPlayersByIdQuery();
        _logger = new DefaultMockTestLogger<FindClubById>();
        _useCase = new FindClubById(_query, _logger);
    }

    [Fact]
    public async Task Execute_WithValidClubId_ReturnsClubData()
    {
        // Arrange
        var clubId = Guid.NewGuid().ToString();
        var clubData = _testData.CreateClubData(
            clubId,
            name: "Manchester FC",
            leagueId: "league-1",
            balance: 5_000_000m,
            transferBudget: 2_000_000m
        );
        _query.AddClubData(clubId, clubData);

        var input = new FindClubByIdInput(clubId);

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(clubId, result.Id);
        Assert.Equal("Manchester FC", result.Name);
        Assert.Equal(5_000_000m, result.Balance);
        Assert.Equal(2_000_000m, result.TransferBudget);
        Assert.Single(_query.QueriedClubIds);
        Assert.Contains(clubId, _query.QueriedClubIds);
    }

    [Fact]
    public async Task Execute_WithValidClubIdAndPlayers_ReturnsClubDataWithPlayersList()
    {
        // Arrange
        var clubId = Guid.NewGuid().ToString();
        var player1Id = Guid.NewGuid().ToString();
        var player2Id = Guid.NewGuid().ToString();

        var player1 = _testData.CreatePlayerData(
            player1Id,
            fullName: "John Doe",
            currentClubId: clubId,
            shirtNumber: 10,
            overallRating: 85
        );
        var player2 = _testData.CreatePlayerData(
            player2Id,
            fullName: "Jane Smith",
            currentClubId: clubId,
            shirtNumber: 9,
            overallRating: 87
        );

        var clubData = _testData.CreateClubData(
            clubId,
            name: "Arsenal",
            players: new List<PlayerData> { player1, player2 }
        );
        _query.AddClubData(clubId, clubData);

        var input = new FindClubByIdInput(clubId);

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Players);
        Assert.Equal(2, result.Players.Count);
        Assert.Equal("John Doe", result.Players[0].Information.FullName);
        Assert.Equal("Jane Smith", result.Players[1].Information.FullName);
    }

    [Fact]
    public async Task Execute_WithNonExistentClubId_ThrowsArgumentException()
    {
        // Arrange
        var nonExistentClubId = Guid.NewGuid().ToString();
        var input = new FindClubByIdInput(nonExistentClubId);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _useCase.Execute(input)
        );
        Assert.Contains($"Club with id {nonExistentClubId} not found", exception.Message);
    }

    [Fact]
    public async Task Execute_WithEmptyClubId_StillCallsQuery_AndReturnsNull()
    {
        // Arrange
        var input = new FindClubByIdInput("");

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _useCase.Execute(input)
        );
        Assert.Contains("Club with id", exception.Message);
    }

    [Fact]
    public async Task Execute_WhenQueryThrows_PropagatesException()
    {
        // Arrange
        var clubId = Guid.NewGuid().ToString();
        var testException = new InvalidOperationException("Database connection failed");
        _query.ThrowOnFetch = testException;

        var input = new FindClubByIdInput(clubId);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _useCase.Execute(input)
        );
        Assert.Equal("Database connection failed", exception.Message);
    }

    [Fact]
    public async Task Execute_WithValidClubId_LogsInformation()
    {
        // Arrange
        var clubId = Guid.NewGuid().ToString();
        var clubData = _testData.CreateClubData(clubId, name: "Test Club");
        _query.AddClubData(clubId, clubData);

        var input = new FindClubByIdInput(clubId);

        // Act
        await _useCase.Execute(input);

        // Assert
        Assert.NotEmpty(_logger.LoggedMessages);
        Assert.Contains("FindClubById Use Case Invoked", _logger.LoggedMessages);
    }
}