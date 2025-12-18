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
        
        // Bepaal basiskans op goal per 'tijdseenheid'
        double baseGoalChance = 0.025; // 2.5% kans per interval TODO: zet in config
        
        // Simuleer de wedstrijd in intervallen (bijv. 90 intervallen voor 90 minuten)
        for (int minute = 1; minute <= _config.DurationMinutes; minute++)
        {
            events.Add(MinuteEvent.Create(matchId, minute));
            
            // Bepaal welke team een kans krijgt
            var chanceTeam = DetermineChanceTeam(homeTeamStats, awayTeamStats, minute);
            bool isHomeChance = chanceTeam == TeamType.Home;
            
            _ = isHomeChance ? homePossession++ : awayPossession++;
            
            // Bereken kans op goal voor deze kans
            double goalProbability = CalculateGoalProbability(
                isHomeChance ? homeTeamStats : awayTeamStats,
                isHomeChance ? awayTeamStats : homeTeamStats,
                minute
            );
            
            // Voeg random factor toe (±20%)
            goalProbability *= (0.8 + (Random.NextDouble() * 0.4));
            
            // Check of er een goal valt
            if (Random.NextDouble() < goalProbability)
            {
                // Bepaal welke speler scoort
                var scoringTeam = isHomeChance ? clubHome : clubAway;
                var scoringTeamStats = isHomeChance ? homeTeamStats : awayTeamStats;
                var scorer = SelectScorer(scoringTeam.CurrentLineup!);
                
                // Update score
                if (isHomeChance) homeScore++;
                else awayScore++;
                
                events.Add(GoalEvent.Create(
                    matchId,
                    minute,
                    scorer.FullName,
                    scoringTeam.Name
                ));
                
                // Momentum effect: team dat scoort krijgt tijdelijk boost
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
            
            // Kleine kans op andere events (corners, gele kaarten, etc.)
            if (Random.NextDouble() < 0.03) // 3% kans per interval
            {
                events.Add(GenerateRandomEvent(matchId, minute, clubHome, clubAway)); // TODO if more events are added add them
            }
        }
        
        // Einde wedstrijd
        double homePossessionProcent = Math.Round((double)homePossession / _config.DurationMinutes * 100, 2);
        double awayPossessionProcent = Math.Round((double)awayPossession / _config.DurationMinutes * 100, 2);
        events.Add(EndMatchEvent.Create(matchId, _config.DurationMinutes, homeScore, awayScore, homePossessionProcent, awayPossessionProcent)); // TODO add ball possession stat
        
        return events;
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
        // Controleer of opstelling logisch is
        int goalkeeperCount = lineup.StartingLineup.Count(p => p.PositionOnPitch == PlayerPosition.GK);
        int defenderCount = lineup.StartingLineup.Count(p => IsDefender(p.PositionOnPitch));
        int midfielderCount = lineup.StartingLineup.Count(p => IsMidfielder(p.PositionOnPitch));
        int attackerCount = lineup.StartingLineup.Count(p => IsAttacker(p.PositionOnPitch));
    
        double bonus = 1.0;
    
        // Te weinig/middel spelers geeft penalty
        if (goalkeeperCount != 1) bonus *= 0.8; // Geen of te veel keepers
        if (defenderCount < 3) bonus *= 0.9;    // Te weinig verdedigers
        if (defenderCount > 5) bonus *= 0.95;   // Te veel verdedigers
        if (midfielderCount < 2) bonus *= 0.85; // Te weinig middenvelders
        if (attackerCount < 1) bonus *= 0.8;    // Geen aanvallers
    
        // Goede balans geeft bonus
        if (defenderCount >= 3 && defenderCount <= 5 && 
            midfielderCount >= 3 && midfielderCount <= 5 &&
            attackerCount >= 1 && attackerCount <= 3)
        {
            bonus *= 1.1;
        }
    
        return bonus;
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
        return position == PlayerPosition.CB || position == PlayerPosition.LB || 
               position == PlayerPosition.RB || position == PlayerPosition.LWB || 
               position == PlayerPosition.RWB;
    }

    private bool IsMidfielder(PlayerPosition position)
    {
        return position == PlayerPosition.CDM || position == PlayerPosition.CM || 
               position == PlayerPosition.CAM || position == PlayerPosition.LM || 
               position == PlayerPosition.RM;
    }

    private bool IsAttacker(PlayerPosition position)
    {
        return position == PlayerPosition.LW || position == PlayerPosition.RW || 
               position == PlayerPosition.CF || position == PlayerPosition.ST || 
               position == PlayerPosition.LF || position == PlayerPosition.RF;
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
        double weight = 0;
        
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

    private TeamType DetermineChanceTeam(TeamStats home, TeamStats away, int minute)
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