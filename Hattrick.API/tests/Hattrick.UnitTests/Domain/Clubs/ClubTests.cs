using System.Collections;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Matches;
using Hattrick.Domain.Players;
using Hattrick.Domain.World;

namespace Hattrick.UnitTests.Domain.Clubs;

public class ClubTests
{
    private static Club CreateValidClub()
    {
        return Club.Create(
            "Valid Club",
            "url",
            Country.Create("Belgium", "BE"),
            LeagueId.Create(),
            Tier.A,
            "Red",
            "Stadium",
            false
        );
    }

    
    [Fact]
    public void Create_WithValidData_ShouldCreateClub()
    {
        // Arrange
        string name = "FC Hattrick";
        string shieldUrl = "http://example.com/shield.png";
        Country country = Country.Create("Belgium", "BE");
        LeagueId leagueId = LeagueId.Create();
        Tier tier = Tier.A;
        string tShirtColor = "Red";
        string stadiumName = "Hattrick Arena";
        bool isBackgroundClub = false;

        // Act
        Club club = Club.Create(
            name,
            shieldUrl,
            country,
            leagueId,
            tier,
            tShirtColor,
            stadiumName,
            isBackgroundClub
        );

        // Assert
        Assert.NotNull(club);
        Assert.Equal(name, club.Name);
        Assert.Equal(shieldUrl, club.ShieldUrl);
        Assert.Equal(country, club.Country);
        Assert.Equal(leagueId, club.LeagueId);
        Assert.Equal(tier, club.Tier);
        Assert.Equal(tShirtColor, club.tShirtColor);
        Assert.Equal(stadiumName, club.StadiumName);
        Assert.Equal(isBackgroundClub, club.IsBackgroundClub);
        Assert.Null(club.CurrentLineup);
        Assert.Equal(0, club.PlayerCount);
    }
    
    [Fact]
    public void Create_WithEmptyName_ShouldThrowArgumentException()
    {
        // Act & Assert
        Exception ex = Assert.Throws<ArgumentException>(() =>
            Club.Create(
                " ",
                "url",
                Country.Create("Belgium", "BE"),
                LeagueId.Create(),
                Tier.B,
                "Blue",
                "Stadium",
                false
            ));

        Assert.Contains("Club name cannot be empty or have white space.", ex.Message);
    }

    [Fact]
    public void Create_WithEmptyShieldUrl_ShouldThrowArgumentException()
    {
        // Act & Assert
        Exception ex = Assert.Throws<ArgumentException>(() =>
            Club.Create(
                "Club",
                "",
                Country.Create("Belgium", "BE"),
                LeagueId.Create(),
                Tier.B,
                "Blue",
                "Stadium",
                false
            ));

        Assert.Contains("Shield URL cannot be empty or have white space.", ex.Message);
    }

    [Fact]
    public void Create_WithEmptyStadiumName_ShouldThrowArgumentException()
    {
        // Act & Assert
        Exception ex = Assert.Throws<ArgumentException>(() =>
            Club.Create(
                "Club",
                "url",
                Country.Create("Belgium", "BE"),
                LeagueId.Create(),
                Tier.C,
                "Red",
                " ",
                false
            ));

        Assert.Contains("Stadium name cannot be empty or have white space.", ex.Message);
    }

    [Fact]
    public void Create_WithEmptyTShirtColor_ShouldThrowArgumentException()
    {
        // Act & Assert
        Exception ex = Assert.Throws<ArgumentException>(() =>
            Club.Create(
                "Club",
                "url",
                Country.Create("Belgium", "BE"),
                LeagueId.Create(),
                Tier.C,
                "",
                "Stadium",
                false
            ));

        Assert.Contains("T-Shirt color cannot be empty or have white space.", ex.Message);
    }

    [Fact]
    public void Create_WithNullCountry_ShouldThrowArgumentNullException()
    {
        // Act & Assert
        Exception ex = Assert.Throws<ArgumentNullException>(() =>
            Club.Create(
                "Club",
                "url",
                null!,
                LeagueId.Create(),
                Tier.B,
                "Blue",
                "Stadium",
                false
            ));

        Assert.Contains("Country cannot be null.", ex.Message);
    }

    [Fact]
    public void Create_WithNullLeagueId_ShouldThrowArgumentNullException()
    {
        // Act & Assert
        Exception ex = Assert.Throws<ArgumentNullException>(() =>
            Club.Create(
                "Club",
                "url",
                Country.Create("Belgium", "BE"),
                null!,
                Tier.B,
                "Blue",
                "Stadium",
                false
            ));

        Assert.Contains("LeagueId cannot be null.", ex.Message);
    }

    [Fact]
    public void Create_WithInvalidTier_ShouldThrowArgumentOutOfRangeException()
    {
        // Arrange
        Tier invalidTier = (Tier)999;

        // Act & Assert
        Exception ex = Assert.Throws<ArgumentOutOfRangeException>(() =>
            Club.Create(
                "Club",
                "url",
                Country.Create("Belgium", "BE"),
                LeagueId.Create(),
                invalidTier,
                "Blue",
                "Stadium",
                false
            ));

        Assert.Contains("Invalid tier value.", ex.Message);
    }

    [Fact]
    public void SetPlayerCount_WithNegativeValue_ShouldNotBeAllowed()
    {
        // Arrange
        Club club = CreateValidClub();

        // Act
        Exception ex = Assert.Throws<ArgumentOutOfRangeException>(() => 
            club.SetPlayerCount(-5)
        );
        
        
        // Assert
        Assert.Contains("Player Count cannot be less than zero.", ex.Message);
        Assert.True(club.PlayerCount >= 0);
    }


}