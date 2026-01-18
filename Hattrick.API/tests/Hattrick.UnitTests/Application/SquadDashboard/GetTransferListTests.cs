using Hattrick.Application.Contracts.Ports;
using Hattrick.Application.SquadDashboard;
using Hattrick.Application.SquadManagement;
using Hattrick.Domain.Players;
using Hattrick.UnitTests.Shared;

namespace Hattrick.UnitTests.Application.SquadDashboard;

public class GetTransferListTests
{
    private readonly DefaultMockGetTransferListQuery _query;
    private readonly DefaultMockTestLogger<GetTransferList> _logger;
    private readonly GetTransferList _useCase;
    private readonly SquadDashboardTestData _testData = new();

    public GetTransferListTests()
    {
        _query = new DefaultMockGetTransferListQuery();
        _logger = new DefaultMockTestLogger<GetTransferList>();
        _useCase = new GetTransferList(_query, _logger);
    }

    [Fact]
    public async Task Execute_WithDefaultInput_ReturnsFirstPageOfPlayers()
    {
        // Arrange
        for (int i = 0; i < 25; i++)
        {
            var player = _testData.CreateTransferListPlayerData(
                playerId: Guid.NewGuid().ToString(),
                fullName: $"Player {i + 1}",
                overallRating: 75 + i,
                marketValueAmount: 1_000_000m + (i * 100_000m)
            );
            _query.AddTransferListPlayer(player);
        }

        var input = new GetTransferListInput();

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Page);
        Assert.Equal(20, result.PageSize);
        Assert.Equal(25, result.TotalItems);
        Assert.Equal(20, result.Items.Count);
    }

    [Fact]
    public async Task Execute_WithCustomPageSize_ReturnsPaginatedResults()
    {
        // Arrange
        for (int i = 0; i < 50; i++)
        {
            var player = _testData.CreateTransferListPlayerData(
                playerId: Guid.NewGuid().ToString(),
                fullName: $"Player {i + 1}",
                marketValueAmount: 1_000_000m
            );
            _query.AddTransferListPlayer(player);
        }

        var input = new GetTransferListInput(Page: 1, PageSize: 10);

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.Equal(1, result.Page);
        Assert.Equal(10, result.PageSize);
        Assert.Equal(50, result.TotalItems);
        Assert.Equal(10, result.Items.Count);
    }

    [Fact]
    public async Task Execute_WithPage2_ReturnsSecondPageOfPlayers()
    {
        // Arrange
        var playerIds = new List<string>();
        for (int i = 0; i < 25; i++)
        {
            var playerId = Guid.NewGuid().ToString();
            playerIds.Add(playerId);
            var player = _testData.CreateTransferListPlayerData(
                playerId: playerId,
                fullName: $"Player {i + 1}",
                marketValueAmount: 1_000_000m + (i * 100_000m)
            );
            _query.AddTransferListPlayer(player);
        }

        var input = new GetTransferListInput(Page: 2, PageSize: 10);

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.Equal(2, result.Page);
        Assert.Equal(10, result.PageSize);
        Assert.Equal(25, result.TotalItems);
        Assert.Equal(10, result.Items.Count);
        // Verify these are different players from page 1
        Assert.DoesNotContain(result.Items[0].Id, playerIds.Take(10));
    }

    [Fact]
    public async Task Execute_WithPositionFilter_ReturnsOnlyPlayersOfThatPosition()
    {
        // Arrange
        // Add strikers
        for (int i = 0; i < 5; i++)
        {
            var player = _testData.CreateTransferListPlayerData(
                playerId: Guid.NewGuid().ToString(),
                fullName: $"Striker {i + 1}",
                position: PlayerPosition.ST
            );
            _query.AddTransferListPlayer(player);
        }

        // Add midfielders
        for (int i = 0; i < 8; i++)
        {
            var player = _testData.CreateTransferListPlayerData(
                playerId: Guid.NewGuid().ToString(),
                fullName: $"Midfielder {i + 1}",
                position: PlayerPosition.CM
            );
            _query.AddTransferListPlayer(player);
        }

        // Add defenders
        for (int i = 0; i < 6; i++)
        {
            var player = _testData.CreateTransferListPlayerData(
                playerId: Guid.NewGuid().ToString(),
                fullName: $"Defender {i + 1}",
                position: PlayerPosition.CB
            );
            _query.AddTransferListPlayer(player);
        }

        var input = new GetTransferListInput(Position: PlayerPosition.CM);

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.Equal(8, result.TotalItems);
        Assert.All(result.Items, player => Assert.Equal(PlayerPosition.CM, player.NaturalPosition));
    }

    [Fact]
    public async Task Execute_WithMarketValueSortingDescending_ReturnsPlayersOrderedByValueDesc()
    {
        // Arrange
        var player1 = _testData.CreateTransferListPlayerData(
            playerId: Guid.NewGuid().ToString(),
            fullName: "Expensive Player",
            marketValueAmount: 5_000_000m
        );
        var player2 = _testData.CreateTransferListPlayerData(
            playerId: Guid.NewGuid().ToString(),
            fullName: "Mid Price Player",
            marketValueAmount: 2_000_000m
        );
        var player3 = _testData.CreateTransferListPlayerData(
            playerId: Guid.NewGuid().ToString(),
            fullName: "Cheap Player",
            marketValueAmount: 500_000m
        );

        _query.AddTransferListPlayer(player2);
        _query.AddTransferListPlayer(player3);
        _query.AddTransferListPlayer(player1);

        var input = new GetTransferListInput(
            SortBy: TransferSortField.MarketValue,
            Direction: Sorting.Desc
        );

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.Equal(3, result.Items.Count);
        Assert.Equal("Expensive Player", result.Items[0].FullName);
        Assert.Equal("Mid Price Player", result.Items[1].FullName);
        Assert.Equal("Cheap Player", result.Items[2].FullName);
    }

    [Fact]
    public async Task Execute_WithMarketValueSortingAscending_ReturnsPlayersOrderedByValueAsc()
    {
        // Arrange
        var player1 = _testData.CreateTransferListPlayerData(
            playerId: Guid.NewGuid().ToString(),
            fullName: "Expensive Player",
            marketValueAmount: 5_000_000m
        );
        var player2 = _testData.CreateTransferListPlayerData(
            playerId: Guid.NewGuid().ToString(),
            fullName: "Mid Price Player",
            marketValueAmount: 2_000_000m
        );
        var player3 = _testData.CreateTransferListPlayerData(
            playerId: Guid.NewGuid().ToString(),
            fullName: "Cheap Player",
            marketValueAmount: 500_000m
        );

        _query.AddTransferListPlayer(player1);
        _query.AddTransferListPlayer(player3);
        _query.AddTransferListPlayer(player2);

        var input = new GetTransferListInput(
            SortBy: TransferSortField.MarketValue,
            Direction: Sorting.Asc
        );

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.Equal(3, result.Items.Count);
        Assert.Equal("Cheap Player", result.Items[0].FullName);
        Assert.Equal("Mid Price Player", result.Items[1].FullName);
        Assert.Equal("Expensive Player", result.Items[2].FullName);
    }

    [Fact]
    public async Task Execute_WithPlayerNameSorting_ReturnsPlayersOrderedByName()
    {
        // Arrange
        var playerC = _testData.CreateTransferListPlayerData(
            playerId: Guid.NewGuid().ToString(),
            fullName: "Cristiano Ronaldo"
        );
        var playerA = _testData.CreateTransferListPlayerData(
            playerId: Guid.NewGuid().ToString(),
            fullName: "Andriy Shevchenko"
        );
        var playerB = _testData.CreateTransferListPlayerData(
            playerId: Guid.NewGuid().ToString(),
            fullName: "Bruno Fernandes"
        );

        _query.AddTransferListPlayer(playerC);
        _query.AddTransferListPlayer(playerA);
        _query.AddTransferListPlayer(playerB);

        var input = new GetTransferListInput(
            SortBy: TransferSortField.PlayerName,
            Direction: Sorting.Asc
        );

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.Equal(3, result.Items.Count);
        Assert.Equal("Andriy Shevchenko", result.Items[0].FullName);
        Assert.Equal("Bruno Fernandes", result.Items[1].FullName);
        Assert.Equal("Cristiano Ronaldo", result.Items[2].FullName);
    }

    [Fact]
    public async Task Execute_WithClubNameSorting_ReturnsPlayersOrderedByClub()
    {
        // Arrange
        var playerZ = _testData.CreateTransferListPlayerData(
            playerId: Guid.NewGuid().ToString(),
            fullName: "Player Z",
            currentClubName: "Zenit"
        );
        var playerM = _testData.CreateTransferListPlayerData(
            playerId: Guid.NewGuid().ToString(),
            fullName: "Player M",
            currentClubName: "Manchester United"
        );
        var playerA = _testData.CreateTransferListPlayerData(
            playerId: Guid.NewGuid().ToString(),
            fullName: "Player A",
            currentClubName: "Arsenal"
        );

        _query.AddTransferListPlayer(playerZ);
        _query.AddTransferListPlayer(playerM);
        _query.AddTransferListPlayer(playerA);

        var input = new GetTransferListInput(
            SortBy: TransferSortField.ClubName,
            Direction: Sorting.Asc
        );

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.Equal(3, result.Items.Count);
        Assert.Equal("Arsenal", result.Items[0].CurrentClubName);
        Assert.Equal("Manchester United", result.Items[1].CurrentClubName);
        Assert.Equal("Zenit", result.Items[2].CurrentClubName);
    }

    [Fact]
    public async Task Execute_WithRatingSorting_ReturnsPlayersOrderedByRating()
    {
        // Arrange
        var playerHigh = _testData.CreateTransferListPlayerData(
            playerId: Guid.NewGuid().ToString(),
            fullName: "Top Player",
            overallRating: 95,
            marketValueAmount: 5_000_000m
        );
        var playerMid = _testData.CreateTransferListPlayerData(
            playerId: Guid.NewGuid().ToString(),
            fullName: "Mid Player",
            overallRating: 80,
            marketValueAmount: 2_000_000m
        );
        var playerLow = _testData.CreateTransferListPlayerData(
            playerId: Guid.NewGuid().ToString(),
            fullName: "Low Player",
            overallRating: 65,
            marketValueAmount: 500_000m
        );

        _query.AddTransferListPlayer(playerLow);
        _query.AddTransferListPlayer(playerHigh);
        _query.AddTransferListPlayer(playerMid);

        var input = new GetTransferListInput(
            SortBy: TransferSortField.MarketValue,
            Direction: Sorting.Desc
        );

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.Equal(3, result.Items.Count);
        Assert.Equal(95, result.Items[0].OverallRating);
        Assert.Equal(80, result.Items[1].OverallRating);
        Assert.Equal(65, result.Items[2].OverallRating);
    }

    [Fact]
    public async Task Execute_WithZeroPage_ThrowsArgumentException()
    {
        // Arrange
        var input = new GetTransferListInput(Page: 0);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _useCase.Execute(input)
        );
        Assert.Contains("Page must be >= 1", exception.Message);
    }

    [Fact]
    public async Task Execute_WithNegativePage_ThrowsArgumentException()
    {
        // Arrange
        var input = new GetTransferListInput(Page: -5);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _useCase.Execute(input)
        );
        Assert.Contains("Page must be >= 1", exception.Message);
    }

    [Fact]
    public async Task Execute_WithZeroPageSize_ThrowsArgumentException()
    {
        // Arrange
        var input = new GetTransferListInput(PageSize: 0);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _useCase.Execute(input)
        );
        Assert.Contains("PageSize must be >= 1", exception.Message);
    }

    [Fact]
    public async Task Execute_WithNegativePageSize_ThrowsArgumentException()
    {
        // Arrange
        var input = new GetTransferListInput(PageSize: -10);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _useCase.Execute(input)
        );
        Assert.Contains("PageSize must be >= 1", exception.Message);
    }

    [Fact]
    public async Task Execute_WithEmptyTransferList_ReturnsEmptyResults()
    {
        // Arrange
        var input = new GetTransferListInput();

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalItems);
        Assert.Equal(1, result.Page);
    }

    [Fact]
    public async Task Execute_WithPositionFilterAndNoMatches_ReturnsEmptyResults()
    {
        // Arrange
        for (int i = 0; i < 5; i++)
        {
            var player = _testData.CreateTransferListPlayerData(
                playerId: Guid.NewGuid().ToString(),
                fullName: $"Striker {i + 1}",
                position: PlayerPosition.ST
            );
            _query.AddTransferListPlayer(player);
        }

        var input = new GetTransferListInput(Position: PlayerPosition.GK);

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalItems);
    }

    [Fact]
    public async Task Execute_WhenQueryThrows_PropagatesException()
    {
        // Arrange
        var testException = new InvalidOperationException("Database error");
        _query.ThrowOnFetch = testException;

        var input = new GetTransferListInput();

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _useCase.Execute(input)
        );
        Assert.Equal("Database error", exception.Message);
    }

    [Fact]
    public async Task Execute_LogsTransferListFetch()
    {
        // Arrange
        var player = _testData.CreateTransferListPlayerData(
            playerId: Guid.NewGuid().ToString(),
            fullName: "Test Player"
        );
        _query.AddTransferListPlayer(player);

        var input = new GetTransferListInput(Page: 2, PageSize: 15);

        // Act
        await _useCase.Execute(input);

        // Assert
        Assert.True(_logger.LoggedMessages.Count > 0);
        var logMessage = _logger.LoggedMessages[0];
        Assert.Contains("Fetching transfer list", logMessage);
    }

    [Fact]
    public async Task Execute_WithCombinedFiltersAndSorting_ReturnsCorrectResults()
    {
        // Arrange
        // Add defenders from different clubs with varying values
        for (int i = 0; i < 5; i++)
        {
            var player = _testData.CreateTransferListPlayerData(
                playerId: Guid.NewGuid().ToString(),
                fullName: $"Defender {i + 1}",
                position: PlayerPosition.CB,
                currentClubName: i % 2 == 0 ? "Club A" : "Club B",
                overallRating: 75 + i,
                marketValueAmount: 2_000_000m + (i * 500_000m)
            );
            _query.AddTransferListPlayer(player);
        }

        // Add strikers (should be filtered out)
        for (int i = 0; i < 3; i++)
        {
            var player = _testData.CreateTransferListPlayerData(
                playerId: Guid.NewGuid().ToString(),
                fullName: $"Striker {i + 1}",
                position: PlayerPosition.ST
            );
            _query.AddTransferListPlayer(player);
        }

        var input = new GetTransferListInput(
            Page: 1,
            PageSize: 10,
            Position: PlayerPosition.CB,
            SortBy: TransferSortField.MarketValue,
            Direction: Sorting.Desc
        );

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.Equal(5, result.TotalItems);
        Assert.Equal(5, result.Items.Count);
        Assert.All(result.Items, player => Assert.Equal(PlayerPosition.CB, player.NaturalPosition));
        // Verify descending by market value
        for (int i = 1; i < result.Items.Count; i++)
        {
            Assert.True(result.Items[i - 1].MarketValueAmount >= result.Items[i].MarketValueAmount);
        }
    }
}