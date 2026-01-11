using Hattrick.Application.SquadDashboard;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Finances;
using Hattrick.Domain.Players;
using Hattrick.Domain.World;
using Hattrick.UnitTests.Shared;

namespace Hattrick.UnitTests.Application.TransferTests;

public sealed class BuyPlayerTests
{
    private readonly DefaultMockManagerRepository _managerRepository;
    private readonly DefaultMockPlayerRepository _playerRepository;
    private readonly DefaultMockClubRepository _clubRepository;
    private readonly BuyPlayer _useCase;
    private readonly TransferTestData _data = new TransferTestData();
    
    private readonly string _defaultPlayerId = PlayerId.Create().Value;
    private readonly string _defaultManagerId = ManagerId.Create().Value;

    public BuyPlayerTests()
    {
        _managerRepository = new DefaultMockManagerRepository();
        _playerRepository = new DefaultMockPlayerRepository();
        _clubRepository = new DefaultMockClubRepository();
        var unitOfWork = new MockUnitOfWork();
        DefaultMockTestLogger<BuyPlayer> logger = new();

        _useCase = new BuyPlayer(
            _managerRepository,
            _playerRepository,
            _clubRepository,
            unitOfWork,
            logger
        );
    }
    

    [Fact]
    public async Task Execute_WithValidInput_BuysPlayer_UpdatesRepos_AndReturnsIds()
    {
        // Arrange
        var buyerClub = _data.CreateClub("Buyer FC", transferBudget: 1_000_000m);
        var sellerClub = _data.CreateClub("Seller FC", transferBudget: 1_000_000m);
        var manager = _data.CreateHiredManager(buyerClub);

        var player = _data.CreatePlayer(
            club: sellerClub,
            shirtNumber: 11,
            onTransferList: true,
            marketValue: new Money(200_000m, "EUR"),
            fullName: "Ronaldo Test"
        );

        await _managerRepository.Save(manager);
        await _clubRepository.Seed(buyerClub);
        await _clubRepository.Seed(sellerClub);
        await _playerRepository.Seed(player);

        var input = new BuyPlayerInput(
            BuyerManagerId: manager.Id.Value,
            PlayerId: player.Id.Value,
            ContractSeasons: 12,
            NewShirtNumber: 9,
            Currency: "EUR"
        );

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.Equal(sellerClub.Id.Value, result.FromClubId);
        Assert.Equal(buyerClub.Id.Value, result.ToClubId);

        // In your mock, Update() adds to SavedPlayers
        Assert.Single(_playerRepository.SavedPlayers);
        Assert.Single(_clubRepository.UpdatedClubs);

        Assert.Equal(buyerClub.Id, player.CurrentClubId);
        Assert.Equal(9, player.ShirtNumber);
        Assert.False(player.IsOnTransferList);

        Assert.True(buyerClub.Finances.TransferBudget.Amount < 1_000_000m);
    }

    [Fact]
    public async Task Execute_WithEmptyBuyerManagerId_ThrowsArgumentException()
    {
        // Arrange
        var input = new BuyPlayerInput("", _defaultPlayerId, 1, 10);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _useCase.Execute(input));
    }

    [Fact]
    public async Task Execute_WithEmptyPlayerId_ThrowsArgumentException()
    {
        // Arrange
        var input = new BuyPlayerInput(_defaultManagerId, "", 1, 10);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _useCase.Execute(input));
    }

    [Fact]
    public async Task Execute_WithContractSeasonsZero_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var input = new BuyPlayerInput(_defaultManagerId, _defaultPlayerId, 0, 10);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _useCase.Execute(input));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    public async Task Execute_WithInvalidShirtNumber_ThrowsArgumentOutOfRangeException(int shirtNumber)
    {
        // Arrange
        var input = new BuyPlayerInput(_defaultManagerId, _defaultPlayerId, 1, shirtNumber);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _useCase.Execute(input));
    }

    [Fact]
    public async Task Execute_WhenManagerNotFound_ThrowsInvalidOperationException()
    {
        // Arrange (valid GUID id, but repo doesn't contain the manager)
        var input = new BuyPlayerInput(_defaultManagerId, _defaultPlayerId, 1, 10);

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

        var input = new BuyPlayerInput(manager.Id.Value, _defaultPlayerId, 1, 10);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.Execute(input));
        Assert.Contains("not hired", ex.Message);
    }

    [Fact]
    public async Task Execute_WhenBuyerClubNotFound_ThrowsInvalidOperationException()
    {
        // Arrange
        var buyerClub = _data.CreateClub("Buyer FC", transferBudget: 1_000_000m);
        var manager = _data.CreateHiredManager(buyerClub);

        await _managerRepository.Save(manager);
        // buyer club NOT seeded => buyer club not found

        var input = new BuyPlayerInput(manager.Id.Value, _defaultPlayerId, 1, 10);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.Execute(input));
        Assert.Contains("Buyer club not found", ex.Message);
    }

    [Fact]
    public async Task Execute_WhenPlayerNotFound_ThrowsInvalidOperationException()
    {
        // Arrange
        var buyerClub = _data.CreateClub("Buyer FC", transferBudget: 1_000_000m);
        var manager = _data.CreateHiredManager(buyerClub);

        await _managerRepository.Save(manager);
        await _clubRepository.Seed(buyerClub);

        var input = new BuyPlayerInput(manager.Id.Value, _defaultPlayerId, 1, 10);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.Execute(input));
        Assert.Contains("Player not found", ex.Message);
    }

    [Fact]
    public async Task Execute_WhenPlayerNotOnTransferList_ThrowsInvalidOperationException()
    {
        // Arrange
        var buyerClub = _data.CreateClub("Buyer FC", transferBudget: 1_000_000m);
        var sellerClub = _data.CreateClub("Seller FC", transferBudget: 1_000_000m);
        var manager = _data.CreateHiredManager(buyerClub);

        var player = _data.CreatePlayer(
            club: sellerClub,
            shirtNumber: 11,
            onTransferList: false,
            marketValue: new Money(200_000m, "EUR")
        );

        await _managerRepository.Save(manager);
        await _clubRepository.Seed(buyerClub);
        await _playerRepository.Seed(player);

        var input = new BuyPlayerInput(manager.Id.Value, player.Id.Value, 1, 10);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.Execute(input));
        Assert.Contains("not on transfer list", ex.Message);
    }

    [Fact]
    public async Task Execute_WhenBuyingFromOwnClub_ThrowsInvalidOperationException()
    {
        // Arrange
        var buyerClub = _data.CreateClub("Buyer FC", transferBudget: 1_000_000m);
        var manager = _data.CreateHiredManager(buyerClub);

        var player = _data.CreatePlayer(
            club: buyerClub,
            shirtNumber: 11,
            onTransferList: true,
            marketValue: new Money(200_000m, "EUR")
        );

        await _managerRepository.Save(manager);
        await _clubRepository.Seed(buyerClub);
        await _playerRepository.Seed(player);

        var input = new BuyPlayerInput(manager.Id.Value, player.Id.Value, 1, 10);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.Execute(input));
        Assert.Contains("own club", ex.Message);
    }

    [Fact]
    public async Task Execute_WhenShirtNumberTaken_ThrowsInvalidOperationException()
    {
        // Arrange
        var buyerClub = _data.CreateClub("Buyer FC", transferBudget: 1_000_000m);
        var sellerClub = _data.CreateClub("Seller FC", transferBudget: 1_000_000m);
        var manager = _data.CreateHiredManager(buyerClub);

        var playerForSale = _data.CreatePlayer(
            club: sellerClub,
            shirtNumber: 11,
            onTransferList: true,
            marketValue: new Money(200_000m, "EUR")
        );

        var existingInBuyer = _data.CreatePlayer(
            club: buyerClub,
            shirtNumber: 9,
            onTransferList: false,
            marketValue: new Money(10_000m, "EUR")
        );

        await _managerRepository.Save(manager);
        await _clubRepository.Seed(buyerClub);
        await _playerRepository.Seed(playerForSale);
        await _playerRepository.Seed(existingInBuyer);

        var input = new BuyPlayerInput(manager.Id.Value, playerForSale.Id.Value, 1, 9);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.Execute(input));
        Assert.Contains("already taken", ex.Message);
    }

    [Fact]
    public async Task Execute_WhenCurrencyDiffers_StillBuysPlayer()
    {
        // Arrange
        var buyerClub = _data.CreateClub("Buyer FC", transferBudget: 1_000_000m, currency: "EUR");
        var sellerClub = _data.CreateClub("Seller FC", transferBudget: 1_000_000m, currency: "USD");
        var manager = _data.CreateHiredManager(buyerClub);

        var player = _data.CreatePlayer(
            club: sellerClub,
            shirtNumber: 11,
            onTransferList: true,
            marketValue: new Money(200_000m, "USD")
        );

        await _managerRepository.Save(manager);
        await _clubRepository.Seed(buyerClub);
        await _playerRepository.Seed(player);

        var input = new BuyPlayerInput(manager.Id.Value, player.Id.Value, 1, 10, Currency: "EUR");

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.Equal(sellerClub.Id.Value, result.FromClubId);
        Assert.Equal(buyerClub.Id.Value, result.ToClubId);
        Assert.Single(_playerRepository.SavedPlayers);
        Assert.Single(_clubRepository.UpdatedClubs);
    }
}
