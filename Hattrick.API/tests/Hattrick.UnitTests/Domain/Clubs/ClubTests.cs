using System.Collections;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Matches;
using Hattrick.Domain.Players;
using Hattrick.Domain.World;

namespace Hattrick.UnitTests.Domain.Clubs;

public class ClubTests
{
    private sealed class TestClubSetupPolicy : IClubSetupPolicy
    {
        public ClubFinances GetInitialFinances(Tier tier) => ClubFinances.Create(0m, 0m);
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
    public void Create_WithValidData_ShouldCreateClub()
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

        // Assert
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

        // Optional: if you keep these on Club
        Assert.NotNull(club.Finances);
        Assert.Equal(0m, club.Finances.TransferBudget);
        Assert.Equal(0m, club.Finances.WageBudget);
        Assert.False(string.IsNullOrWhiteSpace(club.SeasonGoal));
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
    public void SetPlayerCount_WithNegativeValue_ShouldNotBeAllowed()
    {
        // Arrange
        Club club = CreateValidClub();

        // Act
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => club.SetPlayerCount(-5));

        // Assert
        Assert.Contains("Player Count cannot be less than zero.", ex.Message);
        Assert.True(club.PlayerCount >= 0);
    }


}