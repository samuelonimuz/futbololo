using Hattrick.Domain.Clubs;
using Hattrick.Domain.Seasons;

namespace Hattrick.UnitTests.Domain.World;

public class TableEntryTests
{
    [Fact]
    public void Create_WithClubIdOnly_SetsDefaultValues()
    {
        // Arrange
        var clubId = ClubId.Create();

        // Act
        var entry = TableEntry.Create(clubId);

        // Assert
        Assert.NotNull(entry);
        Assert.Equal(clubId, entry.ClubId);
        Assert.Equal(0, entry.Position);
        Assert.Equal(0, entry.Won);
        Assert.Equal(0, entry.Drawn);
        Assert.Equal(0, entry.Lost);
        Assert.Equal(0, entry.GoalsFor);
        Assert.Equal(0, entry.GoalsAgainst);
        Assert.Equal(0, entry.Points);
        Assert.Equal(0, entry.PlayedGames);
        Assert.Equal(0, entry.GoalDifference);
    }

    [Fact]
    public void Create_WithClubIdAndPosition_SetsPosition()
    {
        // Arrange
        var clubId = ClubId.Create();

        // Act
        var entry = TableEntry.Create(clubId, position: 5);

        // Assert
        Assert.Equal(5, entry.Position);
        Assert.Equal(0, entry.Won);
    }

    [Fact]
    public void Create_WithNullClubId_Throws()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            TableEntry.Create(null!));
    }

    [Fact]
    public void CreateFull_WithValidData_SetsAllProperties()
    {
        // Arrange
        var clubId = ClubId.Create().Value;

        // Act
        var entry = TableEntry.CreateFull(clubId, position: 2, won: 10, drawn: 3, lost: 2, goalsFor: 35, goalsAgainst: 15, points: 33);

        // Assert
        Assert.Equal(clubId, entry.ClubId.Value);
        Assert.Equal(2, entry.Position);
        Assert.Equal(10, entry.Won);
        Assert.Equal(3, entry.Drawn);
        Assert.Equal(2, entry.Lost);
        Assert.Equal(35, entry.GoalsFor);
        Assert.Equal(15, entry.GoalsAgainst);
        Assert.Equal(33, entry.Points);
    }

    [Fact]
    public void CreateFull_WithAllZeroValues_ShouldWork()
    {
        // Act
        ClubId cId = ClubId.Create();
        var entry = TableEntry.CreateFull(cId.Value, 0, 0, 0, 0, 0, 0, 0);

        // Assert
        Assert.Equal(0, entry.Won);
        Assert.Equal(0, entry.Points);
    }

    [Fact]
    public void CreateFull_WithNegativeWon_Throws()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            TableEntry.CreateFull(ClubId.Create().Value, 1, won: -1, drawn: 0, lost: 0, goalsFor: 0, goalsAgainst: 0, points: 0));
    }

    [Fact]
    public void CreateFull_WithNegativeDrawn_Throws()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            TableEntry.CreateFull("club-1", 1, won: 0, drawn: -1, lost: 0, goalsFor: 0, goalsAgainst: 0, points: 0));
    }

    [Fact]
    public void CreateFull_WithNegativeLost_Throws()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            TableEntry.CreateFull("club-1", 1, won: 0, drawn: 0, lost: -1, goalsFor: 0, goalsAgainst: 0, points: 0));
    }

    [Fact]
    public void CreateFull_WithNegativeGoalsFor_Throws()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            TableEntry.CreateFull("club-1", 1, won: 0, drawn: 0, lost: 0, goalsFor: -1, goalsAgainst: 0, points: 0));
    }

    [Fact]
    public void CreateFull_WithNegativeGoalsAgainst_Throws()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            TableEntry.CreateFull("club-1", 1, won: 0, drawn: 0, lost: 0, goalsFor: 0, goalsAgainst: -1, points: 0));
    }

    [Fact]
    public void CreateFull_WithNegativePoints_Throws()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            TableEntry.CreateFull("club-1", 1, won: 0, drawn: 0, lost: 0, goalsFor: 0, goalsAgainst: 0, points: -1));
    }

    [Fact]
    public void RecordMatch_Win_UpdatesStatsCorrectly()
    {
        // Arrange
        var entry = TableEntry.Create(ClubId.Create());

        // Act
        entry.RecordMatch(goalsFor: 3, goalsAgainst: 1);

        // Assert
        Assert.Equal(1, entry.Won);
        Assert.Equal(0, entry.Drawn);
        Assert.Equal(0, entry.Lost);
        Assert.Equal(3, entry.GoalsFor);
        Assert.Equal(1, entry.GoalsAgainst);
        Assert.Equal(3, entry.Points);
    }

    [Fact]
    public void RecordMatch_Draw_UpdatesStatsCorrectly()
    {
        // Arrange
        var entry = TableEntry.Create(ClubId.Create());

        // Act
        entry.RecordMatch(goalsFor: 2, goalsAgainst: 2);

        // Assert
        Assert.Equal(0, entry.Won);
        Assert.Equal(1, entry.Drawn);
        Assert.Equal(0, entry.Lost);
        Assert.Equal(2, entry.GoalsFor);
        Assert.Equal(2, entry.GoalsAgainst);
        Assert.Equal(1, entry.Points);
    }

    [Fact]
    public void RecordMatch_Loss_UpdatesStatsCorrectly()
    {
        // Arrange
        var entry = TableEntry.Create(ClubId.Create());

        // Act
        entry.RecordMatch(goalsFor: 0, goalsAgainst: 2);

        // Assert
        Assert.Equal(0, entry.Won);
        Assert.Equal(0, entry.Drawn);
        Assert.Equal(1, entry.Lost);
        Assert.Equal(0, entry.GoalsFor);
        Assert.Equal(2, entry.GoalsAgainst);
        Assert.Equal(0, entry.Points);
    }

    [Fact]
    public void RecordMatch_MultipleMatches_CumulatesStats()
    {
        // Arrange
        var entry = TableEntry.Create(ClubId.Create());

        // Act
        entry.RecordMatch(2, 1); // Win
        entry.RecordMatch(1, 1); // Draw
        entry.RecordMatch(0, 3); // Loss

        // Assert
        Assert.Equal(1, entry.Won);
        Assert.Equal(1, entry.Drawn);
        Assert.Equal(1, entry.Lost);
        Assert.Equal(3, entry.GoalsFor);
        Assert.Equal(5, entry.GoalsAgainst);
        Assert.Equal(4, entry.Points);
    }

    [Fact]
    public void RecordMatch_ZeroZeroGoals_CountsAsDrawn()
    {
        // Arrange
        var entry = TableEntry.Create(ClubId.Create());

        // Act
        entry.RecordMatch(0, 0);

        // Assert
        Assert.Equal(0, entry.Won);
        Assert.Equal(1, entry.Drawn);
        Assert.Equal(0, entry.Lost);
        Assert.Equal(1, entry.Points);
    }

    [Fact]
    public void RecordMatch_NegativeGoalsFor_Throws()
    {
        // Arrange
        var entry = TableEntry.Create(ClubId.Create());

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            entry.RecordMatch(goalsFor: -1, goalsAgainst: 0));
    }

    [Fact]
    public void RecordMatch_NegativeGoalsAgainst_Throws()
    {
        // Arrange
        var entry = TableEntry.Create(ClubId.Create());

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            entry.RecordMatch(goalsFor: 0, goalsAgainst: -1));
    }

    [Fact]
    public void UpdatePosition_WithValidPosition_SetsPosition()
    {
        // Arrange
        var entry = TableEntry.Create(ClubId.Create());

        // Act
        entry.UpdatePosition(3);

        // Assert
        Assert.Equal(3, entry.Position);
    }

    [Fact]
    public void UpdatePosition_WithNegativePosition_Throws()
    {
        // Arrange
        var entry = TableEntry.Create(ClubId.Create());

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            entry.UpdatePosition(-1));
    }

    [Fact]
    public void UpdatePosition_MultipleUpdates_LastValuePersists()
    {
        // Arrange
        var entry = TableEntry.Create(ClubId.Create());

        // Act
        entry.UpdatePosition(10);
        entry.UpdatePosition(5);
        entry.UpdatePosition(2);

        // Assert
        Assert.Equal(2, entry.Position);
    }

    [Fact]
    public void UpdatePosition_WithZero_ShouldWork()
    {
        // Arrange
        var entry = TableEntry.Create(ClubId.Create());

        // Act
        entry.UpdatePosition(0);

        // Assert
        Assert.Equal(0, entry.Position);
    }

    [Fact]
    public void PlayedGames_ReflectsWonDrawnLostSum()
    {
        // Arrange
        var entry = TableEntry.CreateFull(ClubId.Create().Value, 1, won: 5, drawn: 3, lost: 2, goalsFor: 20, goalsAgainst: 10, points: 18);

        // Act & Assert
        Assert.Equal(10, entry.PlayedGames); // 5 + 3 + 2
    }

    [Fact]
    public void GoalDifference_CalculatesCorrectly()
    {
        // Arrange
        var entry = TableEntry.CreateFull(ClubId.Create().Value, 1, won: 0, drawn: 0, lost: 0, goalsFor: 25, goalsAgainst: 10, points: 0);

        // Act & Assert
        Assert.Equal(15, entry.GoalDifference); // 25 - 10
    }

    [Fact]
    public void GoalDifference_WithMoreGoalsAgainst_IsNegative()
    {
        // Arrange
        var entry = TableEntry.CreateFull(ClubId.Create().Value, 1, won: 0, drawn: 0, lost: 0, goalsFor: 5, goalsAgainst: 15, points: 0);

        // Act & Assert
        Assert.Equal(-10, entry.GoalDifference); // 5 - 15
    }

    [Fact]
    public void GoalDifference_WithEqualGoals_IsZero()
    {
        // Arrange
        var entry = TableEntry.CreateFull(ClubId.Create().Value, 1, won: 0, drawn: 0, lost: 0, goalsFor: 10, goalsAgainst: 10, points: 0);

        // Act & Assert
        Assert.Equal(0, entry.GoalDifference);
    }

    [Fact]
    public void TypicalSeason_FullStats_CalculatesCorrectly()
    {
        // Arrange & Act - Simulate a full season: 20 games, 12 wins, 4 draws, 4 losses
        var entry = TableEntry.CreateFull(ClubId.Create().Value, position: 3, won: 12, drawn: 4, lost: 4, goalsFor: 42, goalsAgainst: 18, points: 40);

        // Assert
        Assert.Equal(20, entry.PlayedGames);
        Assert.Equal(24, entry.GoalDifference);
        Assert.Equal(3, entry.Position);
        Assert.Equal(40, entry.Points); // 12*3 + 4*1
    }

    [Fact]
    public void RecordMatch_LargeScores_ShouldWork()
    {
        // Arrange
        var entry = TableEntry.Create(ClubId.Create());

        // Act
        entry.RecordMatch(goalsFor: 10, goalsAgainst: 2);

        // Assert
        Assert.Equal(1, entry.Won);
        Assert.Equal(10, entry.GoalsFor);
        Assert.Equal(2, entry.GoalsAgainst);
        Assert.Equal(8, entry.GoalDifference);
    }

    [Fact]
    public void Create_WithNegativePosition_Throws()
    {
        // Arrange
        var clubId = ClubId.Create();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            TableEntry.Create(clubId, position: -5));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(5)]
    [InlineData(10)]
    [InlineData(20)]
    public void Create_WithValidPositions_ShouldWork(int position)
    {
        // Arrange
        var clubId = ClubId.Create();

        // Act
        var entry = TableEntry.Create(clubId, position: position);

        // Assert
        Assert.Equal(position, entry.Position);
    }

    [Fact]
    public void CreateFull_WithHighStats_ShouldWork()
    {
        // Arrange & Act
        var entry = TableEntry.CreateFull(ClubId.Create().Value, 1, won: 30, drawn: 2, lost: 2, goalsFor: 100, goalsAgainst: 20, points: 92);

        // Assert
        Assert.Equal(30, entry.Won);
        Assert.Equal(100, entry.GoalsFor);
        Assert.Equal(80, entry.GoalDifference);
    }

    [Fact]
    public void RecordMatch_ThreeWins_CalculatesPointsCorrectly()
    {
        // Arrange
        var entry = TableEntry.Create(ClubId.Create());

        // Act
        entry.RecordMatch(1, 0);
        entry.RecordMatch(2, 0);
        entry.RecordMatch(1, 0);

        // Assert
        Assert.Equal(3, entry.Won);
        Assert.Equal(9, entry.Points); // 3 wins * 3 points
    }

    [Fact]
    public void RecordMatch_ThreeDraws_CalculatesPointsCorrectly()
    {
        // Arrange
        var entry = TableEntry.Create(ClubId.Create());

        // Act
        entry.RecordMatch(1, 1);
        entry.RecordMatch(0, 0);
        entry.RecordMatch(2, 2);

        // Assert
        Assert.Equal(3, entry.Drawn);
        Assert.Equal(3, entry.Points); // 3 draws * 1 point
    }
}