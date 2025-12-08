namespace Hattrick.Domain.MatchEngine;

// step 1: calculate team strengths

public class MatchEngine
{
    private MatchSimulationConfig _config;
    
    public MatchEngine(MatchSimulationConfig config)
    {
        _config = config;
    }
    
    public Task<List<MatchEvent>> SimulateMatch(Lineup teamA, Lineup teamB)
    {
        Console.WriteLine("[DEBUG] Simulating match between two teams");
        var events = new List<MatchEvent>();

        double strengthA = CalculateTeamStrength(teamA);
        double strengthB = CalculateTeamStrength(teamB);

        double possessionA = strengthA / (strengthA + strengthB);

        int goalsA = 0;
        int goalsB = 0;

        for (int minute = 1; minute <= _config.DurationMinutes; minute++)
        {
            // kans op attack
            if (Random.Shared.NextDouble() > _config.AttackChancePerMinute)
                continue;

            bool teamAHasBall = Random.Shared.NextDouble() < possessionA;
            var attackingTeam = teamAHasBall ? teamA : teamB;
            double attackingStrength = teamAHasBall ? strengthA : strengthB;

            // goal kans bepalen
            double goalChance = CalculateGoalChance(attackingStrength, _config);

            bool isGoal = Random.Shared.NextDouble() < goalChance;

            // voorkomt 25-19 uitslagen
            if (!isGoal)
                continue;

            if (teamAHasBall && goalsA >= _config.MaxGoalsPerTeam) 
                continue;

            if (!teamAHasBall && goalsB >= _config.MaxGoalsPerTeam)
                continue;

            // scorer
            LineupPlayer scorer = attackingTeam.Players[Random.Shared.Next(attackingTeam.Players.Count)];

            if (teamAHasBall) goalsA++;
            else goalsB++;

            events.Add(new MatchEvent
            {
                MatchId = "demo match",
                Minute = minute,
                Player = new Player
                {
                    Id = scorer.PlayerId,
                    Name = "Player " + scorer.PlayerId,
                    Attack = 0,
                    Defense = 0
                },
                Type = "Goal",
                TeamId = teamAHasBall ? "TeamA" : "TeamB",
                Description = $"Minute {minute}: Goal by Player {scorer.PlayerId} for {(teamAHasBall ? "Team A" : "Team B")}"
            });
        }

        return Task.FromResult(events);
    }
    
    private static double CalculateTeamStrength(Lineup team)
    {
        return team.Players.Sum(p => p.Rating);
    }


    
    private static double CalculateGoalChance(double teamStrength, MatchSimulationConfig cfg)
    {
        double baseChance = teamStrength / cfg.StrengthNormalization;

        baseChance += Random.Shared.NextDouble() * 0.02 * cfg.RandomVariance; // kleine randomness

        return Math.Clamp(baseChance, cfg.MinGoalChance, cfg.MaxGoalChance);
    }
}

// TODO: delete these temp classes when real ones are implemented
#region Temp Classes

public class Lineup
{
    public List<LineupPlayer> Players { get; set; } = new();
}

public record LineupPlayer
{
    public string Id { get; set; } = string.Empty;
    public string LineupId { get; set; } = string.Empty;
    public string PlayerId { get; set; } = string.Empty;
    public double Rating { get; set; }
}

public record Player
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public double Attack { get; set; }
    public double Defense { get; set; }
}

public record MatchEvent
{
    public string MatchId { get; set; } = string.Empty;
    public int Minute { get; set; }
    public Player Player { get; set; } = new();
    public string Type { get; set; } = string.Empty;
    public string TeamId { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

#endregion