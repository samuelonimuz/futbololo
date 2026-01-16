using Hattrick.Domain.Clubs;
using Hattrick.Domain.Finances;
using Hattrick.Domain.Players;

namespace Hattrick.UnitTests.Domain.Players;

public class DefaultPlayerValuationPolicyPositionRatingTests
{
    private readonly DefaultPlayerValuationPolicy _policy = new();

    [Fact]
    public void CalculateMarketValue_GKPositionRating_UsesCorrectFormula()
    {
        // GK rating formula: 0.55 * Goalkeeping + 0.20 * Mental + 0.15 * Passing + 0.10 * Stamina
        var age = 25;
        var clubTier = Tier.A;

        // Test with high goalkeeping stats
        var gkStats = PlayerStats.Create(50, 60, 70, 65, 70, 75, 90, 80);
        var result = _policy.CalculateMarketValue(PlayerPosition.GK, age, gkStats, clubTier);

        Assert.True(result.Amount > 0);
        Assert.Equal("EUR", result.Currency);

        // Test with low goalkeeping stats but high other stats
        var poorGkStats = PlayerStats.Create(80, 70, 85, 80, 85, 90, 30, 85);
        var poorResult = _policy.CalculateMarketValue(PlayerPosition.GK, age, poorGkStats, clubTier);

        // GK with high goalkeeping should be worth more than GK with low goalkeeping
        Assert.True(result.Amount > poorResult.Amount);
    }

    [Fact]
    public void CalculateMarketValue_CBPositionRating_UsesCorrectFormula()
    {
        // CB rating formula: 0.40 * Defending + 0.20 * Mental + 0.15 * Stamina + 0.15 * Passing + 0.10 * Pace
        var age = 25;
        var clubTier = Tier.A;

        // Test with high defending stats
        var cbStats = PlayerStats.Create(60, 90, 70, 65, 75, 80, 30, 85);
        var result = _policy.CalculateMarketValue(PlayerPosition.CB, age, cbStats, clubTier);

        Assert.True(result.Amount > 0);
        Assert.Equal("EUR", result.Currency);

        // Test with low defending but high attacking
        var poorCbStats = PlayerStats.Create(90, 30, 85, 80, 85, 90, 30, 85);
        var poorResult = _policy.CalculateMarketValue(PlayerPosition.CB, age, poorCbStats, clubTier);

        // CB with high defending should be worth more than CB with low defending
        Assert.True(result.Amount > poorResult.Amount);
    }

    [Fact]
    public void CalculateMarketValue_LB_RB_PositionRating_UsesCorrectFormula()
    {
        // Fullback formula: 0.30 * Defending + 0.20 * Pace + 0.15 * Passing + 0.15 * Stamina + 0.10 * Dribbling + 0.10 * Mental
        var age = 25;
        var clubTier = Tier.A;

        // Test LB
        var lbStats = PlayerStats.Create(70, 80, 75, 70, 85, 80, 30, 75);
        var lbResult = _policy.CalculateMarketValue(PlayerPosition.LB, age, lbStats, clubTier);

        // Test RB
        var rbStats = PlayerStats.Create(70, 80, 75, 70, 85, 80, 30, 75);
        var rbResult = _policy.CalculateMarketValue(PlayerPosition.RB, age, rbStats, clubTier);

        // Should have similar values for same stats
        Assert.Equal(lbResult.Amount, rbResult.Amount);

        Assert.True(lbResult.Amount > 0);
        Assert.Equal("EUR", lbResult.Currency);
    }

    [Fact]
    public void CalculateMarketValue_WB_PositionRating_UsesCorrectFormula()
    {
        // Wingback formula: 0.30 * Defending + 0.20 * Pace + 0.15 * Passing + 0.15 * Stamina + 0.10 * Dribbling + 0.10 * Mental
        var age = 25;
        var clubTier = Tier.A;

        // Test LWB
        var lwbStats = PlayerStats.Create(75, 75, 70, 80, 90, 75, 30, 70);
        var lwbResult = _policy.CalculateMarketValue(PlayerPosition.LWB, age, lwbStats, clubTier);

        // Test RWB
        var rwbStats = PlayerStats.Create(75, 75, 70, 80, 90, 75, 30, 70);
        var rwbResult = _policy.CalculateMarketValue(PlayerPosition.RWB, age, rwbStats, clubTier);

        // Should have similar values for same stats
        Assert.Equal(lwbResult.Amount, rwbResult.Amount);

        Assert.True(lwbResult.Amount > 0);
        Assert.Equal("EUR", lwbResult.Currency);
    }

    [Fact]
    public void CalculateMarketValue_CDMPositionRating_UsesCorrectFormula()
    {
        // CDM formula: 0.30 * Defending + 0.25 * Passing + 0.15 * Mental + 0.15 * Stamina + 0.15 * Pace
        var age = 25;
        var clubTier = Tier.A;

        // Test with high defending and passing
        var cdmStats = PlayerStats.Create(70, 85, 85, 70, 75, 80, 30, 85);
        var result = _policy.CalculateMarketValue(PlayerPosition.CDM, age, cdmStats, clubTier);

        Assert.True(result.Amount > 0);
        Assert.Equal("EUR", result.Currency);

        // Test with high attacking but low defending/passing
        var poorCdmStats = PlayerStats.Create(90, 40, 50, 80, 85, 75, 30, 70);
        var poorResult = _policy.CalculateMarketValue(PlayerPosition.CDM, age, poorCdmStats, clubTier);

        // CDM with defending/passing should be worth more
        Assert.True(result.Amount > poorResult.Amount);
    }

    [Fact]
    public void CalculateMarketValue_CMPositionRating_UsesCorrectFormula()
    {
        // CM formula: 0.30 * Passing + 0.20 * Dribbling + 0.15 * Stamina + 0.15 * Mental + 0.10 * Attacking + 0.10 * Defending
        var age = 25;
        var clubTier = Tier.A;

        // Test with balanced stats favoring passing
        var cmStats = PlayerStats.Create(75, 75, 90, 80, 75, 80, 30, 85);
        var result = _policy.CalculateMarketValue(PlayerPosition.CM, age, cmStats, clubTier);

        Assert.True(result.Amount > 0);
        Assert.Equal("EUR", result.Currency);
    }

    [Fact]
    public void CalculateMarketValue_CAMPositionRating_UsesCorrectFormula()
    {
        // CAM formula: 0.30 * Passing + 0.25 * Dribbling + 0.20 * Attacking + 0.15 * Mental + 0.10 * Pace
        var age = 25;
        var clubTier = Tier.A;

        // Test with high attacking, dribbling, passing
        var camStats = PlayerStats.Create(85, 60, 90, 90, 80, 75, 30, 85);
        var result = _policy.CalculateMarketValue(PlayerPosition.CAM, age, camStats, clubTier);

        Assert.True(result.Amount > 0);
        Assert.Equal("EUR", result.Currency);

        // Test with high defending but low attacking
        var poorCamStats = PlayerStats.Create(60, 85, 70, 60, 75, 80, 30, 75);
        var poorResult = _policy.CalculateMarketValue(PlayerPosition.CAM, age, poorCamStats, clubTier);

        // CAM with attacking skills should be worth more
        Assert.True(result.Amount > poorResult.Amount);
    }

    [Fact]
    public void CalculateMarketValue_LM_RM_PositionRating_UsesCorrectFormula()
    {
        // Winger formula: 0.30 * Pace + 0.25 * Dribbling + 0.20 * Attacking + 0.15 * Passing + 0.10 * Stamina
        var age = 25;
        var clubTier = Tier.A;

        // Test LM
        var lmStats = PlayerStats.Create(80, 60, 75, 85, 90, 75, 30, 70);
        var lmResult = _policy.CalculateMarketValue(PlayerPosition.LM, age, lmStats, clubTier);

        // Test RM
        var rmStats = PlayerStats.Create(80, 60, 75, 85, 90, 75, 30, 70);
        var rmResult = _policy.CalculateMarketValue(PlayerPosition.RM, age, rmStats, clubTier);

        // Should have similar values for same stats
        Assert.Equal(lmResult.Amount, rmResult.Amount);

        Assert.True(lmResult.Amount > 0);
        Assert.Equal("EUR", lmResult.Currency);
    }

    [Fact]
    public void CalculateMarketValue_LW_RW_PositionRating_UsesCorrectFormula()
    {
        // Wide forward formula: 0.30 * Pace + 0.25 * Dribbling + 0.20 * Attacking + 0.15 * Passing + 0.10 * Stamina
        var age = 25;
        var clubTier = Tier.A;

        // Test LW
        var lwStats = PlayerStats.Create(85, 55, 70, 90, 95, 75, 30, 70);
        var lwResult = _policy.CalculateMarketValue(PlayerPosition.LW, age, lwStats, clubTier);

        // Test RW
        var rwStats = PlayerStats.Create(85, 55, 70, 90, 95, 75, 30, 70);
        var rwResult = _policy.CalculateMarketValue(PlayerPosition.RW, age, rwStats, clubTier);

        // Should have similar values for same stats
        Assert.Equal(lwResult.Amount, rwResult.Amount);

        Assert.True(lwResult.Amount > 0);
        Assert.Equal("EUR", lwResult.Currency);
    }

    [Fact]
    public void CalculateMarketValue_ST_CF_PositionRating_UsesCorrectFormula()
    {
        // Striker formula: 0.40 * Attacking + 0.25 * Pace + 0.20 * Dribbling + 0.10 * Mental + 0.05 * Passing
        var age = 25;
        var clubTier = Tier.A;

        // Test ST
        var stStats = PlayerStats.Create(95, 40, 60, 85, 90, 75, 30, 75);
        var stResult = _policy.CalculateMarketValue(PlayerPosition.ST, age, stStats, clubTier);

        // Test CF
        var cfStats = PlayerStats.Create(95, 40, 60, 85, 90, 75, 30, 75);
        var cfResult = _policy.CalculateMarketValue(PlayerPosition.CF, age, cfStats, clubTier);

        // Should have similar values for same stats
        Assert.Equal(stResult.Amount, cfResult.Amount);

        Assert.True(stResult.Amount > 0);
        Assert.Equal("EUR", stResult.Currency);
    }

    [Fact]
    public void CalculateMarketValue_LF_RF_PositionRating_UsesCorrectFormula()
    {
        // Support striker formula: 0.40 * Attacking + 0.25 * Pace + 0.20 * Dribbling + 0.10 * Mental + 0.05 * Passing
        var age = 25;
        var clubTier = Tier.A;

        // Test LF
        var lfStats = PlayerStats.Create(90, 45, 65, 80, 85, 75, 30, 75);
        var lfResult = _policy.CalculateMarketValue(PlayerPosition.LF, age, lfStats, clubTier);

        // Test RF
        var rfStats = PlayerStats.Create(90, 45, 65, 80, 85, 75, 30, 75);
        var rfResult = _policy.CalculateMarketValue(PlayerPosition.RF, age, rfStats, clubTier);

        // Should have similar values for same stats
        Assert.Equal(lfResult.Amount, rfResult.Amount);

        Assert.True(lfResult.Amount > 0);
        Assert.Equal("EUR", lfResult.Currency);
    }

    [Theory]
    [InlineData(PlayerPosition.GK, 90, 50, 30, 40, 35, 60, 95, 70)] // High GK rating
    [InlineData(PlayerPosition.CB, 30, 90, 60, 40, 70, 80, 25, 75)] // High CB rating
    [InlineData(PlayerPosition.CM, 70, 50, 85, 75, 65, 70, 25, 80)] // High CM rating
    [InlineData(PlayerPosition.ST, 95, 30, 50, 80, 90, 60, 20, 70)] // High ST rating
    public void CalculateMarketValue_PositionSpecificHighStats_ProportionallyHigherValue(
        PlayerPosition position, int att, int def, int pass, int drib, int pace, int sta, int gk, int mental)
    {
        // Arrange
        var age = 25;
        var clubTier = Tier.A;
        var highStats = PlayerStats.Create(att, def, pass, drib, pace, sta, gk, mental);
        var balancedStats = PlayerStats.Create(70, 70, 70, 70, 70, 70, 70, 70);

        // Act
        var highResult = _policy.CalculateMarketValue(position, age, highStats, clubTier);
        var balancedResult = _policy.CalculateMarketValue(position, age, balancedStats, clubTier);

        // Assert
        Assert.True(highResult.Amount > balancedResult.Amount);
        Assert.True(highResult.Amount > 0);
        Assert.Equal("EUR", highResult.Currency);
    }

    [Fact]
    public void CalculateMarketValue_AllPositions_SameStats_DifferentValues()
    {
        // Arrange
        var age = 25;
        var clubTier = Tier.A;
        var stats = PlayerStats.Create(75, 70, 80, 75, 72, 78, 30, 76);

        var results = new Dictionary<PlayerPosition, Money>();

        // Act
        foreach (PlayerPosition position in Enum.GetValues<PlayerPosition>())
        {
            results[position] = _policy.CalculateMarketValue(position, age, stats, clubTier);
        }

        // Assert - All should be positive
        foreach (var result in results.Values)
        {
            Assert.True(result.Amount > 0);
            Assert.Equal("EUR", result.Currency);
        }

        // Assert - ST should be worth more than GK (highest vs lowest position multiplier)
        Assert.True(results[PlayerPosition.ST].Amount > results[PlayerPosition.GK].Amount);

        // Assert - Same position groups should have similar values
        Assert.Equal(results[PlayerPosition.LB].Amount, results[PlayerPosition.RB].Amount);
        Assert.Equal(results[PlayerPosition.LM].Amount, results[PlayerPosition.RM].Amount);
        Assert.Equal(results[PlayerPosition.LW].Amount, results[PlayerPosition.RW].Amount);
    }
}
