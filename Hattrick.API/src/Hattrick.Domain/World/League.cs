using Domaincrafters.Domain;

namespace Hattrick.Domain.World;

public sealed class LeagueId(string? id = "") : UuidEntityId(id)
{
    public static LeagueId create() => new LeagueId(Guid.NewGuid().ToString());
}

public enum LeagueType
{
    League = 0,   // normal round-robin league
    Cup    = 1    // for future cups if you want
}

public enum DifficultyLevel
{
    Easy = 0,
    Medium = 1,
    Hard = 2
}

public class League : Entity<LeagueId>
{
    /// Display name: "Premier League", "LaLiga", ...
    public string Name { get; private set; }

    /// Short code: "ENG1", "ESP1", "BEL1", ...
    public string ShortName { get; private set; }

    /// FK → Country (England, Spain, etc.)
    public CountryId CountryId { get; private set; }
    public Country Country { get; private set; }
    
    public DifficultyLevel DifficultyLevel { get; private set; }
    /// League vs Cup (future proof)
    public LeagueType Type { get; private set; }

    /// Max number of clubs the league supports (for you: always 10)
    public int MaxTeams { get; private set; }

    /// How many go up from this league (for now 0 – you have no real promotion)
    public int PromotionSlots { get; private set; }

    /// How many go down / get “relegation penalty” (you use 2: positions 9 & 10) 
    public int RelegationSlots { get; private set; }
    
    public League(
        LeagueId id,
        string name,
        string shortName,
        CountryId countryId,
        DifficultyLevel difficultyLevel,
        LeagueType type,
        int maxTeams,
        int promotionSlots,
        int relegationSlots) : base(id)
    {
        Name = name;
        ShortName = shortName;
        CountryId = countryId;
        DifficultyLevel = difficultyLevel;
        Type = type;
        MaxTeams = maxTeams;
        PromotionSlots = promotionSlots;
        RelegationSlots = relegationSlots;
    }

    /// Factory for normal usage (IDs inside)
    public static League Create(
        string name,
        string shortName,
        CountryId countryId,
        DifficultyLevel difficultyLevel,
        LeagueType type,
        int maxTeams,
        int promotionSlots,
        int relegationSlots)
    {
        League newLeague = new (
            LeagueId.create(),
            name,
            shortName,
            countryId,
            difficultyLevel,
            type,
            maxTeams,
            promotionSlots,
            relegationSlots);

        newLeague.ValidateState();
        return newLeague;
    }

    public override void ValidateState()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("League name cannot be empty.", nameof(Name));

        if (string.IsNullOrWhiteSpace(ShortName))
            throw new ArgumentException("League short name cannot be empty.", nameof(ShortName));

        if (ShortName.Length > 10)
            throw new ArgumentException("League short name cannot exceed 10 characters.", nameof(ShortName));

        if (CountryId is null)
            throw new ArgumentException("CountryId is required.", nameof(CountryId));

        if (DifficultyLevel < DifficultyLevel.Easy || DifficultyLevel > DifficultyLevel.Hard)
            throw new ArgumentException("Invalid DifficultyLevel value.", nameof(DifficultyLevel));

        if (MaxTeams <= 0)
            throw new ArgumentException("MaxTeams must be greater than 0.", nameof(MaxTeams));

        if (PromotionSlots < 0)
            throw new ArgumentException("PromotionSlots cannot be negative.", nameof(PromotionSlots));

        if (RelegationSlots < 0)
            throw new ArgumentException("RelegationSlots cannot be negative.", nameof(RelegationSlots));

        if (PromotionSlots + RelegationSlots > MaxTeams)
            throw new ArgumentException("Sum of promotion and relegation slots cannot exceed MaxTeams.", nameof(PromotionSlots));
    }
}