using Hattrick.Domain.Clubs;
using Hattrick.Domain.Matches;
using Hattrick.Domain.Matches.MatchEvents;
using Hattrick.Domain.Players;

namespace Hattrick.Domain.MatchEngine;

public class MatchEngine
{

    public MatchEngine()
    {
        
    }

    public List<MatchEvent> SimulateMatch(MatchId matchId, Club clubHome, Club clubAway)
    {
        // One RNG per match simulation to avoid correlations caused by re-seeding on every call
        var rng = CreateMatchRandom();

        var events = CreateInitialEvents(matchId, clubHome, clubAway);

        var state = InitializeMatchState(clubHome, clubAway);

        SimulateMinutes(matchId, clubHome, clubAway, events, state, rng);

        AddEndMatchEvent(matchId, events, state);

        return events;
    }

    // -----------------------
    // Simulation orchestration
    // -----------------------

    private static Random CreateMatchRandom() => new Random(Guid.NewGuid().GetHashCode());

    private static List<MatchEvent> CreateInitialEvents(MatchId matchId, Club clubHome, Club clubAway)
    {
        return new List<MatchEvent>
        {
            StartMatchEvent.Create(matchId, 0, clubHome.Name, clubAway.Name)
        };
    }

    private MatchState InitializeMatchState(Club clubHome, Club clubAway)
    {
        // Score bijhouden
        int homeScore = 0;
        int awayScore = 0;
        int homePossession = 0;
        int awayPossession = 0;

        // Bereken team ratings
        var homeTeamStats = CalculateTeamStats(clubHome.CurrentLineup!);
        var awayTeamStats = CalculateTeamStats(clubAway.CurrentLineup!);

        return new MatchState(
            homeScore,
            awayScore,
            homePossession,
            awayPossession,
            homeTeamStats,
            awayTeamStats
        );
    }

    private void SimulateMinutes(
        MatchId matchId,
        Club clubHome,
        Club clubAway,
        List<MatchEvent> events,
        MatchState state,
        Random rng)
    {
        // Simuleer de wedstrijd in intervallen (bijv. 90 intervallen voor 90 minuten)
        for (int minute = 1; minute <= MatchSimulationConfig.DurationMinutes; minute++)
        {
            AddMinuteEvent(matchId, events, minute);

            bool isHomeChance = DetermineChanceSide(state.HomeTeamStats, state.AwayTeamStats, minute, rng);

            UpdatePossession(state, isHomeChance);

            double goalProbability = ComputeGoalProbability(state, isHomeChance, minute);

            ApplyRandomFactor(ref goalProbability, rng);

            TryAddGoalEvent(matchId, minute, clubHome, clubAway, events, state, isHomeChance, goalProbability, rng);

            TryAddRandomNonGoalEvent(matchId, minute, clubHome, clubAway, events, rng);
        }
    }

    private static void AddMinuteEvent(MatchId matchId, List<MatchEvent> events, int minute)
    {
        events.Add(MinuteEvent.Create(matchId, minute));
    }

    private bool DetermineChanceSide(TeamStats homeTeamStats, TeamStats awayTeamStats, int minute, Random rng)
    {
        var chanceTeam = DetermineChanceTeam(homeTeamStats, awayTeamStats, minute, rng);
        return chanceTeam == TeamType.Home;
    }

    private static void UpdatePossession(MatchState state, bool isHomeChance)
    {
        _ = isHomeChance ? state.HomePossession++ : state.AwayPossession++;
    }

    private double ComputeGoalProbability(MatchState state, bool isHomeChance, int minute)
    {
        return CalculateGoalProbability(
            isHomeChance ? state.HomeTeamStats : state.AwayTeamStats,
            isHomeChance ? state.AwayTeamStats : state.HomeTeamStats,
            minute
        );
    }

    private static void ApplyRandomFactor(ref double goalProbability, Random rng)
    {
        // Voeg random factor toe (±20%)
        goalProbability *= (0.8 + (rng.NextDouble() * 0.4));
    }
    /* TODO / REFACTORING:
     * Long Parameter List
     * Future Improvement:
     * - Introduce a "Parameter Object" or "Context Object" (a class MatchContext)
     * to encapsulate these shared dependencies and pass that object instead to reduce signature
     * TryAddGoalEvent(MatchContext context, int minute, bool isHomeChance, double probability)
     */
    private void TryAddGoalEvent(
        MatchId matchId,
        int minute,
        Club clubHome,
        Club clubAway,
        List<MatchEvent> events,
        MatchState state,
        bool isHomeChance,
        double goalProbability,
        Random rng)
    {
        // Check of er een goal valt
        if (rng.NextDouble() < goalProbability)
        {
            AddGoal(matchId, minute, clubHome, clubAway, events, state, isHomeChance, rng);
        }
    }
    /* TODO / REFACTORING:
     * Long Parameter List
     * Future Improvement:
     * - Introduce a "Parameter Object" or "Context Object" (a class MatchContext)
     * to encapsulate these shared dependencies and pass that object instead to reduce signature
     * TryAddGoalEvent(MatchContext context, int minute, bool isHomeChance, double probability)
     */
    private void AddGoal(
        MatchId matchId,
        int minute,
        Club clubHome,
        Club clubAway,
        List<MatchEvent> events,
        MatchState state,
        bool isHomeChance,
        Random rng)
    {
        // Bepaal welke speler scoort
        var scoringTeam = isHomeChance ? clubHome : clubAway;
        var scorer = SelectScorer(scoringTeam.CurrentLineup!, rng);

        // Update score
        if (isHomeChance) state.HomeScore++;
        else state.AwayScore++;

        events.Add(GoalEvent.Create(
            matchId,
            minute,
            scorer.FullName,
            scoringTeam.Name
        ));

        ApplyMomentum(state.HomeTeamStats, state.AwayTeamStats, isHomeChance);
    }

    private static void ApplyMomentum(TeamStats homeTeamStats, TeamStats awayTeamStats, bool isHomeChance)
    {
        // Momentum effect: team dat scoort krijgt tijdelijk boost
        if (isHomeChance)
        {
            homeTeamStats.MomentumBoost = Math.Min(homeTeamStats.MomentumBoost + MatchSimulationConfig.MinAdditionHomeMomentumBoost, MatchSimulationConfig.MaxAdditionHomeMomentumBoost);
            awayTeamStats.MomentumBoost = Math.Max(awayTeamStats.MomentumBoost - MatchSimulationConfig.MinAdditionAwayMomentumBoost, MatchSimulationConfig.MaxAdditionAwayMomentumBoost);
        }
        else
        {
            awayTeamStats.MomentumBoost = Math.Min(awayTeamStats.MomentumBoost + MatchSimulationConfig.MinAdditionHomeMomentumBoost, MatchSimulationConfig.MaxAdditionHomeMomentumBoost);
            homeTeamStats.MomentumBoost = Math.Max(homeTeamStats.MomentumBoost - MatchSimulationConfig.MinAdditionAwayMomentumBoost, MatchSimulationConfig.MaxAdditionAwayMomentumBoost);
        }
    }

    private void TryAddRandomNonGoalEvent(
        MatchId matchId,
        int minute,
        Club clubHome,
        Club clubAway,
        List<MatchEvent> events,
        Random rng)
    {
        // Kleine kans op andere events (corners, gele kaarten, etc.)
        if (rng.NextDouble() < MatchSimulationConfig.RandomEventChance)
        {
            events.Add(GenerateRandomEvent(matchId, minute, clubHome, clubAway, rng)); // TODO if more events are added add them
        }
    }

    private void AddEndMatchEvent(MatchId matchId, List<MatchEvent> events, MatchState state)
    {
        // Einde wedstrijd
        double homePossessionProcent = Math.Round((double)state.HomePossession / MatchSimulationConfig.DurationMinutes * 100, 2);
        double awayPossessionProcent = Math.Round((double)state.AwayPossession / MatchSimulationConfig.DurationMinutes * 100, 2);

        events.Add(EndMatchEvent.Create(
            matchId,
            MatchSimulationConfig.DurationMinutes - 1,
            state.HomeScore,
            state.AwayScore,
            homePossessionProcent,
            awayPossessionProcent
        ));
    }

    // -----------------------
    // Events
    // -----------------------

    private MatchEvent GenerateRandomEvent(MatchId matchId, int minute, Club clubHome, Club clubAway, Random rng)
    {
        Club club = rng.Next(2) == 0 ? clubHome : clubAway;
        string playerName = club.CurrentLineup!.StartingLineup
            .ElementAt(rng.Next(club.CurrentLineup.StartingLineup.Count))
            .FullName;

        return YellowCardEvent.Create(matchId, minute, playerName, club.Name); // For now only yellow card event
    }

    // -----------------------
    // Team stats
    // -----------------------

    private TeamStats CalculateTeamStats(Lineup lineup)
    {
        var stats = new TeamStats();

        var goalkeepers = lineup.StartingLineup.Where(p => p.PositionOnPitch == PlayerPosition.GK);
        var defenders = lineup.StartingLineup.Where(p => IsDefender(p.PositionOnPitch));
        var midfielders = lineup.StartingLineup.Where(p => IsMidfielder(p.PositionOnPitch));
        var attackers = lineup.StartingLineup.Where(p => IsAttacker(p.PositionOnPitch));

        // Aanvalskracht: focus op aanvallers en aanvallende middenvelders
        stats.AttackRating = CalculateWeightedAverage(
            attackers.Select(p => (p.Stats.Attacking + p.Stats.Pace + p.Stats.Dribbling) / MatchSimulationConfig.AttackersStatDivisorForAttackRating),
            midfielders.Select(p => (p.Stats.Attacking + p.Stats.Passing) / MatchSimulationConfig.MidfieldersAttackStatDivisor), // Dit geeft Passing meer gewicht dan Attacking voor middenvelders
            weights: new[] { MatchSimulationConfig.AttackersWeightForAttackRating, MatchSimulationConfig.MidfieldersWeightForAttackRating } // Attackers are weighted 1.5x more than midfielders for attacking purposes.
        );

        // Verdedigingskracht: focus op verdedigers en keeper
        stats.DefenseRating = CalculateWeightedAverage(
            defenders.Select(p => (p.Stats.Defending + p.Stats.Mental + p.Stats.Pace) / MatchSimulationConfig.DefendersStatDivisorForDefenseRating),
            goalkeepers.Select(p => (p.Stats.Goalkeeping + p.Stats.Mental) / MatchSimulationConfig.GoalkeepersStatDivisorForDefenseRating), // Normaal gemiddelde
            weights: new[] { MatchSimulationConfig.DefendersWeightForDefenseRating, MatchSimulationConfig.GoalkeepersWeightForDefenseRating } // Goalkeeper > Defenders > (excluding other positions)
        );

        // Middenveld controle
        stats.MidfieldRating = CalculateWeightedAverage(
            midfielders.Select(p => (p.Stats.Passing + p.Stats.Dribbling + p.Stats.Mental) / MatchSimulationConfig.MidfieldersStatDivisorForMidfieldRating),
            defenders.Select(p => p.Stats.Passing * MatchSimulationConfig.DefendersPassingContributionFactorForMidfield), // Verdedigers dragen wel bij aan build-up, maar minder dan echte middenvelders
            weights: new[] { MatchSimulationConfig.MidfieldersWeightForMidfieldRating, MatchSimulationConfig.DefendersWeightForMidfieldRating } // Midfielders dictate the play, but defenders can also provide quality passes (build-up).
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
        if (goalkeeperCount != MatchSimulationConfig.RequiredGoalkeepers) bonus *= MatchSimulationConfig.WrongGoalkeeperCountPenalty; // Geen of te veel keepers
        if (defenderCount < MatchSimulationConfig.MinDefenders) bonus *= MatchSimulationConfig.TooFewDefendersPenalty;    // Te weinig verdedigers
        if (defenderCount > MatchSimulationConfig.MaxDefenders) bonus *= MatchSimulationConfig.TooManyDefendersPenalty;   // Te veel verdedigers
        if (midfielderCount < MatchSimulationConfig.MinMidfielders) bonus *= MatchSimulationConfig.TooFewMidfieldersPenalty; // Te weinig middenvelders
        if (attackerCount < MatchSimulationConfig.MinAttackers) bonus *= MatchSimulationConfig.TooFewAttackersPenalty;    // Geen aanvallers

        // Goede balans geeft bonus
        if (defenderCount >= MatchSimulationConfig.MinDefenders && defenderCount <= MatchSimulationConfig.MaxDefenders &&
            midfielderCount >= MatchSimulationConfig.MinMidfielders && midfielderCount <= MatchSimulationConfig.MaxMidfielders &&
            attackerCount >= MatchSimulationConfig.MinAttackers && attackerCount <= MatchSimulationConfig.MaxAttackers)
        {
            bonus *= MatchSimulationConfig.BalancedFormationBonus;
        }

        return bonus;
    }

    private double CalculateWeightedAverage(IEnumerable<double> primaryValues, IEnumerable<double> secondaryValues, double[] weights)
    {
        // Voorbeeld met AttackRating:
        // primaryValues = aanvallers ratings (gemiddelde van 3 stats)
        // secondaryValues = middenvelders ratings (gemiddelde van 2 stats)
        // weights = [1.5, 1.0]
        
        var primaryList = primaryValues.ToList();
        var secondaryList = secondaryValues.ToList();

        if (primaryList.Count == 0 && secondaryList.Count == 0)
            return 0;

        double primarySum = primaryList.Sum() * weights[0];
        double secondarySum = secondaryList.Sum() * weights[1];

        // Totale gewicht: aantal spelers × hun individuele positiegewicht
        // Dit zorgt dat een enkele aanvaller (gewicht 1.5) zwaarder telt dan een middenvelder (gewicht 1.0)
        double totalWeight = (primaryList.Count * weights[0]) + (secondaryList.Count * weights[1]);

        // Gewogen gemiddelde: som van gewogen waarden gedeeld door totale gewicht
        // NIET gedeeld door totaal aantal spelers, want posities hebben verschillende invloed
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

    // -----------------------
    // Goal probability
    // -----------------------

    private double CalculateGoalProbability(TeamStats attackingTeam, TeamStats defendingTeam, int minute)
    {
        // Basis kans
        double probability = MatchSimulationConfig.BaseProbability; // TODO fix config

        // Aanval vs Verdediging ratio
        double attackDefenseRatio = attackingTeam.AttackRating / (defendingTeam.DefenseRating + MatchSimulationConfig.DefenseRatingBuffer);
        probability *= attackDefenseRatio;

        // Middenveld voordeel
        double midfieldAdvantage = attackingTeam.MidfieldRating / (defendingTeam.MidfieldRating + MatchSimulationConfig.MidfieldRatingBuffer);
        probability *= (MatchSimulationConfig.MidfieldBaseFactor + (midfieldAdvantage * MatchSimulationConfig.MidfieldMaxBonus));

        // Team chemistry bonus
        probability *= (1.0 + attackingTeam.TeamChemistry);

        // Momentum effect
        probability *= (1.0 + attackingTeam.MomentumBoost);

        // Wedstrijd fase effecten
        probability *= GetMinuteFactor(minute);

        // Thuisspelersvoordeel (indien van toepassing)
        if (attackingTeam.IsHomeTeam)
            probability *= MatchSimulationConfig.HomeTeamAdvantage;

        // Zorg dat kans realistisch blijft
        return Math.Max(MatchSimulationConfig.MinProbability, Math.Min(probability, MatchSimulationConfig.MaxProbability));
    }

    private double GetMinuteFactor(int minute)
    {
        // Meer goals aan het begin en einde van de wedstrijd
        if (minute <= 15) return MatchSimulationConfig.MinuteFactors["First15"];  // Begin: iets minder
        if (minute <= 30) return MatchSimulationConfig.MinuteFactors["15to30"];  // Normaal
        if (minute <= 45) return MatchSimulationConfig.MinuteFactors["30to45"];  // Voor rust: iets meer
        if (minute <= 60) return MatchSimulationConfig.MinuteFactors["45to60"]; // Na rust: iets minder
        if (minute <= 75) return MatchSimulationConfig.MinuteFactors["60to75"];  // Normaal
        return MatchSimulationConfig.MinuteFactors["Last15"]; // Laatste 15 min: meeste goals!
    }

    // -----------------------
    // Scorer selection
    // -----------------------

    private LineupPlayer SelectScorer(Lineup lineup, Random rng)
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
        double randomValue = rng.NextDouble() * totalWeight;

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
                weight = MatchSimulationConfig.ST_CF_Weight;
                break;
            case PlayerPosition.LW:
            case PlayerPosition.RW:
            case PlayerPosition.CAM:
                weight = MatchSimulationConfig.LW_RW_CAM_Weight;
                break;
            case PlayerPosition.LF:
            case PlayerPosition.RF:
                weight = MatchSimulationConfig.LF_RF_Weight;
                break;
            case PlayerPosition.CM:
            case PlayerPosition.LM:
            case PlayerPosition.RM:
                weight = MatchSimulationConfig.CM_LM_RM_Weight;
                break;
            case PlayerPosition.CDM:
                weight = MatchSimulationConfig.CDM_Weight;
                break;
            default: // Verdedigers
                weight = MatchSimulationConfig.DefendersWeight;
                break;
        }

        // Stats multiplier
        double statsMultiplier = (player.Stats.Attacking * MatchSimulationConfig.AttackingStatWeightForScoring) +
                                (player.Stats.Pace * MatchSimulationConfig.PaceStatWeightForScoring) +
                                (player.Stats.Dribbling * MatchSimulationConfig.DribblingStatWeightForScoring) +
                                (player.Stats.Mental * MatchSimulationConfig.MentalStatWeightForScoring);
        statsMultiplier /= 100; // Normalize 0-1

        return weight * (1.0 + statsMultiplier);
    }

    // -----------------------
    // Chance team selection
    // -----------------------

    private enum TeamType { Home, Away }

    private TeamType DetermineChanceTeam(TeamStats home, TeamStats away, int minute, Random rng)
    {
        // Bepaal wie de kans krijgt op basis van middenveld controle
        double homeControl = home.MidfieldRating * (home.IsHomeTeam ? MatchSimulationConfig.HomeTeamAdvantage : 1.0);
        double awayControl = away.MidfieldRating;

        double total = homeControl + awayControl;
        double homeProbability = homeControl / total;

        return rng.NextDouble() < homeProbability ? TeamType.Home : TeamType.Away;
    }

    // -----------------------
    // Unused method kept (logic unchanged)
    // -----------------------

    private string DetermineGoalType(Random rng)
    {
        var types = new[] { "Open Play", "Open Play", "Open Play", "Counter Attack", "Set Piece", "Penalty" };
        return types[rng.Next(types.Length)];
    }

    // -----------------------
    // Internal types
    // -----------------------

    private sealed class TeamStats
    {
        public double AttackRating { get; set; }
        public double DefenseRating { get; set; }
        public double MidfieldRating { get; set; }
        public double TeamChemistry { get; set; }
        public double MomentumBoost { get; set; }
        public bool IsHomeTeam { get; set; }
    }

    private sealed class MatchState
    {
        public MatchState(
            int homeScore,
            int awayScore,
            int homePossession,
            int awayPossession,
            TeamStats homeTeamStats,
            TeamStats awayTeamStats)
        {
            HomeScore = homeScore;
            AwayScore = awayScore;
            HomePossession = homePossession;
            AwayPossession = awayPossession;
            HomeTeamStats = homeTeamStats;
            AwayTeamStats = awayTeamStats;
        }

        public int HomeScore { get; set; }
        public int AwayScore { get; set; }

        public int HomePossession { get; set; }
        public int AwayPossession { get; set; }

        public TeamStats HomeTeamStats { get; }
        public TeamStats AwayTeamStats { get; }
    }
}
