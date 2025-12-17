using Hattrick.Domain.Clubs;
using Hattrick.Domain.Matches;

namespace Hattrick.UnitTests.Domain.Matches;

public class MatchTests
{
    [Fact]
    public void Create_ValidMatch_SetsPropertiesAndDefaults()
    {
        // Arrange
        ClubId homeClubId = ClubId.Create(Guid.NewGuid().ToString());
        ClubId awayClubId = ClubId.Create(Guid.NewGuid().ToString());
        int  roundNumber = 1;

        // Act
        Match match = Match.Create(homeClubId, awayClubId, roundNumber);

        // Assert
        Assert.NotNull(match.Id);
        Assert.Equal(homeClubId, match.HomeClubId);
        Assert.Equal(awayClubId, match.AwayClubId);
        Assert.Equal(roundNumber, match.RoundNumber);

        Assert.False(match.IsPlayed);
        Assert.Equal(0, match.HomeGoals);
        Assert.Equal(0, match.AwayGoals);
    }

    [Fact]
    public void Create_RoundNumberZero_Throws()
    {
        // Arrange
        ClubId homeClubId = ClubId.Create(Guid.NewGuid().ToString());
        ClubId awayClubId = ClubId.Create(Guid.NewGuid().ToString());
    
        // Act + Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Match.Create(homeClubId, awayClubId, 0));
    }
    
    [Fact]
    public void Create_RoundNumberNegative_Throws()
    {
        // Arrange
        ClubId homeClubId = ClubId.Create(Guid.NewGuid().ToString());
        ClubId awayClubId = ClubId.Create(Guid.NewGuid().ToString());
    
        // Act + Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Match.Create(homeClubId, awayClubId, -5));
    }
    
    [Fact]
    public void Create_SameHomeAndAway_Throws()
    {
        // Arrange
        ClubId clubId = ClubId.Create(Guid.NewGuid().ToString());
        int roundNumber = 1;
    
        // Act + Assert
        Assert.Throws<ArgumentException>(() =>
            Match.Create(clubId, clubId, roundNumber));
    }
    
    [Fact]
    public void Create_NullHomeClubId_Throws()
    {
        // Arrange
        ClubId homeClubId = null!;
        ClubId awayClubId = ClubId.Create(Guid.NewGuid().ToString());
    
        // Act + Assert
        Assert.Throws<ArgumentNullException>(() =>
            Match.Create(homeClubId, awayClubId, 1));
    }
    
    [Fact]
    public void Create_NullAwayClubId_Throws()
    {
        // Arrange
        ClubId homeClubId = ClubId.Create(Guid.NewGuid().ToString());
        ClubId awayClubId = null!;
    
        // Act + Assert
        Assert.Throws<ArgumentNullException>(() =>
            Match.Create(homeClubId, awayClubId, 1));
    }
}