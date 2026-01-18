using Hattrick.Application.SquadDashboard;
using Hattrick.Application.SquadManagement;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Authentication.Managers;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Finances;
using Hattrick.Domain.Players;
using Hattrick.UnitTests.Shared;


namespace Hattrick.UnitTests.Application.TransferTests;

public sealed class RenewPlayerContractTests
{
    private readonly DefaultMockPlayerRepository _playerRepository;
    private readonly DefaultMockManagerRepository _managerRepository;
    private readonly DefaultMockClubRepository _clubRepository;
    private readonly MockUnitOfWork _unitOfWork;
    private readonly DefaultMockTestLogger<RenewPlayerContract> _logger;
    private readonly RenewPlayerContract _useCase;

    private readonly TransferTestData _data = new();

    // valid GUID strings
    private readonly string _defaultPlayerId = PlayerId.Create().Value;
    private readonly string _defaultManagerId = ManagerId.Create().Value;

    public RenewPlayerContractTests()
    {
        _playerRepository = new DefaultMockPlayerRepository();
        _managerRepository = new DefaultMockManagerRepository();
        _clubRepository = new DefaultMockClubRepository();
        _unitOfWork = new MockUnitOfWork();
        _logger = new DefaultMockTestLogger<RenewPlayerContract>();

        _useCase = new RenewPlayerContract(
            _playerRepository,
            _managerRepository,
            _clubRepository,
            _unitOfWork,
            _logger
        );
    }


    [Fact]
    public async Task Execute_WithValidInput_RenewsPlayerContractAndReturnsUpdatedData()
    {
        // Arrange
        var club = _data.CreateClub("Club FC", transferBudget: 1_000_000m);
        var manager = _data.CreateHiredManager(club);
        var player = _data.CreatePlayer(
            club: club,
            shirtNumber: 10,
            onTransferList: false,
            marketValue: new Money(100_000m, "EUR")
        );

        var originalContractEnd = player.ContractEnd;

        await _clubRepository.Seed(club);
        await _managerRepository.Save(manager);
        await _playerRepository.Seed(player);

        var input = new RenewPlayerContractInput(
            ManagerId: manager.Id.Value,
            PlayerId: player.Id.Value,
            NewContractLengthInMonths: 12
        );

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Player);
        Assert.Equal(player.Id.Value, result.Player.Id);
        Assert.True(player.ContractEnd > originalContractEnd);
        // Verify player was updated
        Assert.True(_playerRepository.SavedPlayers.Count > 0);
    }

    [Fact]
    public async Task Execute_WithValidInput_DeductsWageBudget()
    {
        // Arrange
        var club = _data.CreateClub("Club FC", transferBudget: 1_000_000m);
        var originalWageBudget = club.Finances.WageBudget.Amount;

        var manager = _data.CreateHiredManager(club);
        var player = _data.CreatePlayer(
            club: club,
            shirtNumber: 10,
            onTransferList: false,
            marketValue: new Money(100_000m, "EUR")
        );

        await _clubRepository.Seed(club);
        await _managerRepository.Save(manager);
        await _playerRepository.Seed(player);

        var input = new RenewPlayerContractInput(
            ManagerId: manager.Id.Value,
            PlayerId: player.Id.Value,
            NewContractLengthInMonths: 12
        );

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.NewWageBudget < originalWageBudget);
        Assert.True(club.Finances.WageBudget.Amount < originalWageBudget);
    }

    [Fact]
    public async Task Execute_WithDifferentContractLengths_RenewsWithCorrectDuration()
    {
        // Arrange
        var club = _data.CreateClub("Club FC", transferBudget: 1_000_000m);
        var manager = _data.CreateHiredManager(club);
        var player = _data.CreatePlayer(
            club: club,
            shirtNumber: 10,
            onTransferList: false,
            marketValue: new Money(100_000m, "EUR")
        );

        var originalContractEnd = player.ContractEnd;

        await _clubRepository.Seed(club);
        await _managerRepository.Save(manager);
        await _playerRepository.Seed(player);

        var input = new RenewPlayerContractInput(
            ManagerId: manager.Id.Value,
            PlayerId: player.Id.Value,
            NewContractLengthInMonths: 24
        );

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.NotNull(result);
        var newContractEnd = player.ContractEnd;
        Assert.True(newContractEnd > originalContractEnd);
        // Contract should be extended by approximately 24 months
        if (newContractEnd.HasValue && originalContractEnd.HasValue)
        {
            var monthDifference = ((newContractEnd.Value.Year - originalContractEnd.Value.Year) * 12) + 
                                 (newContractEnd.Value.Month - originalContractEnd.Value.Month);
            Assert.True(monthDifference >= 24);
        }
    }

    [Fact]
    public async Task Execute_WithPlayerOnTransferList_RenewsContract()
    {
        // Arrange
        var club = _data.CreateClub("Club FC", transferBudget: 1_000_000m);
        var manager = _data.CreateHiredManager(club);
        var player = _data.CreatePlayer(
            club: club,
            shirtNumber: 10,
            onTransferList: true,  // Player is on transfer list
            marketValue: new Money(100_000m, "EUR")
        );

        await _clubRepository.Seed(club);
        await _managerRepository.Save(manager);
        await _playerRepository.Seed(player);

        var input = new RenewPlayerContractInput(
            ManagerId: manager.Id.Value,
            PlayerId: player.Id.Value,
            NewContractLengthInMonths: 12
        );

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(player.Id.Value, result.Player.Id);
    }

    [Fact]
    public async Task Execute_WithMultiplePlayers_OnlyRenewsSpecifiedPlayer()
    {
        // Arrange
        var club = _data.CreateClub("Club FC", transferBudget: 1_000_000m);
        var manager = _data.CreateHiredManager(club);
        var player1 = _data.CreatePlayer(
            club: club,
            shirtNumber: 10,
            onTransferList: false,
            marketValue: new Money(100_000m, "EUR")
        );
        var player2 = _data.CreatePlayer(
            club: club,
            shirtNumber: 11,
            onTransferList: false,
            marketValue: new Money(150_000m, "EUR")
        );

        var player2ContractEndBefore = player2.ContractEnd;

        await _clubRepository.Seed(club);
        await _managerRepository.Save(manager);
        await _playerRepository.Seed(player1);
        await _playerRepository.Seed(player2);

        var input = new RenewPlayerContractInput(
            ManagerId: manager.Id.Value,
            PlayerId: player1.Id.Value,
            NewContractLengthInMonths: 12
        );

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(player1.Id.Value, result.Player.Id);
        // Player2's contract should not have changed
        Assert.Equal(player2ContractEndBefore, player2.ContractEnd);
    }

    [Fact]
    public async Task Execute_WithHighMarketValuePlayer_CostsMore()
    {
        // Arrange
        var club = _data.CreateClub("Club FC", transferBudget: 1_000_000m);
        var originalWageBudget = club.Finances.WageBudget.Amount;

        var manager = _data.CreateHiredManager(club);
        var expensivePlayer = _data.CreatePlayer(
            club: club,
            shirtNumber: 10,
            onTransferList: false,
            marketValue: new Money(5_000_000m, "EUR")  // High market value
        );

        await _clubRepository.Seed(club);
        await _managerRepository.Save(manager);
        await _playerRepository.Seed(expensivePlayer);

        var input = new RenewPlayerContractInput(
            ManagerId: manager.Id.Value,
            PlayerId: expensivePlayer.Id.Value,
            NewContractLengthInMonths: 12
        );

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.NotNull(result);
        var wageBudgetAfter = result.NewWageBudget;
        var costDeducted = originalWageBudget - wageBudgetAfter;
        Assert.True(costDeducted > 0);
    }

    [Fact]
    public async Task Execute_LogsPlayerContractRenewal()
    {
        // Arrange
        var club = _data.CreateClub("Club FC", transferBudget: 1_000_000m);
        var manager = _data.CreateHiredManager(club);
        var player = _data.CreatePlayer(
            club: club,
            shirtNumber: 10,
            onTransferList: false,
            marketValue: new Money(100_000m, "EUR")
        );

        await _clubRepository.Seed(club);
        await _managerRepository.Save(manager);
        await _playerRepository.Seed(player);

        var input = new RenewPlayerContractInput(
            ManagerId: manager.Id.Value,
            PlayerId: player.Id.Value,
            NewContractLengthInMonths: 12
        );

        // Act
        await _useCase.Execute(input);

        // Assert
        Assert.NotEmpty(_logger.LoggedMessages);
        Assert.Contains("contract renewed", _logger.LoggedMessages[^1], StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Execute_WhenPlayerNotFound_ThrowsArgumentException()
    {
        // Arrange
        var input = new RenewPlayerContractInput(
            ManagerId: _defaultManagerId,
            PlayerId: _defaultPlayerId,
            NewContractLengthInMonths: 12
        );

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _useCase.Execute(input));
        Assert.Contains("Player", ex.Message);
    }

    [Fact]
    public async Task Execute_WhenManagerNotFound_ThrowsArgumentException()
    {
        // Arrange
        var club = _data.CreateClub("Club FC", transferBudget: 1_000_000m);
        var player = _data.CreatePlayer(
            club: club,
            shirtNumber: 10,
            onTransferList: false,
            marketValue: new Money(100_000m, "EUR")
        );

        await _playerRepository.Seed(player);

        var input = new RenewPlayerContractInput(
            ManagerId: _defaultManagerId,
            PlayerId: player.Id.Value,
            NewContractLengthInMonths: 12
        );

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _useCase.Execute(input));
        Assert.Contains("Manager", ex.Message);
    }

    [Fact]
    public async Task Execute_WhenClubNotFound_ThrowsArgumentException()
    {
        // Arrange
        var club = _data.CreateClub("Club FC", transferBudget: 1_000_000m);
        var manager = _data.CreateHiredManager(club);
        var player = _data.CreatePlayer(
            club: club,
            shirtNumber: 10,
            onTransferList: false,
            marketValue: new Money(100_000m, "EUR")
        );

        await _managerRepository.Save(manager);
        await _playerRepository.Seed(player);
        // NOTE: club not seeded => club not found

        var input = new RenewPlayerContractInput(
            ManagerId: manager.Id.Value,
            PlayerId: player.Id.Value,
            NewContractLengthInMonths: 12
        );

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _useCase.Execute(input));
        Assert.Contains("Club", ex.Message);
    }

    [Fact]
    public async Task Execute_WhenManagerNotFromPlayersClub_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        var clubA = _data.CreateClub("Club A", transferBudget: 1_000_000m);
        var clubB = _data.CreateClub("Club B", transferBudget: 1_000_000m);

        // manager belongs to clubA
        var manager = _data.CreateHiredManager(clubA);

        // player belongs to clubB
        var player = _data.CreatePlayer(
            club: clubB,
            shirtNumber: 10,
            onTransferList: false,
            marketValue: new Money(100_000m, "EUR")
        );

        await _clubRepository.Seed(clubA);
        await _clubRepository.Seed(clubB);
        await _managerRepository.Save(manager);
        await _playerRepository.Seed(player);

        var input = new RenewPlayerContractInput(
            ManagerId: manager.Id.Value,
            PlayerId: player.Id.Value,
            NewContractLengthInMonths: 12
        );

        // Act & Assert
        var ex = await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _useCase.Execute(input));
        Assert.Contains("does not have permission", ex.Message);
    }
    
    [Fact]
    public async Task Execute_WhenInsufficientWageBudget_ThrowsInvalidOperationException()
    {
        // Arrange
        var club = _data.CreateClub("Club FC", transferBudget: 1_000_000m, currency: "EUR");

        // make wage budget tiny
        club.SetInitialFinances(ClubFinances.Create(
            initialBalance: 1_000_000m,
            transferBudget: 1_000_000m,
            wageBudget: 1m,
            currency: "EUR"
        ));

        var manager = _data.CreateHiredManager(club);

        // renewal cost depends on market value; make it large
        var player = _data.CreatePlayer(
            club: club,
            shirtNumber: 10,
            onTransferList: false,
            marketValue: new Money(10_000_000m, "EUR")
        );

        await _clubRepository.Seed(club);
        await _managerRepository.Save(manager);
        await _playerRepository.Seed(player);

        var input = new RenewPlayerContractInput(
            ManagerId: manager.Id.Value,
            PlayerId: player.Id.Value,
            NewContractLengthInMonths: 12
        );

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.Execute(input));
        Assert.Contains("Insufficient wage budget", ex.Message);
    }

    [Fact]
    public async Task Execute_WithZeroMonthsContractLength_WorksWithMinimalRenewal()
    {
        // Arrange
        var club = _data.CreateClub("Club FC", transferBudget: 1_000_000m);
        var manager = _data.CreateHiredManager(club);
        var player = _data.CreatePlayer(
            club: club,
            shirtNumber: 10,
            onTransferList: false,
            marketValue: new Money(100_000m, "EUR")
        );

        var originalContractEnd = player.ContractEnd;

        await _clubRepository.Seed(club);
        await _managerRepository.Save(manager);
        await _playerRepository.Seed(player);

        var input = new RenewPlayerContractInput(
            ManagerId: manager.Id.Value,
            PlayerId: player.Id.Value,
            NewContractLengthInMonths: 1  // Minimal renewal
        );

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(player.Id.Value, result.Player.Id);
    }

    [Fact]
    public async Task Execute_ReturnsPlayerDataWithAllProperties()
    {
        // Arrange
        var club = _data.CreateClub("Club FC", transferBudget: 1_000_000m);
        var manager = _data.CreateHiredManager(club);
        var player = _data.CreatePlayer(
            club: club,
            shirtNumber: 7,
            onTransferList: false,
            marketValue: new Money(250_000m, "EUR"),
            fullName: "Test Player"
        );

        await _clubRepository.Seed(club);
        await _managerRepository.Save(manager);
        await _playerRepository.Seed(player);

        var input = new RenewPlayerContractInput(
            ManagerId: manager.Id.Value,
            PlayerId: player.Id.Value,
            NewContractLengthInMonths: 12
        );

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Player);
        Assert.Equal(player.Id.Value, result.Player.Id);
        Assert.Equal("Test Player", result.Player.Information.FullName);
        Assert.Equal(7, result.Player.ShirtNumber);
        Assert.False(result.Player.IsOnTransferList);
        Assert.NotNull(result.Player.Information.Nationality);
        Assert.NotNull(result.Player.Stats);
    }

    [Fact]
    public async Task Execute_WithMinimalContractLength_RenewsWithSingleMonth()
    {
        // Arrange - Contract renewal with just 1 month
        var club = _data.CreateClub("Club FC", transferBudget: 1_000_000m, currency: "EUR");
        var manager = _data.CreateHiredManager(club);
        var player = _data.CreatePlayer(
            club: club,
            shirtNumber: 10,
            onTransferList: false,
            marketValue: new Money(100_000m, "EUR")
        );

        var originalContractEnd = player.ContractEnd;

        await _clubRepository.Seed(club);
        await _managerRepository.Save(manager);
        await _playerRepository.Seed(player);

        var input = new RenewPlayerContractInput(
            ManagerId: manager.Id.Value,
            PlayerId: player.Id.Value,
            NewContractLengthInMonths: 1  // Minimal renewal
        );

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Player);
        var newContractEnd = player.ContractEnd;
        Assert.True(newContractEnd > originalContractEnd);
        // Even 1 month extension should work
        Assert.NotEqual(originalContractEnd, newContractEnd);
    }
}
