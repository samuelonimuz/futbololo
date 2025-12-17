using Hattrick.Domain.Players;

namespace Hattrick.UnitTests.Domain.Players;

public class PlayerStatsTests
{
    [Fact]
    public void IncreaseStat_Attacking_IncrementsUntil99()
    {
        var stats = PlayerStats.Create(98, 50, 50, 50, 50, 50, 50, 50);

        stats.IncreaseStat(TrainingFocus.Attacking);
        Assert.Equal(99, stats.Attacking);

        stats.IncreaseStat(TrainingFocus.Attacking);
        Assert.Equal(99, stats.Attacking); // capped
    }

    [Fact]
    public void IncreaseStat_None_DoesNothing()
    {
        var stats = PlayerStats.Create(50, 50, 50, 50, 50, 50, 50, 50);

        stats.IncreaseStat(TrainingFocus.None);

        Assert.Equal(50, stats.Attacking);
        Assert.Equal(50, stats.Defending);
    }

    [Theory]
    [InlineData(TrainingFocus.Defending, nameof(PlayerStats.Defending))]
    [InlineData(TrainingFocus.Passing, nameof(PlayerStats.Passing))]
    [InlineData(TrainingFocus.Dribbling, nameof(PlayerStats.Dribbling))]
    [InlineData(TrainingFocus.Pace, nameof(PlayerStats.Pace))]
    [InlineData(TrainingFocus.Stamina, nameof(PlayerStats.Stamina))]
    [InlineData(TrainingFocus.Goalkeeping, nameof(PlayerStats.Goalkeeping))]
    [InlineData(TrainingFocus.Mental, nameof(PlayerStats.Mental))]
    public void IncreaseStat_ValidFocus_Increments(TrainingFocus focus, string _)
    {
        var stats = PlayerStats.Create(50, 50, 50, 50, 50, 50, 50, 50);

        stats.IncreaseStat(focus);


        var sum =
            stats.Attacking + stats.Defending + stats.Passing + stats.Dribbling +
            stats.Pace + stats.Stamina + stats.Goalkeeping + stats.Mental;

        Assert.Equal(50 * 8 + 1, sum);
    }
}