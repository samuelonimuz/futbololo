namespace Hattrick.Domain.MatchEngine;

public class MatchSimulationConfig
{
    // will be used to scale various probabilities in the future
    public int DurationMinutes { get; init; } = 90;
    public double AttackChancePerMinute { get; init; } = 0.08; 

    public double MinGoalChance { get; init; } = 0.03; 
    public double MaxGoalChance { get; init; } = 0.15; 

    public double StrengthNormalization { get; init; } = 6000.0;

    public int MaxGoalsPerTeam { get; init; } = 7;

    public double RandomVariance { get; init; } = 1.0;
    
}