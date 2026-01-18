using System.Collections;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Finances;
using Hattrick.Domain.Leagues;
using Hattrick.Domain.Matches;
using Hattrick.Domain.Players;

namespace Hattrick.UnitTests.Domain.Clubs;


public class ClubTests
{
    private sealed class TestClubSetupPolicy : IClubSetupPolicy
    {
        public ClubFinances GetInitialFinances(Tier tier)
            => ClubFinances.Create(initialBalance: 0m, transferBudget: 0m, wageBudget: 0m, currency: "EUR");

        public string GetSeasonGoal(Tier tier) => "Stay up";
    }

    private static readonly IClubSetupPolicy SetupPolicy = new TestClubSetupPolicy();

    private static Club CreateValidClub()
    {
        return Club.Create(
            name: "Valid Club",
            shieldUrl: "url",
            leagueId: LeagueId.Create(),
            tier: Tier.A,
            tShirtColor: "Red",
            stadiumName: "Stadium",
            isBackgroundClub: false,
            setupPolicy: SetupPolicy
        );
    }

    [Fact]
    public void Create_WithValidData_ShouldCreateClub_AndSeedFinances_AndAddInitialTransaction()
    {
        // Arrange
        string name = "FC Hattrick";
        string shieldUrl = "http://example.com/shield.png";
        LeagueId leagueId = LeagueId.Create();
        Tier tier = Tier.A;
        string tShirtColor = "Red";
        string stadiumName = "Hattrick Arena";
        bool isBackgroundClub = false;

        // Act
        Club club = Club.Create(
            name: name,
            shieldUrl: shieldUrl,
            leagueId: leagueId,
            tier: tier,
            tShirtColor: tShirtColor,
            stadiumName: stadiumName,
            isBackgroundClub: isBackgroundClub,
            setupPolicy: SetupPolicy
        );

        // Assert - basics
        Assert.NotNull(club);
        Assert.Equal(name, club.Name);
        Assert.Equal(shieldUrl, club.ShieldUrl);
        Assert.Equal(leagueId, club.LeagueId);
        Assert.Equal(tier, club.Tier);
        Assert.Equal(tShirtColor, club.tShirtColor);
        Assert.Equal(stadiumName, club.StadiumName);
        Assert.Equal(isBackgroundClub, club.IsBackgroundClub);
        Assert.Null(club.CurrentLineup);
        Assert.Equal(0, club.PlayerCount);
        Assert.False(string.IsNullOrWhiteSpace(club.SeasonGoal));

        // Assert - finances (Money)
        Assert.NotNull(club.Finances);
        Assert.Equal(0m, club.Finances.Balance.Amount);
        Assert.Equal(0m, club.Finances.TransferBudget.Amount);
        Assert.Equal(0m, club.Finances.WageBudget.Amount);
        Assert.Equal("EUR", club.Finances.Balance.Currency);
        Assert.Equal("EUR", club.Finances.TransferBudget.Currency);
        Assert.Equal("EUR", club.Finances.WageBudget.Currency);

        // Assert - initial transaction exists
        Assert.NotNull(club.Transactions);
        Assert.NotEmpty(club.Transactions);

        var initTx = club.Transactions.Single(tx => tx.Category == FinanceCategory.InitialBalance);
        Assert.Equal(0m, initTx.Amount.Amount);
        Assert.Equal("EUR", initTx.Amount.Currency);
        Assert.Equal("Initial club balance", initTx.Description);
        Assert.True(initTx.OccurredAtUtc <= DateTime.UtcNow);
    }

    [Fact]
    public void Create_WithEmptyName_ShouldThrowArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            Club.Create(
                name: " ",
                shieldUrl: "url",
                leagueId: LeagueId.Create(),
                tier: Tier.B,
                tShirtColor: "Blue",
                stadiumName: "Stadium",
                isBackgroundClub: false,
                setupPolicy: SetupPolicy
            ));

        Assert.Contains("Club name cannot be empty or have white space.", ex.Message);
    }

    [Fact]
    public void Create_WithEmptyShieldUrl_ShouldThrowArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            Club.Create(
                name: "Club",
                shieldUrl: "",
                leagueId: LeagueId.Create(),
                tier: Tier.B,
                tShirtColor: "Blue",
                stadiumName: "Stadium",
                isBackgroundClub: false,
                setupPolicy: SetupPolicy
            ));

        Assert.Contains("Shield URL cannot be empty or have white space.", ex.Message);
    }

    [Fact]
    public void Create_WithEmptyStadiumName_ShouldThrowArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            Club.Create(
                name: "Club",
                shieldUrl: "url",
                leagueId: LeagueId.Create(),
                tier: Tier.C,
                tShirtColor: "Red",
                stadiumName: " ",
                isBackgroundClub: false,
                setupPolicy: SetupPolicy
            ));

        Assert.Contains("Stadium name cannot be empty or have white space.", ex.Message);
    }

    [Fact]
    public void Create_WithEmptyTShirtColor_ShouldThrowArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            Club.Create(
                name: "Club",
                shieldUrl: "url",
                leagueId: LeagueId.Create(),
                tier: Tier.C,
                tShirtColor: "",
                stadiumName: "Stadium",
                isBackgroundClub: false,
                setupPolicy: SetupPolicy
            ));

        Assert.Contains("T-Shirt color cannot be empty or have white space.", ex.Message);
    }

    [Fact]
    public void Create_WithNullLeagueId_ShouldThrowArgumentNullException()
    {
        var ex = Assert.Throws<ArgumentNullException>(() =>
            Club.Create(
                name: "Club",
                shieldUrl: "url",
                leagueId: null!,
                tier: Tier.B,
                tShirtColor: "Blue",
                stadiumName: "Stadium",
                isBackgroundClub: false,
                setupPolicy: SetupPolicy
            ));

        Assert.Contains("LeagueId cannot be null.", ex.Message);
    }

    [Fact]
    public void Create_WithNullSetupPolicy_ShouldThrowArgumentNullException()
    {
        var ex = Assert.Throws<ArgumentNullException>(() =>
            Club.Create(
                name: "Club",
                shieldUrl: "url",
                leagueId: LeagueId.Create(),
                tier: Tier.B,
                tShirtColor: "Blue",
                stadiumName: "Stadium",
                isBackgroundClub: false,
                setupPolicy: null!
            ));

        Assert.Contains("setupPolicy", ex.Message);
    }

    [Fact]
    public void Create_WithInvalidTier_ShouldThrowArgumentOutOfRangeException()
    {
        Tier invalidTier = (Tier)999;

        var ex = Assert.Throws<ArgumentOutOfRangeException>(() =>
            Club.Create(
                name: "Club",
                shieldUrl: "url",
                leagueId: LeagueId.Create(),
                tier: invalidTier,
                tShirtColor: "Blue",
                stadiumName: "Stadium",
                isBackgroundClub: false,
                setupPolicy: SetupPolicy
            ));

        Assert.Contains("Invalid tier value.", ex.Message);
    }

    [Fact]
    public void SetPlayerCount_WithNegativeValue_ShouldThrow_AndNotChangeCount()
    {
        // Arrange
        Club club = CreateValidClub();
        var original = club.PlayerCount;

        // Act
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => club.SetPlayerCount(-5));

        // Assert
        Assert.Contains("Player Count cannot be less than zero.", ex.Message);
        Assert.Equal(original, club.PlayerCount);
    }

    [Fact]
    public void SpendTransfer_WhenNotEnoughBudget_ShouldThrow()
    {
        // Arrange
        var club = CreateValidClub();
        var now = DateTime.UtcNow;

        // Act + Assert (budget is 0)
        Assert.Throws<InvalidOperationException>(() =>
            club.SpendTransfer(now, new Money(1_000m, "EUR"), "Test transfer"));
    }

    [Fact]
    public void ReceiveIncome_ShouldIncreaseBalance_AndAddTransaction()
    {
        // Arrange
        var club = CreateValidClub();
        var now = DateTime.UtcNow;

        // Act
        club.ReceiveIncome(now, FinanceCategory.PrizeMoney, new Money(500m, "EUR"), "Cup bonus");

        // Assert
        Assert.Equal(500m, club.Finances.Balance.Amount);
        Assert.Contains(club.Transactions, t =>
            t.Category == FinanceCategory.PrizeMoney &&
            t.Amount.Amount == 500m &&
            t.Description == "Cup bonus");
    }

    [Fact]
    public void ReceiveIncome_WithNegativeAmount_ShouldThrow()
    {
        // Arrange
        var club = CreateValidClub();
        var now = DateTime.UtcNow;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            club.ReceiveIncome(now, FinanceCategory.PrizeMoney, new Money(-100m, "EUR"), "Invalid"));
    }

    [Fact]
    public void ReceiveIncome_WithZeroAmount_ShouldThrow()
    {
        // Arrange
        var club = CreateValidClub();
        var now = DateTime.UtcNow;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            club.ReceiveIncome(now, FinanceCategory.PrizeMoney, new Money(0m, "EUR"), "Zero amount"));
    }

    [Fact]
    public void ReceiveIncome_WithReferenceId_ShouldAddTransactionWithReferenceId()
    {
        // Arrange
        var club = CreateValidClub();
        var now = DateTime.UtcNow;
        var referenceId = "REF-123";

        // Act
        club.ReceiveIncome(now, FinanceCategory.MatchIncome, new Money(1000m, "EUR"), "Ticket sales", referenceId);

        // Assert
        Assert.Contains(club.Transactions, t =>
            t.Category == FinanceCategory.MatchIncome &&
            t.ReferenceId == referenceId);
    }

    [Fact]
    public void SetPlayerCount_WithValidValue_ShouldUpdateCount()
    {
        // Arrange
        var club = CreateValidClub();

        // Act
        club.SetPlayerCount(25);

        // Assert
        Assert.Equal(25, club.PlayerCount);
    }

    [Fact]
    public void SetPlayerCount_WithZero_ShouldWork()
    {
        // Arrange
        var club = CreateValidClub();

        // Act
        club.SetPlayerCount(0);

        // Assert
        Assert.Equal(0, club.PlayerCount);
    }

    [Fact]
    public void SetInitialFinances_WithValidFinances_ShouldSetFinances()
    {
        // Arrange
        var club = CreateValidClub();
        var newFinances = ClubFinances.Create(10000m, 5000m, 3000m, "EUR");

        // Act
        club.SetInitialFinances(newFinances);

        // Assert
        Assert.Equal(10000m, club.Finances.Balance.Amount);
        Assert.Equal(5000m, club.Finances.TransferBudget.Amount);
        Assert.Equal(3000m, club.Finances.WageBudget.Amount);
    }

    [Fact]
    public void SetInitialFinances_WithNull_ShouldThrow()
    {
        // Arrange
        var club = CreateValidClub();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => club.SetInitialFinances(null!));
    }

    [Fact]
    public void SpendWage_WithSufficientBudget_ShouldDecreaseBalanceAndBudget()
    {
        // Arrange
        var club = CreateValidClub();
        club.SetInitialFinances(ClubFinances.Create(10000m, 5000m, 3000m, "EUR"));
        var now = DateTime.UtcNow;

        // Act
        var transaction = club.SpendWage(now, new Money(500m, "EUR"), "Player wage");

        // Assert
        Assert.Equal(9500m, club.Finances.Balance.Amount);
        Assert.Equal(2500m, club.Finances.WageBudget.Amount);
        Assert.NotNull(transaction);
        Assert.Equal(FinanceCategory.ContractRenewal, transaction.Category);
        Assert.Equal(-500m, transaction.Amount.Amount);
    }

    [Fact]
    public void SpendWage_WithReferenceId_ShouldAddTransactionWithReferenceId()
    {
        // Arrange
        var club = CreateValidClub();
        club.SetInitialFinances(ClubFinances.Create(10000m, 5000m, 3000m, "EUR"));
        var now = DateTime.UtcNow;
        var referenceId = "PLAYER-123";

        // Act
        club.SpendWage(now, new Money(500m, "EUR"), "Player wage", referenceId);

        // Assert
        Assert.Contains(club.Transactions, t =>
            t.Category == FinanceCategory.ContractRenewal &&
            t.ReferenceId == referenceId);
    }

    [Fact]
    public void SpendTransfer_WithSufficientBudget_ShouldDecreaseTransferBudget()
    {
        // Arrange
        var club = CreateValidClub();
        club.SetInitialFinances(ClubFinances.Create(10000m, 5000m, 3000m, "EUR"));
        var now = DateTime.UtcNow;

        // Act
        var transaction = club.SpendTransfer(now, new Money(2000m, "EUR"), "Buy player");

        // Assert
        Assert.Equal(3000m, club.Finances.TransferBudget.Amount);
        Assert.NotNull(transaction);
        Assert.Equal(FinanceCategory.PlayerPurchase, transaction.Category);
        Assert.Equal(-2000m, transaction.Amount.Amount);
    }

    [Fact]
    public void SpendTransfer_WithNegativeAmount_ShouldThrow()
    {
        // Arrange
        var club = CreateValidClub();
        club.SetInitialFinances(ClubFinances.Create(10000m, 5000m, 3000m, "EUR"));
        var now = DateTime.UtcNow;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            club.SpendTransfer(now, new Money(-100m, "EUR"), "Invalid"));
    }

    [Fact]
    public void SpendTransfer_WithZeroAmount_ShouldThrow()
    {
        // Arrange
        var club = CreateValidClub();
        club.SetInitialFinances(ClubFinances.Create(10000m, 5000m, 3000m, "EUR"));
        var now = DateTime.UtcNow;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            club.SpendTransfer(now, new Money(0m, "EUR"), "Zero amount"));
    }

    [Fact]
    public void SpendTransfer_WithReferenceId_ShouldAddTransactionWithReferenceId()
    {
        // Arrange
        var club = CreateValidClub();
        club.SetInitialFinances(ClubFinances.Create(10000m, 5000m, 3000m, "EUR"));
        var now = DateTime.UtcNow;
        var referenceId = "TRANSFER-456";

        // Act
        club.SpendTransfer(now, new Money(1000m, "EUR"), "Buy player", referenceId);

        // Assert
        Assert.Contains(club.Transactions, t =>
            t.Category == FinanceCategory.PlayerPurchase &&
            t.ReferenceId == referenceId);
    }

    [Fact]
    public void ReceiveTransferIncome_WithValidAmount_ShouldIncreaseTransferBudget()
    {
        // Arrange
        var club = CreateValidClub();
        club.SetInitialFinances(ClubFinances.Create(10000m, 5000m, 3000m, "EUR"));
        var now = DateTime.UtcNow;

        // Act
        var transaction = club.ReceiveTransferIncome(now, new Money(3000m, "EUR"), "Sell player");

        // Assert
        Assert.Equal(8000m, club.Finances.TransferBudget.Amount);
        Assert.NotNull(transaction);
        Assert.Equal(FinanceCategory.PlayerSale, transaction.Category);
        Assert.Equal(3000m, transaction.Amount.Amount);
    }

    [Fact]
    public void ReceiveTransferIncome_WithNegativeAmount_ShouldThrow()
    {
        // Arrange
        var club = CreateValidClub();
        var now = DateTime.UtcNow;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            club.ReceiveTransferIncome(now, new Money(-500m, "EUR"), "Invalid"));
    }

    [Fact]
    public void ReceiveTransferIncome_WithZeroAmount_ShouldThrow()
    {
        // Arrange
        var club = CreateValidClub();
        var now = DateTime.UtcNow;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            club.ReceiveTransferIncome(now, new Money(0m, "EUR"), "Zero"));
    }

    [Fact]
    public void ReceiveTransferIncome_WithReferenceId_ShouldAddTransactionWithReferenceId()
    {
        // Arrange
        var club = CreateValidClub();
        club.SetInitialFinances(ClubFinances.Create(10000m, 5000m, 3000m, "EUR"));
        var now = DateTime.UtcNow;
        var referenceId = "SALE-789";

        // Act
        club.ReceiveTransferIncome(now, new Money(2000m, "EUR"), "Sell player", referenceId);

        // Assert
        Assert.Contains(club.Transactions, t =>
            t.Category == FinanceCategory.PlayerSale &&
            t.ReferenceId == referenceId);
    }

    [Fact]
    public void AssignLineup_ShouldSetCurrentLineup()
    {
        // Arrange
        var club = CreateValidClub();
        var players = new List<LineupPlayer>
        {
            LineupPlayer.Create("Player1", PlayerPosition.GK, 1, PlayerStats.Create(50, 50, 50, 50, 50, 50, 80, 50)),
            LineupPlayer.Create("Player2", PlayerPosition.LB, 2, PlayerStats.Create(50, 60, 50, 50, 50, 50, 50, 50)),
            LineupPlayer.Create("Player3", PlayerPosition.CB, 3, PlayerStats.Create(50, 70, 50, 50, 50, 50, 50, 50)),
            LineupPlayer.Create("Player4", PlayerPosition.CB, 4, PlayerStats.Create(50, 70, 50, 50, 50, 50, 50, 50)),
            LineupPlayer.Create("Player5", PlayerPosition.RB, 5, PlayerStats.Create(50, 60, 50, 50, 50, 50, 50, 50)),
            LineupPlayer.Create("Player6", PlayerPosition.CM, 6, PlayerStats.Create(60, 50, 60, 60, 50, 50, 50, 50)),
            LineupPlayer.Create("Player7", PlayerPosition.CM, 7, PlayerStats.Create(60, 50, 60, 60, 50, 50, 50, 50)),
            LineupPlayer.Create("Player8", PlayerPosition.CAM, 8, PlayerStats.Create(70, 40, 70, 70, 50, 50, 50, 50)),
            LineupPlayer.Create("Player9", PlayerPosition.LW, 9, PlayerStats.Create(80, 30, 60, 80, 80, 50, 50, 50)),
            LineupPlayer.Create("Player10", PlayerPosition.RW, 10, PlayerStats.Create(80, 30, 60, 80, 80, 50, 50, 50)),
            LineupPlayer.Create("Player11", PlayerPosition.ST, 11, PlayerStats.Create(90, 20, 50, 70, 70, 50, 50, 50))
        };
        var lineup = Lineup.Create("Test Lineup", "https://example.com/logo.png", players);

        // Act
        club.AssignLineup(lineup);

        // Assert
        Assert.NotNull(club.CurrentLineup);
        Assert.Equal("Test Lineup", club.CurrentLineup.Name);
        Assert.Equal(11, club.CurrentLineup.StartingLineup.Count);
    }

    [Fact]
    public void Create_WithCustomClubId_ShouldUseProvidedId()
    {
        // Arrange
        var customId = ClubId.Create();

        // Act
        var club = Club.Create(
            name: "Custom ID Club",
            shieldUrl: "url",
            leagueId: LeagueId.Create(),
            tier: Tier.B,
            tShirtColor: "Green",
            stadiumName: "Stadium",
            isBackgroundClub: false,
            setupPolicy: SetupPolicy,
            clubId: customId
        );

        // Assert
        Assert.Equal(customId.Value, club.Id.Value);
    }

    [Fact]
    public void Create_WithLineup_ShouldSetCurrentLineup()
    {
        // Arrange
        var players = new List<LineupPlayer>
        {
            LineupPlayer.Create("GK", PlayerPosition.GK, 1, PlayerStats.Create(50, 50, 50, 50, 50, 50, 80, 50)),
            LineupPlayer.Create("LB", PlayerPosition.LB, 2, PlayerStats.Create(50, 60, 50, 50, 50, 50, 50, 50)),
            LineupPlayer.Create("CB1", PlayerPosition.CB, 3, PlayerStats.Create(50, 70, 50, 50, 50, 50, 50, 50)),
            LineupPlayer.Create("CB2", PlayerPosition.CB, 4, PlayerStats.Create(50, 70, 50, 50, 50, 50, 50, 50)),
            LineupPlayer.Create("RB", PlayerPosition.RB, 5, PlayerStats.Create(50, 60, 50, 50, 50, 50, 50, 50)),
            LineupPlayer.Create("CM1", PlayerPosition.CM, 6, PlayerStats.Create(60, 50, 60, 60, 50, 50, 50, 50)),
            LineupPlayer.Create("CM2", PlayerPosition.CM, 7, PlayerStats.Create(60, 50, 60, 60, 50, 50, 50, 50)),
            LineupPlayer.Create("CAM", PlayerPosition.CAM, 8, PlayerStats.Create(70, 40, 70, 70, 50, 50, 50, 50)),
            LineupPlayer.Create("LW", PlayerPosition.LW, 9, PlayerStats.Create(80, 30, 60, 80, 80, 50, 50, 50)),
            LineupPlayer.Create("RW", PlayerPosition.RW, 10, PlayerStats.Create(80, 30, 60, 80, 80, 50, 50, 50)),
            LineupPlayer.Create("ST", PlayerPosition.ST, 11, PlayerStats.Create(90, 20, 50, 70, 70, 50, 50, 50))
        };
        var lineup = Lineup.Create("Starting XI", "https://example.com/logo.png", players);

        // Act
        var club = Club.Create(
            name: "Club with Lineup",
            shieldUrl: "url",
            leagueId: LeagueId.Create(),
            tier: Tier.A,
            tShirtColor: "Red",
            stadiumName: "Stadium",
            isBackgroundClub: false,
            setupPolicy: SetupPolicy,
            currentLineup: lineup
        );

        // Assert
        Assert.NotNull(club.CurrentLineup);
        Assert.Equal("Starting XI", club.CurrentLineup.Name);
    }

    [Fact]
    public void CreateForMatch_WithValidData_ShouldCreateClub()
    {
        // Arrange
        var clubId = ClubId.Create();
        var leagueId = LeagueId.Create();
        var finances = ClubFinances.Create(5000m, 2000m, 1000m, "EUR");
        var players = new List<LineupPlayer>
        {
            LineupPlayer.Create("GK", PlayerPosition.GK, 1, PlayerStats.Create(50, 50, 50, 50, 50, 50, 80, 50)),
            LineupPlayer.Create("LB", PlayerPosition.LB, 2, PlayerStats.Create(50, 60, 50, 50, 50, 50, 50, 50)),
            LineupPlayer.Create("CB1", PlayerPosition.CB, 3, PlayerStats.Create(50, 70, 50, 50, 50, 50, 50, 50)),
            LineupPlayer.Create("CB2", PlayerPosition.CB, 4, PlayerStats.Create(50, 70, 50, 50, 50, 50, 50, 50)),
            LineupPlayer.Create("RB", PlayerPosition.RB, 5, PlayerStats.Create(50, 60, 50, 50, 50, 50, 50, 50)),
            LineupPlayer.Create("CM1", PlayerPosition.CM, 6, PlayerStats.Create(60, 50, 60, 60, 50, 50, 50, 50)),
            LineupPlayer.Create("CM2", PlayerPosition.CM, 7, PlayerStats.Create(60, 50, 60, 60, 50, 50, 50, 50)),
            LineupPlayer.Create("CAM", PlayerPosition.CAM, 8, PlayerStats.Create(70, 40, 70, 70, 50, 50, 50, 50)),
            LineupPlayer.Create("LW", PlayerPosition.LW, 9, PlayerStats.Create(80, 30, 60, 80, 80, 50, 50, 50)),
            LineupPlayer.Create("RW", PlayerPosition.RW, 10, PlayerStats.Create(80, 30, 60, 80, 80, 50, 50, 50)),
            LineupPlayer.Create("ST", PlayerPosition.ST, 11, PlayerStats.Create(90, 20, 50, 70, 70, 50, 50, 50))
        };
        var lineup = Lineup.Create("Match Lineup", "https://example.com/logo.png", players);

        // Act
        var club = Club.CreateForMatch(
            name: "Match Club",
            shieldUrl: "https://example.com/shield.png",
            leagueId: leagueId,
            tier: Tier.S,
            tShirtColor: "Yellow",
            stadiumName: "Match Stadium",
            isBackgroundClub: true,
            currentLineup: lineup,
            clubId: clubId,
            finances: finances,
            seasonGoal: "Win the league"
        );

        // Assert
        Assert.NotNull(club);
        Assert.Equal("Match Club", club.Name);
        Assert.Equal(clubId, club.Id);
        Assert.Equal(5000m, club.Finances.Balance.Amount);
        Assert.Equal("Win the league", club.SeasonGoal);
        Assert.NotNull(club.CurrentLineup);
        Assert.True(club.IsBackgroundClub);
        Assert.Equal(Tier.S, club.Tier);
    }

    [Fact]
    public void CreateForMatch_WithEmptyName_ShouldThrow()
    {
        // Arrange
        var clubId = ClubId.Create();
        var finances = ClubFinances.Create(1000m, 500m, 300m, "EUR");

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            Club.CreateForMatch(
                name: "",
                shieldUrl: "url",
                leagueId: LeagueId.Create(),
                tier: Tier.A,
                tShirtColor: "Red",
                stadiumName: "Stadium",
                isBackgroundClub: false,
                currentLineup: null,
                clubId: clubId,
                finances: finances,
                seasonGoal: "Stay up"
            ));
    }

    [Fact]
    public void ClubId_Create_WithValidId_ReturnsClubId()
    {
        // Arrange
        string testId = ClubId.Create().Value;

        // Act
        var clubId = ClubId.Create(testId);

        // Assert
        Assert.NotNull(clubId);
        Assert.Equal(testId, clubId.Value);
    }

    [Fact]
    public void ClubId_Create_WithoutParameters_GeneratesNewId()
    {
        // Act
        var clubId = ClubId.Create();

        // Assert
        Assert.NotNull(clubId);
        Assert.NotEqual("", clubId.Value);
    }

    [Fact]
    public void ClubId_MultipleCreates_GenerateDifferentIds()
    {
        // Act
        var clubId1 = ClubId.Create();
        var clubId2 = ClubId.Create();

        // Assert
        Assert.NotEqual(clubId1.Value, clubId2.Value);
    }

    [Fact]
    public void Transactions_ShouldBeReadOnly()
    {
        // Arrange
        var club = CreateValidClub();

        // Assert
        Assert.IsAssignableFrom<IReadOnlyList<FinanceTransaction>>(club.Transactions);
    }

    [Fact]
    public void Create_WithBackgroundClubTrue_ShouldSetIsBackgroundClubTrue()
    {
        // Act
        var club = Club.Create(
            name: "Background Club",
            shieldUrl: "url",
            leagueId: LeagueId.Create(),
            tier: Tier.D,
            tShirtColor: "Gray",
            stadiumName: "Stadium",
            isBackgroundClub: true,
            setupPolicy: SetupPolicy
        );

        // Assert
        Assert.True(club.IsBackgroundClub);
    }

    [Theory]
    [InlineData(Tier.SS)]
    [InlineData(Tier.S)]
    [InlineData(Tier.A)]
    [InlineData(Tier.B)]
    [InlineData(Tier.C)]
    [InlineData(Tier.D)]
    public void Create_WithAllValidTiers_ShouldSucceed(Tier tier)
    {
        // Act
        var club = Club.Create(
            name: $"Club {tier}",
            shieldUrl: "url",
            leagueId: LeagueId.Create(),
            tier: tier,
            tShirtColor: "Red",
            stadiumName: "Stadium",
            isBackgroundClub: false,
            setupPolicy: SetupPolicy
        );

        // Assert
        Assert.Equal(tier, club.Tier);
    }
}