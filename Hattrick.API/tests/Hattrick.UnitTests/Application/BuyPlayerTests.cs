using System;
using System.Threading.Tasks;
using Hattrick.Application.SquadDashboard;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Finances;
using Hattrick.Domain.Players;
using Hattrick.Domain.World;
using Hattrick.UnitTests.Shared;
using Xunit;

namespace Hattrick.UnitTests.Application;

public sealed class BuyPlayerTests
{
    private readonly DefaultMockManagerRepository _managerRepository;
    private readonly DefaultMockPlayerRepository _playerRepository;
    private readonly DefaultMockClubRepository _clubRepository;
    private readonly MockUnitOfWork _unitOfWork;
    private readonly DefaultMockTestLogger<BuyPlayer> _logger;
    private readonly BuyPlayer _useCase;

    // ✅ Always valid GUID strings (UuidEntityId parses Guid)
    private readonly string _defaultPlayerId = PlayerId.Create().Value;
    private readonly string _defaultManagerId = ManagerId.Create().Value;
    private readonly string _defaultClubId = ClubId.Create().Value;

    public BuyPlayerTests()
    {
        _managerRepository = new DefaultMockManagerRepository();
        _playerRepository = new DefaultMockPlayerRepository();
        _clubRepository = new DefaultMockClubRepository();
        _unitOfWork = new MockUnitOfWork();
        _logger = new DefaultMockTestLogger<BuyPlayer>();

        _useCase = new BuyPlayer(
            _managerRepository,
            _playerRepository,
            _clubRepository,
            _unitOfWork,
            _logger
        );
    }

    // --------------------------------------------------------------------
    // Test policies
    // --------------------------------------------------------------------

    private sealed class TestClubSetupPolicy : IClubSetupPolicy
    {
        private readonly decimal _balance;
        private readonly decimal _transfer;
        private readonly decimal _wage;
        private readonly string _currency;

        public TestClubSetupPolicy(decimal balance, decimal transfer, decimal wage, string currency = "EUR")
        {
            _balance = balance;
            _transfer = transfer;
            _wage = wage;
            _currency = currency;
        }

        public ClubFinances GetInitialFinances(Tier tier)
            => ClubFinances.Create(_balance, _transfer, _wage, _currency);

        public string GetSeasonGoal(Tier tier) => "Stay up";
    }

    private sealed class TestPlayerValuationPolicy : IPlayerValuationPolicy
    {
        private readonly Money _fixed;
        public TestPlayerValuationPolicy(Money fixedValue) => _fixed = fixedValue;

        public Money CalculateMarketValue(PlayerPosition naturalPosition, int age, PlayerStats stats, Tier clubTier)
            => _fixed;
    }

    // --------------------------------------------------------------------
    // Builders (✅ GUID-safe)
    // --------------------------------------------------------------------

    private static string NewGuid() => Guid.NewGuid().ToString();

    private static LeagueId CreateLeagueId() => LeagueId.Create();

    private static Country CreateCountry() => Country.Create("Belgium", "BE");

    private static UserId CreateUserId(string? guid = null)
        => UserId.Create(guid ?? NewGuid()); // ✅ DO NOT use "user-1"

    private static PlayerInformation CreatePlayerInfo(string fullName = "John Doe")
        => PlayerInformation.Create(
            fullName: fullName,
            faceUrl: "https://example.com/face.png",
            dateOfBirth: new DateOnly(2000, 1, 1),
            nationality: CreateCountry(),
            preferredFoot: PreferredFoot.Right,
            naturalPosition: PlayerPosition.ST,
            secondaryPosition: null,
            heightCm: 180,
            weightKg: 75
        );

    private static Club CreateClub(
        string name,
        decimal transferBudget,
        string currency = "EUR",
        Tier tier = Tier.B,
        ClubId? forcedId = null
    )
    {
        var setupPolicy = new TestClubSetupPolicy(
            balance: 1_000_000m,
            transfer: transferBudget,
            wage: 500_000m,
            currency: currency
        );

        return Club.Create(
            name: name,
            shieldUrl: "https://shield",
            leagueId: CreateLeagueId(),
            tier: tier,
            tShirtColor: "Red",
            stadiumName: "Stadium",
            isBackgroundClub: false,
            setupPolicy: setupPolicy,
            currentLineup: null,
            clubId: forcedId
        );
    }

    private static Manager CreateManager()
    {
        // ✅ UserId must be GUID-backed
        return Manager.Create(
            userId: CreateUserId(),
            displayName: "Coach",
            nationality: CreateCountry(),
            profilePictureUrl: null
        );
    }

    private static Manager CreateHiredManager(Club club)
    {
        var manager = CreateManager();
        manager.SignContract(club.LeagueId, club.Id);
        return manager;
    }

    private static Player CreatePlayer(
        Club club,
        int shirtNumber,
        bool onTransferList,
        Money marketValue,
        PlayerId? forcedId = null,
        string fullName = "John Doe"
    )
    {
        var start = DateOnly.FromDateTime(DateTime.UtcNow);
        var end = start.AddMonths(12);

        var valuationPolicy = new TestPlayerValuationPolicy(marketValue);

        var p = Player.Create(
            information: CreatePlayerInfo(fullName),
            currentClubId: club.Id,
            clubTier: club.Tier,
            contractDurationSeasons: 12,
            contractStart: start,
            contractEnd: end,
            shirtNumber: shirtNumber,
            valuationPolicy: valuationPolicy,
            trainingLevel: 1,
            isOnTransferList: onTransferList,
            forcedId: forcedId,
            forcedStats: null
        );

        if (onTransferList) p.PutOnTransferList();
        else p.RemoveFromTransferList();

        return p;
    }

    // --------------------------------------------------------------------
    // Tests (AAA)
    // --------------------------------------------------------------------

    [Fact]
    public async Task Execute_WithValidInput_BuysPlayer_UpdatesRepos_AndReturnsIds()
    {
        // Arrange
        var buyerClub = CreateClub("Buyer FC", transferBudget: 1_000_000m);
        var sellerClub = CreateClub("Seller FC", transferBudget: 1_000_000m);
        var manager = CreateHiredManager(buyerClub);

        var player = CreatePlayer(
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
        var manager = CreateManager(); // Jobless by default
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
        var buyerClub = CreateClub("Buyer FC", transferBudget: 1_000_000m);
        var manager = CreateHiredManager(buyerClub);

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
        var buyerClub = CreateClub("Buyer FC", transferBudget: 1_000_000m);
        var manager = CreateHiredManager(buyerClub);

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
        var buyerClub = CreateClub("Buyer FC", transferBudget: 1_000_000m);
        var sellerClub = CreateClub("Seller FC", transferBudget: 1_000_000m);
        var manager = CreateHiredManager(buyerClub);

        var player = CreatePlayer(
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
        var buyerClub = CreateClub("Buyer FC", transferBudget: 1_000_000m);
        var manager = CreateHiredManager(buyerClub);

        var player = CreatePlayer(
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
        var buyerClub = CreateClub("Buyer FC", transferBudget: 1_000_000m);
        var sellerClub = CreateClub("Seller FC", transferBudget: 1_000_000m);
        var manager = CreateHiredManager(buyerClub);

        var playerForSale = CreatePlayer(
            club: sellerClub,
            shirtNumber: 11,
            onTransferList: true,
            marketValue: new Money(200_000m, "EUR")
        );

        var existingInBuyer = CreatePlayer(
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
        var buyerClub = CreateClub("Buyer FC", transferBudget: 1_000_000m, currency: "EUR");
        var sellerClub = CreateClub("Seller FC", transferBudget: 1_000_000m, currency: "EUR");
        var manager = CreateHiredManager(buyerClub);

        var player = CreatePlayer(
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
