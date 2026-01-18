namespace Hattrick.Domain.MatchEngine;

public static class MatchSimulationConfig
{
    // will be used to scale various probabilities in the future
    public static int DurationMinutes { get; set; } = 90;
    public static double RandomEventChance { get; set; } = 0.03;
    
    
    // Goal probability
    public static double BaseProbability { get;  } = 0.025; // 2.5%
    public static double DefenseRatingBuffer { get; } = 20.0;
    public static double MidfieldRatingBuffer { get;  } = 10.0;
    public static double MidfieldBaseFactor { get;  } = 0.8;
    public static double MidfieldMaxBonus { get;  } = 0.4;
    public static double HomeTeamAdvantage { get;  } = 1.1; // 10%
    public static double MinProbability { get;  } = 0.005; // 0.5%
    public static double MaxProbability { get;  } = 0.08; // 8%
    
    // Minuut factors voor verschillende wedstrijdfases
    public static Dictionary<string, double> MinuteFactors { get; } = new()
    {
        ["First15"] = 0.9,
        ["15to30"] = 1.0,
        ["30to45"] = 1.1,
        ["45to60"] = 0.9,
        ["60to75"] = 1.0,
        ["Last15"] = 1.3
    };
    
    // Momementum boost
    public static double MinAdditionHomeMomentumBoost { get;  } = 0.1;
    public static double MaxAdditionHomeMomentumBoost { get;  } = 0.3;
    public static double MinAdditionAwayMomentumBoost { get;  } = 0.05;
    public static double MaxAdditionAwayMomentumBoost { get;  } = -0.2;
    
    // Formation/chemistry bonus
    public static int RequiredGoalkeepers { get; } = 1;
    public static int MinDefenders { get; } = 3;
    public static int MaxDefenders { get; } = 5;
    public static int MinMidfielders { get; } = 2;
    public static int MaxMidfielders { get; } = 5;
    public static int MinAttackers { get; } = 1;
    public static int MaxAttackers { get; } = 3;
    
    // Formation penalty multipliers (0.0-1.0)
    public static double WrongGoalkeeperCountPenalty { get; } = 0.8;    // 20% penalty
    public static double TooFewDefendersPenalty { get; } = 0.9;         // 10% penalty
    public static double TooManyDefendersPenalty { get; } = 0.95;       // 5% penalty
    public static double TooFewMidfieldersPenalty { get; } = 0.85;      // 15% penalty
    public static double TooFewAttackersPenalty { get; } = 0.8;         // 20% penalty
    
    // Formation bonus multiplier (for balanced formations)
    public static double BalancedFormationBonus { get; } = 1.1;
    
    
    // TEAM RATING CALCULATION - POSITION GROUP WEIGHTS
    // Attack Rating weights
    public static double AttackersWeightForAttackRating { get; } = 1.5;
    public static double MidfieldersWeightForAttackRating { get; } = 1.0;
    
    // Defense Rating weights  
    public static double DefendersWeightForDefenseRating { get; } = 1.2;
    public static double GoalkeepersWeightForDefenseRating { get; } = 1.5;
    
    // Midfield Rating weights
    public static double MidfieldersWeightForMidfieldRating { get; } = 1.3;
    public static double DefendersWeightForMidfieldRating { get; } = 0.7;// 10% bonus
    
    
    // STAT CALCULATION DIVISORS & FACTORS
    // Attack Rating divisors
    public static double AttackersStatDivisorForAttackRating { get; } = 3.0;
    public static double MidfieldersAttackStatDivisor { get; } = 2.5;
    
    // Defense Rating divisors
    public static double DefendersStatDivisorForDefenseRating { get; } = 3.0;
    public static double GoalkeepersStatDivisorForDefenseRating { get; } = 2.0;
    
    // Midfield Rating divisors & factors
    public static double MidfieldersStatDivisorForMidfieldRating { get; } = 3.0;
    public static double DefendersPassingContributionFactorForMidfield { get; } = 0.7;
    
    
    // Scoring Weights Based On Position
    public static double ST_CF_Weight { get; } = 2.0;
    public static double LW_RW_CAM_Weight { get; } = 1.5;
    public static double LF_RF_Weight { get; } = 1.3;
    public static double CM_LM_RM_Weight { get; } = 0.8;
    public static double CDM_Weight { get; } = 0.3;
    public static double DefendersWeight { get; } = 0.1;
    
    // Individual stat weights for scoring probability
    public static double AttackingStatWeightForScoring { get; } = 0.4;   // 40% - most important for scoring
    public static double PaceStatWeightForScoring { get; } = 0.25;       // 25% - second most important
    public static double DribblingStatWeightForScoring { get; } = 0.2;   // 20% - third most important
    public static double MentalStatWeightForScoring { get; } = 0.15;     // 15% - least important
    
}