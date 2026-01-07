using Hattrick.Domain.Clubs;
using Hattrick.Domain.Matches;
using Hattrick.Domain.Matches.MatchEvents;
using Hattrick.Domain.Players;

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
    
    public List<MatchEvent> SimulateMatch(MatchId matchId, Club clubHome, Club clubAway)
    {
        double randomProbabilityFactor = (0.8 + (Random.NextDouble() * 0.4));
        var events = new List<MatchEvent>();
        events.Add(StartMatchEvent.Create(matchId, 0, clubHome.Name, clubAway.Name));
        
        // Score bijhouden
        int homeScore = 0;
        int awayScore = 0;
        int homePossession = 0;
        int awayPossession = 0;
        
        // Bereken team ratings
        var homeTeamStats = CalculateTeamStats(clubHome.CurrentLineup!);
        var awayTeamStats = CalculateTeamStats(clubAway.CurrentLineup!);
        
        // Simuleer de wedstrijd in intervallen (bijv. 90 intervallen voor 90 minuten)
        for (int minute = 1; minute <= _config.DurationMinutes; minute++)
        {
            events.Add(MinuteEvent.Create(matchId, minute));
            
            // Bepaal welke team een kans krijgt
            var chanceTeam = DetermineTeamChance(homeTeamStats, awayTeamStats, minute);
            bool isHomeChance = chanceTeam == TeamType.Home;
            
            _ = isHomeChance ? homePossession++ : awayPossession++;
            
            // Bereken kans op goal voor deze kans
            double goalProbability = CalculateGoalProbability(
                isHomeChance ? homeTeamStats : awayTeamStats,
                isHomeChance ? awayTeamStats : homeTeamStats,
                minute
            );
            
            // Voeg random factor toe (±20%)
            goalProbability *= randomProbabilityFactor;
            
            // Check of er een goal valt
            var randomChance = CheckIfGoalsIsScored(goalProbability, isHomeChance, minute);

            // Kleine kans op andere events (corners, gele kaarten, etc.)
            if (randomChance < 0.03) // 3% kans per interval
            {
                events.Add(GenerateRandomEvent(matchId, minute, clubHome, clubAway)); // TODO if more events are added add them
            }
        }
        
        // Einde wedstrijd
        double homePossessionProcent = Math.Round((double)homePossession / _config.DurationMinutes * 100, 2);
        double awayPossessionProcent = Math.Round((double)awayPossession / _config.DurationMinutes * 100, 2);
        events.Add(EndMatchEvent.Create(matchId, _config.DurationMinutes - 1, homeScore, awayScore, homePossessionProcent, awayPossessionProcent));
        
        return events;

        double CheckIfGoalsIsScored(double goalProbability, bool isHomeChance, int minute)
        {
            double randomChance = Random.NextDouble();
            if (randomChance < goalProbability)
            {
                // Bepaal welke speler scoort
                var scoringTeam = isHomeChance ? clubHome : clubAway;
                var scoringTeamStats = isHomeChance ? homeTeamStats : awayTeamStats;
                var scorer = SelectScorer(scoringTeam.CurrentLineup!);
                
                // Update score
                _ = isHomeChance ? homeScore++ : awayScore++;
                
                events.Add(GoalEvent.Create(
                    matchId,
                    minute,
                    scorer.FullName,
                    scoringTeam.Name
                ));
                
                // Momentum effect: team dat scoort krijgt tijdelijk boost
                ApplyTeamBoostAfterGoal(isHomeChance);
            }

            return randomChance;
        }

        void ApplyTeamBoostAfterGoal(bool isHomeChance)
        {
            if (isHomeChance)
            {
                homeTeamStats.MomentumBoost = Math.Min(homeTeamStats.MomentumBoost + 0.1, 0.3);
                awayTeamStats.MomentumBoost = Math.Max(awayTeamStats.MomentumBoost - 0.05, -0.2);
            }
            else
            {
                awayTeamStats.MomentumBoost = Math.Min(awayTeamStats.MomentumBoost + 0.1, 0.3);
                homeTeamStats.MomentumBoost = Math.Max(homeTeamStats.MomentumBoost - 0.05, -0.2);
            }
        }
    }

    private MatchEvent GenerateRandomEvent(MatchId matchId, int minute, Club clubHome, Club clubAway)
    {
        Club club = Random.Next(2) == 0 ? clubHome : clubAway;
        string playerName = club.CurrentLineup!.StartingLineup.ElementAt(Random.Next(club.CurrentLineup.StartingLineup.Count)).FullName;
        return YellowCardEvent.Create(matchId, minute, playerName, club.Name); // For now only yellow card event
    }

    private TeamStats CalculateTeamStats(Lineup lineup)
    {
        var stats = new TeamStats();
        
        // Bereken gemiddelde ratings per positiegroep
        var goalkeepers = lineup.StartingLineup.Where(p => p.PositionOnPitch == PlayerPosition.GK);
        var defenders = lineup.StartingLineup.Where(p => IsDefender(p.PositionOnPitch));
        var midfielders = lineup.StartingLineup.Where(p => IsMidfielder(p.PositionOnPitch));
        var attackers = lineup.StartingLineup.Where(p => IsAttacker(p.PositionOnPitch));
        
        // Aanvalskracht: focus op aanvallers en aanvallende middenvelders
        stats.AttackRating = CalculateWeightedAverage(
            attackers.Select(p => (p.Stats.Attacking + p.Stats.Pace + p.Stats.Dribbling) / 3.0),
            midfielders.Select(p => (p.Stats.Attacking + p.Stats.Passing) / 2.5),
            weights: new[] { 1.5, 1.0 }
        );
        
        // Verdedigingskracht: focus op verdedigers en keeper
        stats.DefenseRating = CalculateWeightedAverage(
            defenders.Select(p => (p.Stats.Defending + p.Stats.Mental + p.Stats.Pace) / 3.0),
            goalkeepers.Select(p => (p.Stats.Goalkeeping + p.Stats.Mental) / 2.0),
            weights: new[] { 1.2, 1.5 }
        );
        
        // Middenveld controle
        stats.MidfieldRating = CalculateWeightedAverage(
            midfielders.Select(p => (p.Stats.Passing + p.Stats.Dribbling + p.Stats.Mental) / 3.0),
            defenders.Select(p => p.Stats.Passing * 0.7),
            weights: new[] { 1.3, 0.7 }
        );
        
        // Team chemistry (formatie bonus)
        stats.TeamChemistry = CalculateFormationBonus(lineup);
        
        return stats;
    }
    
    private double CalculateFormationBonus(Lineup lineup)
    {
        var positionCounts = GetPositionCounts(lineup);
        double bonus = 1.0;
        
        bonus *= GetPositionPenalty(positionCounts);
        bonus *= GetFormationBonus(positionCounts);
        
        return bonus;
    }
    
    private (int Goalkeepers, int Defenders, int Midfielders, int Attackers) GetPositionCounts(Lineup lineup)
    {
        int goalkeeperCount = lineup.StartingLineup.Count(p => p.PositionOnPitch == PlayerPosition.GK);
        int defenderCount = lineup.StartingLineup.Count(p => IsDefender(p.PositionOnPitch));
        int midfielderCount = lineup.StartingLineup.Count(p => IsMidfielder(p.PositionOnPitch));
        int attackerCount = lineup.StartingLineup.Count(p => IsAttacker(p.PositionOnPitch));
        
        return (goalkeeperCount, defenderCount, midfielderCount, attackerCount);
    }
    
    private double GetPositionPenalty((int Goalkeepers, int Defenders, int Midfielders, int Attackers) counts)
    {
        double penalty = 1.0;
        
        // Te weinig/middel spelers geeft penalty
        if (counts.Goalkeepers != 1) penalty *= 0.8; // Geen of te veel keepers
        if (counts.Defenders < 3) penalty *= 0.9;    // Te weinig verdedigers
        if (counts.Defenders > 5) penalty *= 0.95;   // Te veel verdedigers
        if (counts.Midfielders < 2) penalty *= 0.85; // Te weinig middenvelders
        if (counts.Attackers < 1) penalty *= 0.8;    // Geen aanvallers
        
        return penalty;
    }
    
    private double GetFormationBonus((int Goalkeepers, int Defenders, int Midfielders, int Attackers) counts)
    {
        // Goede balans geeft bonus
        bool hasBalancedFormation = counts.Defenders is >= 3 and <= 5 && 
                                    counts.Midfielders is >= 3 and <= 5 &&
                                    counts.Attackers is >= 1 and <= 3;
        
        return hasBalancedFormation ? 1.1 : 1.0;
    }
    
    private double CalculateWeightedAverage(IEnumerable<double> primaryValues, IEnumerable<double> secondaryValues, double[] weights)
    {
        var primaryList = primaryValues.ToList();
        var secondaryList = secondaryValues.ToList();
    
        if (primaryList.Count == 0 && secondaryList.Count == 0)
            return 0;
    
        double primarySum = primaryList.Sum() * weights[0];
        double secondarySum = secondaryList.Sum() * weights[1];
    
        double totalWeight = (primaryList.Count * weights[0]) + (secondaryList.Count * weights[1]);
    
        return totalWeight > 0 ? (primarySum + secondarySum) / totalWeight : 0;
    }

    private bool IsDefender(PlayerPosition position)
    {
        return position is PlayerPosition.CB or PlayerPosition.LB or PlayerPosition.RB or PlayerPosition.LWB or PlayerPosition.RWB;
    }

    private bool IsMidfielder(PlayerPosition position)
    {
        return position is PlayerPosition.CDM or PlayerPosition.CM or PlayerPosition.CAM or PlayerPosition.LM or PlayerPosition.RM;
    }

    private bool IsAttacker(PlayerPosition position)
    {
        return position is PlayerPosition.LW or PlayerPosition.RW or PlayerPosition.CF or PlayerPosition.ST or PlayerPosition.LF or PlayerPosition.RF;
    }
    
    private double CalculateGoalProbability(TeamStats attackingTeam, TeamStats defendingTeam, int minute)
    {
        // Basis kans
        double probability = 0.025; // TODO fix config
    
        // Aanval vs Verdediging ratio
        double attackDefenseRatio = attackingTeam.AttackRating / (defendingTeam.DefenseRating + 20);
        probability *= attackDefenseRatio;
    
        // Middenveld voordeel
        double midfieldAdvantage = attackingTeam.MidfieldRating / (defendingTeam.MidfieldRating + 10);
        probability *= (0.8 + (midfieldAdvantage * 0.4));
    
        // Team chemistry bonus
        probability *= (1.0 + attackingTeam.TeamChemistry);
    
        // Momentum effect
        probability *= (1.0 + attackingTeam.MomentumBoost);
    
        // Wedstrijd fase effecten
        probability *= GetMinuteFactor(minute);
    
        // Thuisspelersvoordeel (indien van toepassing)
        if (attackingTeam.IsHomeTeam)
            probability *= 1.1;
    
        // Zorg dat kans realistisch blijft
        return Math.Max(0.005, Math.Min(probability, 0.08));
    }

    private double GetMinuteFactor(int minute)
    {
        // Meer goals aan het begin en einde van de wedstrijd
        if (minute <= 15) return 0.9;  // Begin: iets minder
        if (minute <= 30) return 1.0;  // Normaal
        if (minute <= 45) return 1.1;  // Voor rust: iets meer
        if (minute <= 60) return 0.95; // Na rust: iets minder
        if (minute <= 75) return 1.0;  // Normaal
        return 1.3; // Laatste 15 min: meeste goals!
    }
    
    private LineupPlayer SelectScorer(Lineup lineup)
    {
        // Geef elke speler een kans om te scoren gebaseerd op positie en stats
        var weightedPlayers = new List<(LineupPlayer Player, double Weight)>();
        
        foreach (var player in lineup.StartingLineup)
        {
            double weight = CalculateScoringWeight(player);
            weightedPlayers.Add((player, weight));
        }
        
        // Selecteer random speler met gewogen kans
        double totalWeight = weightedPlayers.Sum(w => w.Weight);
        double randomValue = Random.NextDouble() * totalWeight;
        
        double cumulative = 0;
        foreach (var weightedPlayer in weightedPlayers)
        {
            cumulative += weightedPlayer.Weight;
            if (randomValue <= cumulative)
                return weightedPlayer.Player;
        }
        
        return lineup.StartingLineup.First(); // Fallback
    }

    private double CalculateScoringWeight(LineupPlayer player)
    {
        double weight;
        
        // Basis gewicht op positie
        switch (player.PositionOnPitch)
        {
            case PlayerPosition.ST:
            case PlayerPosition.CF:
                weight = 2.0;
                break;
            case PlayerPosition.LW:
            case PlayerPosition.RW:
            case PlayerPosition.CAM:
                weight = 1.5;
                break;
            case PlayerPosition.LF:
            case PlayerPosition.RF:
                weight = 1.3;
                break;
            case PlayerPosition.CM:
            case PlayerPosition.LM:
            case PlayerPosition.RM:
                weight = 0.8;
                break;
            case PlayerPosition.CDM:
                weight = 0.3;
                break;
            default: // Verdedigers
                weight = 0.1;
                break;
        }
        
        // Stats multiplier
        double statsMultiplier = (player.Stats.Attacking * 0.4) + 
                                (player.Stats.Pace * 0.25) + 
                                (player.Stats.Dribbling * 0.2) + 
                                (player.Stats.Mental * 0.15);
        statsMultiplier /= 100; // Normalize
        
        return weight * (1.0 + statsMultiplier);
    }
    
    private class TeamStats
    {
        public double AttackRating { get; set; }
        public double DefenseRating { get; set; }
        public double MidfieldRating { get; set; }
        public double TeamChemistry { get; set; }
        public double MomentumBoost { get; set; }
        public bool IsHomeTeam { get; set; }
    }

    private enum TeamType { Home, Away }

    private TeamType DetermineTeamChance(TeamStats home, TeamStats away, int minute)
    {
        // Bepaal wie de kans krijgt op basis van middenveld controle
        double homeControl = home.MidfieldRating * (home.IsHomeTeam ? 1.1 : 1.0);
        double awayControl = away.MidfieldRating;
    
        double total = homeControl + awayControl;
        double homeProbability = homeControl / total;
    
        return Random.NextDouble() < homeProbability ? TeamType.Home : TeamType.Away;
    }

    private Random Random => new Random(Guid.NewGuid().GetHashCode());

    private string DetermineGoalType()
    {
        var types = new[] { "Open Play", "Open Play", "Open Play", "Counter Attack", "Set Piece", "Penalty" };
        return types[Random.Next(types.Length)];
    }
}