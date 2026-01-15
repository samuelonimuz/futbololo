using Hattrick.Domain.Clubs;
using Hattrick.Domain.Finances;
using Hattrick.Domain.Players;

namespace Hattrick.UnitTests.Domain.Players;

public class DefaultPlayerValuationPolicyEdgeCaseTests
{
    private readonly DefaultPlayerValuationPolicy _policy = new();

    [Theory]
    [InlineData(15)] // Very young
    [InlineData(16)] // Minimum young age
    [InlineData(45)] // Very old
    [InlineData(50)] // Extremely old
    public void CalculateMarketValue_ExtremeAges_HandlesGracefully(int age)
    {
        // Arrange
        var position = PlayerPosition.CM;
        var stats = PlayerStats.Create(70, 65, 75, 70, 68, 72, 20, 70);
        var clubTier = Tier.A;

        // Act & Assert
        var result = _policy.CalculateMarketValue(position, age, stats, clubTier);
        Assert.True(result.Amount > 0);
        Assert.Equal("EUR", result.Currency);
    }

    [Theory]
    [InlineData(1)] // Minimum possible
    [InlineData(10)] // Very low
    [InlineData(20)] // Low
    [InlineData(99)] // Maximum possible
    public void CalculateMarketValue_ExtremeStats_HandlesGracefully(int statValue)
    {
        // Arrange
        var position = PlayerPosition.CM;
        var age = 25;
        var stats = PlayerStats.Create(statValue, statValue, statValue, statValue, statValue, statValue, statValue, statValue);
        var clubTier = Tier.A;

        // Act & Assert
        var result = _policy.CalculateMarketValue(position, age, stats, clubTier);
        Assert.True(result.Amount > 0);
        Assert.Equal("EUR", result.Currency);
    }

    [Theory]
    [InlineData(1, 1, 1, 1, 1, 1, 1, 1)] // All minimum stats
    [InlineData(99, 99, 99, 99, 99, 99, 99, 99)] // All maximum stats
    public void CalculateMarketValue_ExtremeStatCombinations_HandlesGracefully(
        int att, int def, int pass, int drib, int pace, int sta, int gk, int mental)
    {
        // Arrange
        var position = PlayerPosition.CM;
        var age = 25;
        var stats = PlayerStats.Create(att, def, pass, drib, pace, sta, gk, mental);
        var clubTier = Tier.A;

        // Act & Assert
        var result = _policy.CalculateMarketValue(position, age, stats, clubTier);
        Assert.True(result.Amount > 0);
        Assert.Equal("EUR", result.Currency);
    }

    [Fact]
    public void CalculateMarketValue_MinimumValueScenario_ClampsCorrectly()
    {
        // Arrange - Create scenario that should produce minimum value
        var position = PlayerPosition.GK; // Lowest position multiplier
        var age = 45; // Lowest age multiplier
        var stats = PlayerStats.Create(1, 1, 1, 1, 1, 1, 1, 1); // Minimum stats
        var clubTier = Tier.D; // Lowest tier multiplier

        // Act
        var result = _policy.CalculateMarketValue(position, age, stats, clubTier);

        // Assert
        Assert.Equal(25_000m, result.Amount); // Should be clamped to minimum
    }

    [Fact]
    public void CalculateMarketValue_MaximumValueScenario_HandlesCorrectly()
    {
        // Arrange - Create scenario with highest possible multipliers
        var position = PlayerPosition.ST; // Highest position multiplier
        var age = 25; // Peak age multiplier
        var stats = PlayerStats.Create(99, 99, 99, 99, 99, 99, 99, 99); // Perfect stats
        var clubTier = Tier.SS; // Highest tier multiplier

        // Act
        var result = _policy.CalculateMarketValue(position, age, stats, clubTier);

        // Assert - Should be a high value but may not reach the absolute maximum
        Assert.True(result.Amount > 1_000_000m); // Should be worth at least 1 million
        Assert.True(result.Amount <= 35_000_000m); // Should not exceed maximum
        Assert.Equal("EUR", result.Currency);
    }

    [Fact]
    public void CalculateMarketValue_BoundaryValues_ClampsCorrectly()
    {
        // This test verifies that values are properly clamped to min/max boundaries
        
        // Arrange
        var position = PlayerPosition.CM;
        var age = 25;
        var stats = PlayerStats.Create(70, 65, 75, 70, 68, 72, 20, 70);
        var clubTier = Tier.A;

        // Act
        var result = _policy.CalculateMarketValue(position, age, stats, clubTier);

        // Assert
        Assert.True(result.Amount >= 25_000m); // Minimum boundary
        Assert.True(result.Amount <= 35_000_000m); // Maximum boundary
    }

    [Fact]
    public void CalculateMarketValue_RoundingEdgeCases_RoundsCorrectly()
    {
        // Arrange
        var position = PlayerPosition.CM;
        var age = 25;
        var stats = PlayerStats.Create(71, 66, 76, 71, 69, 73, 21, 71); // Slightly different stats
        var clubTier = Tier.A;

        // Act
        var result = _policy.CalculateMarketValue(position, age, stats, clubTier);

        // Assert
        Assert.Equal(0, result.Amount % 5_000m); // Should always round to nearest 5000
        
        // Test multiple scenarios to ensure rounding works
        for (int i = 0; i < 10; i++)
        {
            var testStats = PlayerStats.Create(70 + i, 65 + i, 75 + i, 70 + i, 68 + i, 72 + i, 20 + i, 70 + i);
            var testResult = _policy.CalculateMarketValue(position, age, testStats, clubTier);
            Assert.Equal(0, testResult.Amount % 5_000m);
        }
    }

    [Theory]
    [InlineData(PlayerPosition.GK, 99, 99, 99, 99, 99, 99, 99, 99)] // Perfect GK with all stats max
    [InlineData(PlayerPosition.ST, 1, 1, 1, 1, 1, 1, 1, 1)] // Worst ST with all stats min
    [InlineData(PlayerPosition.CB, 99, 1, 99, 1, 99, 1, 99, 1)] // Mixed extreme stats
    public void CalculateMarketValue_ExtremeStatCombinationsByPosition_HandlesGracefully(
        PlayerPosition position, int att, int def, int pass, int drib, int pace, int sta, int gk, int mental)
    {
        // Arrange
        var age = 25;
        var stats = PlayerStats.Create(att, def, pass, drib, pace, sta, gk, mental);
        var clubTier = Tier.A;

        // Act & Assert
        var result = _policy.CalculateMarketValue(position, age, stats, clubTier);
        Assert.True(result.Amount > 0);
        Assert.Equal("EUR", result.Currency);
        Assert.True(result.Amount >= 25_000m);
        Assert.True(result.Amount <= 35_000_000m);
    }

    [Fact]
    public void CalculateMarketValue_RatingBoundary40_HandlesCorrectly()
    {
        // Arrange - Test the minimum rating boundary in GetRatingMultiplier
        var position = PlayerPosition.CM;
        var age = 25;
        var stats = PlayerStats.Create(1, 1, 1, 1, 1, 1, 1, 1); // Should produce rating around 40 or less
        var clubTier = Tier.A;

        // Act
        var result = _policy.CalculateMarketValue(position, age, stats, clubTier);

        // Assert
        Assert.True(result.Amount > 0);
        Assert.Equal("EUR", result.Currency);
    }

    [Fact]
    public void CalculateMarketValue_RatingBoundary99_HandlesCorrectly()
    {
        // Arrange - Test the maximum rating boundary in GetRatingMultiplier
        var position = PlayerPosition.CM;
        var age = 25;
        var stats = PlayerStats.Create(99, 99, 99, 99, 99, 99, 99, 99); // Should produce rating around 99
        var clubTier = Tier.A;

        // Act
        var result = _policy.CalculateMarketValue(position, age, stats, clubTier);

        // Assert
        Assert.True(result.Amount > 0);
        Assert.Equal("EUR", result.Currency);
        Assert.True(result.Amount <= 35_000_000m); // Should be clamped if needed
    }

    [Theory]
    [InlineData(17, PlayerPosition.GK, Tier.D)] // Young, GK, lowest tier
    [InlineData(33, PlayerPosition.ST, Tier.SS)] // Old, ST, highest tier
    [InlineData(25, PlayerPosition.CM, Tier.A)] // Peak age, CM, middle tier
    public void CalculateMarketValue_CombinationScenarios_HandlesGracefully(int age, PlayerPosition position, Tier tier)
    {
        // Arrange
        var stats = PlayerStats.Create(70, 65, 75, 70, 68, 72, 20, 70);

        // Act & Assert
        var result = _policy.CalculateMarketValue(position, age, stats, tier);
        Assert.True(result.Amount > 0);
        Assert.Equal("EUR", result.Currency);
        Assert.True(result.Amount >= 25_000m);
        Assert.True(result.Amount <= 35_000_000m);
    }
}
