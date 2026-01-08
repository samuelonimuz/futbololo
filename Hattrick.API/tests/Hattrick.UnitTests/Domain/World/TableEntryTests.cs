using Hattrick.Domain.Clubs;
using Hattrick.Domain.World;

namespace Hattrick.UnitTests.Domain.World;

public class TableEntryTests
{
    [Fact]
    public void Create_ValidTableEntry_SetsProperties()
    {
        // Arrange
        var clubId = ClubId.Create();

        // Act
        var tableEntry = TableEntry.Create(clubId);

        // Assert
        Assert.NotNull(tableEntry);
        Assert.Equal(clubId, tableEntry.ClubId);
        Assert.Equal(0, tableEntry.Position);
        Assert.Equal(0, tableEntry.Won);
        Assert.Equal(0, tableEntry.Drawn);
        Assert.Equal(0, tableEntry.Lost);
        Assert.Equal(0, tableEntry.GoalsFor);
        Assert.Equal(0, tableEntry.GoalsAgainst);
        Assert.Equal(0, tableEntry.Points);
        Assert.Equal(0, tableEntry.PlayedGames);
        Assert.Equal(0, tableEntry.GoalDifference);
    }
    [Fact]
    public void RecordMatch_Win_UpdatesStatisticsCorrectly()
    {
        // Arrange
        var clubId = ClubId.Create();
        var tableEntry = TableEntry.Create(clubId);

        // Act
        tableEntry.RecordMatch(3, 1);

        // Assert
        Assert.Equal(1, tableEntry.Won);
        Assert.Equal(0, tableEntry.Drawn);
        Assert.Equal(0, tableEntry.Lost);
        Assert.Equal(3, tableEntry.GoalsFor);
        Assert.Equal(1, tableEntry.GoalsAgainst);
        Assert.Equal(3, tableEntry.Points);
        Assert.Equal(1, tableEntry.PlayedGames);
        Assert.Equal(2, tableEntry.GoalDifference);
    }
    [Fact]
    public void RecordMatch_Draw_UpdatesStatisticsCorrectly()
    {
        // Arrange
        var clubId = ClubId.Create();
        var tableEntry = TableEntry.Create(clubId);

        // Act
        tableEntry.RecordMatch(2, 2);

        // Assert
        Assert.Equal(0, tableEntry.Won);
        Assert.Equal(1, tableEntry.Drawn);
        Assert.Equal(0, tableEntry.Lost);
        Assert.Equal(2, tableEntry.GoalsFor);
        Assert.Equal(2, tableEntry.GoalsAgainst);
        Assert.Equal(1, tableEntry.Points);
        Assert.Equal(1, tableEntry.PlayedGames);
        Assert.Equal(0, tableEntry.GoalDifference);
    }
    [Fact]
    public void RecordMatch_Loss_UpdatesStatisticsCorrectly()
    {
        // Arrange
        var clubId = ClubId.Create();
        var tableEntry = TableEntry.Create(clubId);

        // Act
        tableEntry.RecordMatch(0, 2);

        // Assert
        Assert.Equal(0, tableEntry.Won);
        Assert.Equal(0, tableEntry.Drawn);
        Assert.Equal(1, tableEntry.Lost);
        Assert.Equal(0, tableEntry.GoalsFor);
        Assert.Equal(2, tableEntry.GoalsAgainst);
        Assert.Equal(0, tableEntry.Points);
        Assert.Equal(1, tableEntry.PlayedGames);
        Assert.Equal(-2, tableEntry.GoalDifference);
    }
    [Fact]
    public void UpdatePosition_SetsPositionCorrectly()
    {
        // Arrange
        var clubId = ClubId.Create();
        var tableEntry = TableEntry.Create(clubId);

        // Act
        tableEntry.UpdatePosition(5);

        // Assert
        Assert.Equal(5, tableEntry.Position);
    }
    [Fact]
    public void MultipleMatches_UpdatesStatisticsCorrectly()
    {
        // Arrange
        var clubId = ClubId.Create();
        var tableEntry = TableEntry.Create(clubId);

        // Act
        tableEntry.RecordMatch(2, 1); // Win
        tableEntry.RecordMatch(1, 1); // Draw
        tableEntry.RecordMatch(0, 3); // Loss

        // Assert
        Assert.Equal(1, tableEntry.Won);
        Assert.Equal(1, tableEntry.Drawn);
        Assert.Equal(1, tableEntry.Lost);
        Assert.Equal(3, tableEntry.GoalsFor);
        Assert.Equal(5, tableEntry.GoalsAgainst);
        Assert.Equal(4, tableEntry.Points);
        Assert.Equal(3, tableEntry.PlayedGames);
        Assert.Equal(-2, tableEntry.GoalDifference);
    }
    [Fact]
    public void RecordMatch_NegativeGoals_ThrowsArgumentException()
    {
        // Arrange
        var clubId = ClubId.Create();
        var tableEntry = TableEntry.Create(clubId);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => tableEntry.RecordMatch(-1, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => tableEntry.RecordMatch(2, -1));
    }
    [Fact]
    public void Create_NullClubId_ThrowsArgumentNullException()
    {
        // Arrange
        ClubId clubId = null!;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => TableEntry.Create(clubId));
    }
    [Fact]
    public void RecordMatch_ZeroGoals_UpdatesStatisticsCorrectly()
    {
        // Arrange
        var clubId = ClubId.Create();
        var tableEntry = TableEntry.Create(clubId);

        // Act
        tableEntry.RecordMatch(0, 0);

        // Assert
        Assert.Equal(0, tableEntry.Won);
        Assert.Equal(1, tableEntry.Drawn);
        Assert.Equal(0, tableEntry.Lost);
        Assert.Equal(0, tableEntry.GoalsFor);
        Assert.Equal(0, tableEntry.GoalsAgainst);
        Assert.Equal(1, tableEntry.Points);
        Assert.Equal(1, tableEntry.PlayedGames);
        Assert.Equal(0, tableEntry.GoalDifference);
    }
    [Fact]
    public void RecordMatch_NegativeGoalsFor_ThrowsException_ForCorrectParameter()
    {
        // Arrange
        var tableEntry = TableEntry.Create(ClubId.Create());

        // Act & Assert
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => tableEntry.RecordMatch(-1, 0));
        Assert.Equal("goalsFor", exception.ParamName);
    }

    [Fact]
    public void RecordMatch_NegativeGoalsAgainst_ThrowsException_ForCorrectParameter()
    {
        // Arrange
        var tableEntry = TableEntry.Create(ClubId.Create());

        // Act & Assert
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => tableEntry.RecordMatch(0, -1));
        Assert.Equal("goalsAgainst", exception.ParamName);
    }
    [Fact]
    public void UpdatePosition_MultipleUpdates_LastUpdatePersists()
    {
        // Arrange
        var tableEntry = TableEntry.Create(ClubId.Create());

        // Act
        tableEntry.UpdatePosition(10); // Initially 10th
        tableEntry.UpdatePosition(4);  // Climbed to 4th

        // Assert
        Assert.Equal(4, tableEntry.Position);
    }
    [Fact]
    public void RecordMatch_BothNegative_ThrowsForFirstArgument()
    {
        // Arrange
        var tableEntry = TableEntry.Create(ClubId.Create());

        // Act & Assert
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => tableEntry.RecordMatch(-1, -1));
        // Ensures validation order is deterministic (GoalsFor is checked before GoalsAgainst)
        Assert.Equal("goalsFor", exception.ParamName);
    }
    [Fact]
    public void UpdatePosition_NegativeValue_ThrowsArgumentOutOfRangeException()
    {
        var tableEntry = TableEntry.Create(ClubId.Create());
        Assert.Throws<ArgumentOutOfRangeException>(() => tableEntry.UpdatePosition(-1));
    }

    [Fact]
    public void Create_WithStringClubId_SetsProperties()
    {
        // Arrange
        string clubId = ClubId.Create().Value;

        // Act
        var tableEntry = TableEntry.Create(clubId, position: 2, won: 1, drawn: 1, lost: 0, goalsFor: 5, goalsAgainst: 3, points: 4);

        // Assert
        Assert.Equal(clubId, tableEntry.ClubId.Value);
        Assert.Equal(2, tableEntry.Position);
        Assert.Equal(1, tableEntry.Won);
        Assert.Equal(1, tableEntry.Drawn);
        Assert.Equal(0, tableEntry.Lost);
        Assert.Equal(5, tableEntry.GoalsFor);
        Assert.Equal(3, tableEntry.GoalsAgainst);
        Assert.Equal(4, tableEntry.Points);
        Assert.Equal(2, tableEntry.GoalDifference);
        Assert.Equal(2, tableEntry.PlayedGames);
    }

    [Fact]
    public void Create_WithNullStringClubId_ThrowsArgumentNullException()
    {
        // Arrange
        string? clubId = null;

        // Act & Assert
        var ex = Assert.Throws<ArgumentNullException>(() => TableEntry.Create(clubId!));
        Assert.Equal("clubId", ex.ParamName);
    }
}