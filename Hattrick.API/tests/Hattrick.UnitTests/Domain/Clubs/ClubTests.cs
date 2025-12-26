using System.Collections;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Finances;
using Hattrick.Domain.Matches;
using Hattrick.Domain.Players;
using Hattrick.Domain.World;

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


}