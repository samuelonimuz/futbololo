using Hattrick.Application.SquadDashboard;
using Hattrick.Domain.Authentication;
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
}
