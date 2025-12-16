using System.Reflection;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Matches;
using Hattrick.Domain.World;

namespace Hattrick.UnitTests.Domain.World;

public class SeasonTests
{
    private readonly LeagueId _leagueId = LeagueId.Create();
    private readonly List<MatchId> _fixtures = new() { MatchId.Create() };

    // --- Happy Path ---

    [Fact]
    public void Create_ValidSeason_SetsProperties()
    {
        // Arrange
        int startYear = 2024;

        // Act
        var season = Season.Create(_leagueId, startYear, _fixtures);

        // Assert
        Assert.NotNull(season.Id);
        Assert.Equal(_leagueId, season.LeagueId);
        Assert.Equal(startYear, season.StartYear);
        Assert.Equal(2025, season.EndYear);
        Assert.Single(season.Fixtures);
        Assert.Empty(season.TableEntries); // Currently empty by default
    }

    [Fact]
    public void AssignFixtures_AddsToExistingList()
    {
        // Arrange
        var season = Season.Create(_leagueId, 2024, new List<MatchId>());
        var newFixtures = new[] { MatchId.Create(), MatchId.Create() };

        // Act
        season.AssignFixtures(newFixtures);

        // Assert
        Assert.Equal(2, season.Fixtures.Count);
    }

    // --- Validation Logic ---

    [Fact]
    public void Create_NullLeagueId_ThrowsArgumentNullException()
    {
        var ex = Assert.Throws<ArgumentNullException>(() => 
            Season.Create(null!, 2024, _fixtures));
        
        Assert.Equal("LeagueId", ex.ParamName);
    }

    [Fact]
    public void Create_NullFixtures_ThrowsArgumentNullException()
    {
        var ex = Assert.Throws<ArgumentNullException>(() => 
            Season.Create(_leagueId, 2024, null!));
        
        Assert.Equal("Fixtures", ex.ParamName);
    }

    [Theory]
    [InlineData(1899)]
    [InlineData(3001)]
    public void Create_InvalidStartYear_ThrowsArgumentOutOfRangeException(int year)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => 
            Season.Create(_leagueId, year, _fixtures));
        
        Assert.Equal("StartYear", ex.ParamName);
    }

    // --- Logic Flaws & Missing Features (These will FAIL currently) ---

    [Fact] 
    public void MissingLogic_RegisterClub_ShouldAddTableEntry()
    {
        // Arrange
        var season = Season.Create(_leagueId, 2024, _fixtures);
        var clubId = ClubId.Create();

        // Act
        season.RegisterClub(clubId); 

        // Assert
        Assert.Single(season.TableEntries);
        Assert.Contains(season.TableEntries, x => x.ClubId == clubId);
        
    }

    [Fact] // FAIL: ProcessMatchResult throws because TableEntries is empty and cannot be populated
    public void ProcessMatchResult_ValidClubs_UpdatesStats()
    {
        // Arrange
        var season = Season.Create(_leagueId, 2024, _fixtures);
        var homeClub = ClubId.Create();
        var awayClub = ClubId.Create();

        // FORCED SETUP: Using Reflection to inject data because public API is missing
        var tableList = (List<TableEntry>)season.GetType()
            .GetProperty("TableEntries")!
            .GetValue(season)!;
        
        // We have to use reflection to create TableEntry too since constructor is private
        var ctor = typeof(TableEntry).GetConstructor(BindingFlags.NonPublic | BindingFlags.Instance, null, new[] { typeof(ClubId) }, null);
        var homeEntry = (TableEntry)ctor!.Invoke(new object[] { homeClub });
        var awayEntry = (TableEntry)ctor!.Invoke(new object[] { awayClub });
        
        tableList.Add(homeEntry);
        tableList.Add(awayEntry);

        // Act
        // Home wins 3-0
        season.ProcessMatchResult(homeClub, awayClub, 3, 0);

        // Assert
        var winner = season.TableEntries.First(x => x.ClubId == homeClub);
        Assert.Equal(3, winner.Points);
        Assert.Equal(3, winner.GoalsFor);
    }

    [Fact] 
    public void ProcessMatchResult_UpdatesPositions_BasedOnRank()
    {
        // Arrange
        var season = Season.Create(_leagueId, 2024, _fixtures);
        var club1 = ClubId.Create(); // Will win
        var club2 = ClubId.Create(); // Will lose

        // Reflection Setup
        var tableList = (List<TableEntry>)season.GetType().GetProperty("TableEntries")!.GetValue(season)!;
        var ctor = typeof(TableEntry).GetConstructor(BindingFlags.NonPublic | BindingFlags.Instance, null, new[] { typeof(ClubId) }, null);
        tableList.Add((TableEntry)ctor!.Invoke(new object[] { club1 }));
        tableList.Add((TableEntry)ctor!.Invoke(new object[] { club2 }));

        // Act
        season.ProcessMatchResult(club1, club2, 5, 0);

        // Assert
        var leader = season.TableEntries.First(x => x.ClubId == club1);
        var loser = season.TableEntries.First(x => x.ClubId == club2);

        Assert.Equal(1, leader.Position); 
        Assert.Equal(2, loser.Position);  
    }
}