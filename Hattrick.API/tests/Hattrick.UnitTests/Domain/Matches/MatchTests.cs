using Hattrick.Domain.Clubs;
using Hattrick.Domain.Matches;
using Hattrick.Domain.Matches.MatchEvents;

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

    [Fact]
    public void UpdateAfterPlayed_WithValidScore_ShouldUpdateMatch()
    {
        // Arrange
        var match = Match.Create(ClubId.Create(), ClubId.Create(), 1);

        // Act
        match.UpdateAfterPlayed(2, 1);

        // Assert
        Assert.True(match.IsPlayed);
        Assert.Equal(2, match.HomeGoals);
        Assert.Equal(1, match.AwayGoals);
    }

    [Fact]
    public void UpdateAfterPlayed_WithZeroScore_ShouldWork()
    {
        // Arrange
        var match = Match.Create(ClubId.Create(), ClubId.Create(), 1);

        // Act
        match.UpdateAfterPlayed(0, 0);

        // Assert
        Assert.True(match.IsPlayed);
        Assert.Equal(0, match.HomeGoals);
        Assert.Equal(0, match.AwayGoals);
    }

    [Fact]
    public void UpdateAfterPlayed_HighScore_ShouldWork()
    {
        // Arrange
        var match = Match.Create(ClubId.Create(), ClubId.Create(), 1);

        // Act
        match.UpdateAfterPlayed(5, 3);

        // Assert
        Assert.True(match.IsPlayed);
        Assert.Equal(5, match.HomeGoals);
        Assert.Equal(3, match.AwayGoals);
    }

    [Fact]
    public void MatchId_Create_WithValidId_ReturnsMatchId()
    {
        // Arrange
        string testId = MatchId.Create().Value;

        // Act
        var matchId = MatchId.Create(testId);

        // Assert
        Assert.NotNull(matchId);
        Assert.Equal(testId, matchId.Value);
    }

    [Fact]
    public void MatchId_Create_WithoutParameters_GeneratesNewId()
    {
        // Act
        var matchId = MatchId.Create();

        // Assert
        Assert.NotNull(matchId);
        Assert.NotEqual("", matchId.Value);
    }

    [Fact]
    public void MatchId_MultipleCreates_GenerateDifferentIds()
    {
        // Act
        var matchId1 = MatchId.Create();
        var matchId2 = MatchId.Create();

        // Assert
        Assert.NotEqual(matchId1.Value, matchId2.Value);
    }

    // ===== MATCH EVENTS TESTS =====

    [Fact]
    public void GoalEvent_Create_WithValidData_SetsProperties()
    {
        // Arrange
        var matchId = MatchId.Create();
        var minute = 45;
        var scorer = "John Doe";
        var team = "Home Team";

        // Act
        var goalEvent = GoalEvent.Create(matchId, minute, scorer, team);

        // Assert
        Assert.NotNull(goalEvent);
        Assert.Equal(matchId, goalEvent.MatchId);
        Assert.Equal(minute, goalEvent.Minute);
        Assert.Equal(scorer, goalEvent.Scorer);
        Assert.Equal(team, goalEvent.ScoringTeam);
        Assert.Equal(EventType.Goal, goalEvent.EventType);
    }

    [Fact]
    public void GoalEvent_Create_WithNullScorer_Throws()
    {
        // Arrange
        var matchId = MatchId.Create();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            GoalEvent.Create(matchId, 45, null!, "Team"));
    }

    [Fact]
    public void GoalEvent_Create_WithNullTeam_Throws()
    {
        // Arrange
        var matchId = MatchId.Create();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            GoalEvent.Create(matchId, 45, "Player", null!));
    }

    [Fact]
    public void GoalEvent_WithMinuteLessThanZero_Throws()
    {
        // Arrange
        var matchId = MatchId.Create();

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() =>
            GoalEvent.Create(matchId, -1, "Player", "Team"));
        
        Assert.Contains("Minute must be between 0 and 120", ex.Message);
    }

    [Fact]
    public void GoalEvent_WithMinuteGreaterThan120_Throws()
    {
        // Arrange
        var matchId = MatchId.Create();

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() =>
            GoalEvent.Create(matchId, 121, "Player", "Team"));
        
        Assert.Contains("Minute must be between 0 and 120", ex.Message);
    }

    [Fact]
    public void GoalEvent_WithEmptyScorer_Throws()
    {
        // Arrange
        var matchId = MatchId.Create();

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() =>
            GoalEvent.Create(matchId, 45, "", "Team"));
        
        Assert.Contains("Scorer is required", ex.Message);
    }

    [Fact]
    public void GoalEvent_WithEmptyTeam_Throws()
    {
        // Arrange
        var matchId = MatchId.Create();

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() =>
            GoalEvent.Create(matchId, 45, "Player", ""));
        
        Assert.Contains("ScoringTeam is required", ex.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(45)]
    [InlineData(90)]
    [InlineData(120)]
    public void GoalEvent_WithValidMinutes_ShouldSucceed(int minute)
    {
        // Arrange
        var matchId = MatchId.Create();

        // Act
        var goalEvent = GoalEvent.Create(matchId, minute, "Player", "Team");

        // Assert
        Assert.Equal(minute, goalEvent.Minute);
    }

    [Fact]
    public void StartMatchEvent_Create_WithValidData_SetsProperties()
    {
        // Arrange
        var matchId = MatchId.Create();
        var homeTeam = "Home Team";
        var awayTeam = "Away Team";

        // Act
        var startEvent = StartMatchEvent.Create(matchId, 0, homeTeam, awayTeam);

        // Assert
        Assert.NotNull(startEvent);
        Assert.Equal(matchId, startEvent.MatchId);
        Assert.Equal(0, startEvent.Minute);
        Assert.Equal(homeTeam, startEvent.TeamHome);
        Assert.Equal(awayTeam, startEvent.TeamAway);
        Assert.Equal(EventType.StartMatch, startEvent.EventType);
    }

    [Fact]
    public void EndMatchEvent_Create_WithValidData_SetsProperties()
    {
        // Arrange
        var matchId = MatchId.Create();
        int homeScore = 2;
        int awayScore = 1;
        double homePossession = 55.5;
        double awayPossession = 44.5;

        // Act
        var endEvent = EndMatchEvent.Create(matchId, 90, homeScore, awayScore, homePossession, awayPossession);

        // Assert
        Assert.NotNull(endEvent);
        Assert.Equal(matchId, endEvent.MatchId);
        Assert.Equal(90, endEvent.Minute);
        Assert.Equal(homeScore, endEvent.HomeScore);
        Assert.Equal(awayScore, endEvent.AwayScore);
        Assert.Equal(homePossession, endEvent.BallPossessionHome);
        Assert.Equal(awayPossession, endEvent.BallPossessionAway);
        Assert.Equal(EventType.EndMatch, endEvent.EventType);
    }

    [Fact]
    public void MinuteEvent_Create_WithValidData_SetsProperties()
    {
        // Arrange
        var matchId = MatchId.Create();
        int minute = 45;

        // Act
        var minuteEvent = MinuteEvent.Create(matchId, minute);

        // Assert
        Assert.NotNull(minuteEvent);
        Assert.Equal(matchId, minuteEvent.MatchId);
        Assert.Equal(minute, minuteEvent.Minute);
        Assert.Equal(EventType.Minute, minuteEvent.EventType);
    }

    [Fact]
    public void YellowCardEvent_Create_WithValidData_SetsProperties()
    {
        // Arrange
        var matchId = MatchId.Create();
        var player = "John Doe";
        var team = "Home Team";
        int minute = 30;

        // Act
        var cardEvent = YellowCardEvent.Create(matchId, minute, player, team);

        // Assert
        Assert.NotNull(cardEvent);
        Assert.Equal(matchId, cardEvent.MatchId);
        Assert.Equal(minute, cardEvent.Minute);
        Assert.Equal(player, cardEvent.Player);
        Assert.Equal(team, cardEvent.Team);
        Assert.Equal(EventType.YellowCard, cardEvent.EventType);
    }

    [Fact]
    public void EventType_ToDisplayName_ReturnsCorrectNames()
    {
        // Act & Assert
        Assert.Equal("Goal", EventType.Goal.ToDisplayName());
        Assert.Equal("Minute", EventType.Minute.ToDisplayName());
        Assert.Equal("StartMatch", EventType.StartMatch.ToDisplayName());
        Assert.Equal("YellowCard", EventType.YellowCard.ToDisplayName());
        Assert.Equal("EndMatch", EventType.EndMatch.ToDisplayName());
    }

    [Fact]
    public void EventType_ToDisplayName_WithInvalidValue_ReturnsUnknown()
    {
        // Arrange
        var invalidEventType = (EventType)999;

        // Act
        var result = invalidEventType.ToDisplayName();

        // Assert
        Assert.Equal("Unknown", result);
    }

    [Fact]
    public void MatchReportId_Create_GeneratesNewId()
    {
        // Act
        var reportId = MatchReportId.Create();

        // Assert
        Assert.NotNull(reportId);
        Assert.NotEqual("", reportId.Value);
    }

    [Fact]
    public void MatchReportId_MultipleCreates_GenerateDifferentIds()
    {
        // Act
        var reportId1 = MatchReportId.Create();
        var reportId2 = MatchReportId.Create();

        // Assert
        Assert.NotEqual(reportId1.Value, reportId2.Value);
    }
}