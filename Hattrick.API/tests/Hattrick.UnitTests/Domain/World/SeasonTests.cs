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
    public void RegisterClubs_ShouldAddTableEntrys()
    {
        // Arrange
        var season = Season.Create(_leagueId, 2024, _fixtures);
        var clubId = ClubId.Create();
        var clubIdA = ClubId.Create();
        var clubIdB = ClubId.Create();
        var clubIdC = ClubId.Create();
        season.RegisterClubs(new[] { clubIdA,  clubIdB, clubIdC}); // Initial registration

        // Act

        // Assert
        Assert.Multiple(() => 
        {
            Assert.Contains(season.TableEntries, x => x.ClubId == clubIdA);
            Assert.Contains(season.TableEntries, x => x.ClubId == clubIdB);
            Assert.Contains(season.TableEntries, x => x.ClubId == clubIdC);
        });
    }

    [Fact] // FAIL: ProcessMatchResult throws because TableEntries is empty and cannot be populated
    public void ProcessMatchResult_ValidClubs_UpdatesStats()
    {
        // Arrange
        var season = Season.Create(_leagueId, 2024, _fixtures);
        var homeClub = ClubId.Create();
        var awayClub = ClubId.Create();

        // FIX: Use the public API we added, not Reflection
        season.RegisterClubs(new[] { homeClub, awayClub });

        // Act
        // Home wins 3-0
        season.ProcessMatchResult(homeClub, awayClub, 3, 0);

        // Assert
        var winner = season.TableEntries.First(x => x.ClubId == homeClub);
    
        // Winner stats
        Assert.Equal(3, winner.Points);
        Assert.Equal(3, winner.GoalsFor);
        Assert.Equal(1, winner.Won);

        // Loser stats (good to verify these too)
        var loser = season.TableEntries.First(x => x.ClubId == awayClub);
        Assert.Equal(0, loser.Points);
        Assert.Equal(1, loser.Lost);
    }

    [Fact] 
    public void ProcessMatchResult_UpdatesPositions_BasedOnRank()
    {
        var season = Season.Create(_leagueId, 2024, _fixtures);
        var club1 = ClubId.Create(); 
        var club2 = ClubId.Create(); 

        // FIX: Do not use Reflection. Use the public method.
        season.RegisterClubs(new[] { club1, club2 });

        // Act
        // Club 1 wins 5-0
        season.ProcessMatchResult(club1, club2, 5, 0);

        // Assert
        var leader = season.TableEntries.First(x => x.ClubId == club1);
        var loser = season.TableEntries.First(x => x.ClubId == club2);

        Assert.Equal(1, leader.Position); 
        Assert.Equal(2, loser.Position); 
    }
}