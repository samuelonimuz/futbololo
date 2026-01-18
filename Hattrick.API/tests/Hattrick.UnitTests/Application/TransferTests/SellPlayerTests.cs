using Hattrick.Application.SquadDashboard;
using Hattrick.Application.SquadManagement;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Authentication.Managers;
using Hattrick.Domain.Finances;
using Hattrick.Domain.Players;
using Hattrick.UnitTests.Shared;

namespace Hattrick.UnitTests.Application.TransferTests;

public sealed class SellPlayerTests
{
    private readonly DefaultMockManagerRepository _managerRepository;
    private readonly DefaultMockPlayerRepository _playerRepository;
    private readonly MockUnitOfWork _unitOfWork;
    private readonly DefaultMockTestLogger<SellPlayer> _logger;
    private readonly SellPlayer _useCase;

    private readonly TransferTestData _data = new();

    private readonly string _defaultPlayerId = PlayerId.Create().Value;
    private readonly string _defaultManagerId = ManagerId.Create().Value;

    public SellPlayerTests()
    {
        _managerRepository = new DefaultMockManagerRepository();
        _playerRepository = new DefaultMockPlayerRepository();
        _unitOfWork = new MockUnitOfWork();
        _logger = new DefaultMockTestLogger<SellPlayer>();

        _useCase = new SellPlayer(
            _managerRepository,
            _playerRepository,
            _unitOfWork,
            _logger
        );
    }

    [Fact]
    public async Task Execute_WithValidInput_ListsPlayerForSale_AndUpdatesRepo()
    {
        // Arrange
        var club = _data.CreateClub("Buyer FC", transferBudget: 1_000_000m);
        var manager = _data.CreateHiredManager(club);

        var player = _data.CreatePlayer(
            club: club,
            shirtNumber: 11,
            onTransferList: false,
            marketValue: new Money(200_000m, "EUR"),
            fullName: "Player To Sell"
        );

        await _managerRepository.Save(manager);
        await _playerRepository.Seed(player);

        var input = new SellPlayerInput(
            ManagerId: manager.Id.Value,
            PlayerId: player.Id.Value
        );

        // Act
        await _useCase.Execute(input);

        // Assert
        Assert.True(player.IsOnTransferList);
        Assert.Single(_playerRepository.SavedPlayers); 
        Assert.Contains(_logger.LoggedMessages, m => m.Contains("Searching player"));
        Assert.Contains(_logger.LoggedMessages, m => m.Contains("Player listed for sale"));
    }

    [Fact]
    public async Task Execute_WithEmptyManagerId_ThrowsArgumentException()
    {
        // Arrange
        var input = new SellPlayerInput("", _defaultPlayerId);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _useCase.Execute(input));
    }

    [Fact]
    public async Task Execute_WithEmptyPlayerId_ThrowsArgumentException()
    {
        // Arrange
        var input = new SellPlayerInput(_defaultManagerId, "");

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _useCase.Execute(input));
    }

    [Fact]
    public async Task Execute_WhenManagerNotFound_ThrowsInvalidOperationException()
    {
        // Arrange 
        var input = new SellPlayerInput(_defaultManagerId, _defaultPlayerId);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.Execute(input));
        Assert.Contains("Manager not found", ex.Message);
    }

    [Fact]
    public async Task Execute_WhenManagerNotHired_ThrowsInvalidOperationException()
    {
        // Arrange
        var manager = _data.CreateManager();
        await _managerRepository.Save(manager);

        var input = new SellPlayerInput(manager.Id.Value, _defaultPlayerId);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.Execute(input));
        Assert.Contains("not hired", ex.Message);
    }

    [Fact]
    public async Task Execute_WhenPlayerNotFound_ThrowsInvalidOperationException()
    {
        // Arrange
        var club = _data.CreateClub("Club FC", transferBudget: 1_000_000m);
        var manager = _data.CreateHiredManager(club);
        await _managerRepository.Save(manager);

        var input = new SellPlayerInput(manager.Id.Value, _defaultPlayerId);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.Execute(input));
        Assert.Contains("Player not found", ex.Message);
    }

    [Fact]
    public async Task Execute_WhenPlayerNotFromManagersClub_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        var managersClub = _data.CreateClub("Managers FC", transferBudget: 1_000_000m);
        var otherClub = _data.CreateClub("Other FC", transferBudget: 1_000_000m);

        var manager = _data.CreateHiredManager(managersClub);

        var player = _data.CreatePlayer(
            club: otherClub,      
            shirtNumber: 7,
            onTransferList: false,
            marketValue: new Money(50_000m, "EUR")
        );

        await _managerRepository.Save(manager);
        await _playerRepository.Seed(player);

        var input = new SellPlayerInput(manager.Id.Value, player.Id.Value);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _useCase.Execute(input));
        Assert.Contains("only sell/list players from your club", ex.Message);
    }

    [Fact]
    public async Task Execute_WhenPlayerAlreadyOnTransferList_ThrowsInvalidOperationException()
    {
        // Arrange
        var club = _data.CreateClub("Club FC", transferBudget: 1_000_000m);
        var manager = _data.CreateHiredManager(club);

        var player = _data.CreatePlayer(
            club: club,
            shirtNumber: 10,
            onTransferList: true, 
            marketValue: new Money(100_000m, "EUR")
        );

        await _managerRepository.Save(manager);
        await _playerRepository.Seed(player);

        var input = new SellPlayerInput(manager.Id.Value, player.Id.Value);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.Execute(input));
        Assert.Contains("already on transfer list", ex.Message);
    }
}
