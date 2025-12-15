using Hattrick.Domain.Clubs;
using Hattrick.Domain.Matches;
using Hattrick.Domain.Matches.MatchEvents;

namespace Hattrick.Domain.MatchEngine;

// step 1: calculate team strengths

public class MatchEngine
{
    private MatchSimulationConfig _config;
    
    public MatchEngine(MatchSimulationConfig config)
    {
        _config = config;
    }
    
    public MatchSimulationConfig GetConfig() => _config;
    
    public List<MatchEvent> SimulateMatch(MatchId matchId, Club clubHome, Club clubAway, Lineup lineupA, Lineup lineupB)
    {
        Console.WriteLine($"[DEBUG] Simulating match between {clubHome.Name} and {clubAway.Name}");
        var events = new List<MatchEvent>();
        events.Add(StartMatchEvent.Create(matchId, 0, clubHome.Name, clubAway.Name));

        double strengthA = CalculateTeamStrength(lineupA);
        double strengthB = CalculateTeamStrength(lineupB);

        double possessionA = strengthA / (strengthA + strengthB);

        int goalsA = 0;
        int goalsB = 0;

        for (int minute = 0; minute <= _config.DurationMinutes; minute++)
        {
            events.Add(MinuteEvent.Create(matchId, minute));
            
            // kans op attack
            if (Random.Shared.NextDouble() > _config.AttackChancePerMinute)
                continue;

            bool teamAHasBall = Random.Shared.NextDouble() < possessionA;
            var attackingTeam = teamAHasBall ? lineupA : lineupB;
            double attackingStrength = teamAHasBall ? strengthA : strengthB;

            // goal kans bepalen
            double goalChance = CalculateGoalChance(attackingStrength, _config);

            bool isGoal = Random.Shared.NextDouble() < goalChance;

            // Everything below this line is cecking for goals

            // voorkomt 25-19 uitslagen
            if (!isGoal)
                continue;

            if (teamAHasBall && goalsA >= _config.MaxGoalsPerTeam) 
                continue;

            if (!teamAHasBall && goalsB >= _config.MaxGoalsPerTeam)
                continue;

            // scorer
            List<LineupPlayer> players = attackingTeam.StartingLineup.ToList();
            LineupPlayer scorer = players[Random.Shared.Next(players.Count)];

            if (teamAHasBall) goalsA++;
            else goalsB++;
            
            events.Add(
                GoalEvent.Create(
                    matchId, 
                    minute, 
                    scorer.Player.FullName, 
                    teamAHasBall ? "TeamLeft" : "TeamRight")
            );
        }

        return events;
    }
    
    private static double CalculateTeamStrength(Lineup team)
    {
        // return team.StartingLineup.Sum(p => p.Rating);
        
        // For prototype purposes random for now TODO: fix this later
        double min = 784;
        double max = 894;

        return Random.Shared.NextDouble() * (max - min) + min;
    }


    
    private static double CalculateGoalChance(double teamStrength, MatchSimulationConfig cfg)
    {
        double baseChance = teamStrength / cfg.StrengthNormalization;

        baseChance += Random.Shared.NextDouble() * 0.02 * cfg.RandomVariance; // kleine randomness

        return Math.Clamp(baseChance, cfg.MinGoalChance, cfg.MaxGoalChance);
    }
}