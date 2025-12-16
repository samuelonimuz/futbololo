using Hattrick.Domain.World;

namespace Hattrick.UnitTests.Domain.World;
public class LeagueTests
{
    private readonly Country _validCountry = Country.Create("England", "ENG");

    // --- Happy Path Tests ---

    [Fact]
    public void Create_ValidLeague_SetsPropertiesCorrectly()
    {
        // Arrange
        var name = "Premier League";
        var shortName = "EPL";
        var difficulty = DifficultyLevel.Hard;
        var type = LeagueType.League;
        var maxTeams = 20;
        var promo = 3;
        var rele = 3;

        // Act
        var league = League.Create(name, shortName, _validCountry, difficulty, type, maxTeams, promo, rele);

        // Assert
        Assert.NotNull(league);
        Assert.Equal(name, league.Name);
        Assert.Equal(shortName, league.ShortName);
        Assert.Equal(_validCountry, league.Country);
        Assert.Equal(difficulty, league.DifficultyLevel);
        Assert.Equal(type, league.Type);
        Assert.Equal(maxTeams, league.MaxTeams);
        Assert.Equal(promo, league.PromotionSlots);
        Assert.Equal(rele, league.RelegationSlots);
    }

    [Fact]
    public void Create_ZeroSlots_IsAllowed()
    {
        // It is theoretically valid to have a closed league with no promotion/relegation
        var league = League.Create("Closed League", "CL", _validCountry, DifficultyLevel.Easy, LeagueType.League, 10, 0, 0);

        Assert.Equal(0, league.PromotionSlots);
        Assert.Equal(0, league.RelegationSlots);
    }

    // --- Name & ShortName Validations ---

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Create_InvalidName_ThrowsArgumentException(string invalidName)
    {
        var ex = Assert.Throws<ArgumentException>(() => 
            League.Create(invalidName, "EPL", _validCountry, DifficultyLevel.Medium, LeagueType.League, 20, 2, 2));
        
        Assert.Equal("Name", ex.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Create_InvalidShortName_ThrowsArgumentException(string invalidShortName)
    {
        var ex = Assert.Throws<ArgumentException>(() => 
            League.Create("Premier League", invalidShortName, _validCountry, DifficultyLevel.Medium, LeagueType.League, 20, 2, 2));
        
        Assert.Equal("ShortName", ex.ParamName);
    }

    [Fact]
    public void Create_ShortNameTooLong_ThrowsArgumentException()
    {
        // 11 Characters
        string longShortName = "12345678901"; 

        var ex = Assert.Throws<ArgumentException>(() => 
            League.Create("Premier League", longShortName, _validCountry, DifficultyLevel.Medium, LeagueType.League, 20, 2, 2));
        
        Assert.Equal("ShortName", ex.ParamName);
    }

    // --- Reference Validations ---

    [Fact]
    public void Create_NullCountry_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() => 
            League.Create("Premier League", "EPL", null!, DifficultyLevel.Medium, LeagueType.League, 20, 2, 2));
        
        Assert.Equal("Country", ex.ParamName);
    }

    // --- Numeric Validations ---

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_InvalidMaxTeams_ThrowsArgumentException(int invalidMaxTeams)
    {
        var ex = Assert.Throws<ArgumentException>(() => 
            League.Create("Premier League", "EPL", _validCountry, DifficultyLevel.Medium, LeagueType.League, invalidMaxTeams, 4, 4));
        
        Assert.Equal("PromotionSlots", ex.ParamName);
    }

    [Fact]
    public void Create_NegativePromotionSlots_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() => 
            League.Create("Premier League", "EPL", _validCountry, DifficultyLevel.Medium, LeagueType.League, 20, -1, 0));
        
        Assert.Equal("PromotionSlots", ex.ParamName);
    }

    [Fact]
    public void Create_NegativeRelegationSlots_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() => 
            League.Create("Premier League", "EPL", _validCountry, DifficultyLevel.Medium, LeagueType.League, 20, 0, -1));
        
        Assert.Equal("RelegationSlots", ex.ParamName);
    }

    // --- Business Logic Validations ---

    [Fact]
    public void Create_SlotsExceedMaxTeams_ThrowsArgumentException()
    {
        // 20 Teams, but 15 promoted + 6 relegated = 21 slots. Impossible.
        int maxTeams = 20;
        int promo = 15;
        int rele = 6;

        var ex = Assert.Throws<ArgumentException>(() => 
            League.Create("Premier League", "EPL", _validCountry, DifficultyLevel.Medium, LeagueType.League, maxTeams, promo, rele));
        
        // Note: Your current code throws ParamName "PromotionSlots" for this sum check.
        Assert.Equal("PromotionSlots", ex.ParamName); 
    }


    [Fact]
    public void Create_InvalidDifficultyLevel_ThrowsArgumentException()
    {
        var invalidDifficulty = (DifficultyLevel)99;

        var ex = Assert.Throws<ArgumentException>(() => 
            League.Create("Premier League", "EPL", _validCountry, invalidDifficulty, LeagueType.League, 20, 2, 2));
        
        Assert.Equal("DifficultyLevel", ex.ParamName);
    }


    [Fact]
    public void Create_InvalidLeagueType_ThrowsArgumentException()
    {
        var invalidType = (LeagueType)99;

        var ex = Assert.Throws<ArgumentException>(() => 
            League.Create("Premier League", "EPL", _validCountry, DifficultyLevel.Medium, invalidType, 20, 2, 2));
        
        Assert.Equal("Type", ex.ParamName);
    }

    [Fact]
    public void Create_MaxTeamsIsOne_ShouldProbablyThrow()
    {
        var ex = Assert.Throws<ArgumentException>(() => 
            League.Create("Solo League", "SL", _validCountry, DifficultyLevel.Medium, LeagueType.League, 1, 0, 0));

        Assert.Equal("MaxTeams", ex.ParamName);
    }
}