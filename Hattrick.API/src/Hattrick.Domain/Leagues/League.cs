using System.Diagnostics.CodeAnalysis;
using Domaincrafters.Domain;
using Hattrick.Domain.Shared;

namespace Hattrick.Domain.Leagues;

public sealed class LeagueId(string? id = "") : UuidEntityId(id)
{
    public static LeagueId Create(string id = "") => new LeagueId(id);
}

public enum LeagueType
{
    League = 0,
    Cup    = 1
}

public enum DifficultyLevel
{
    Easy = 0,
    Medium = 1,
    Hard = 2
}

public class League : Entity<LeagueId>
{
    public string Name { get; private set; }
    public string ShortName { get; private set; }
    public Country Country { get; private set; }
    
    public DifficultyLevel DifficultyLevel { get; private set; }
    public LeagueType Type { get; private set; }

    public int MaxTeams { get; private set; }

    public int PromotionSlots { get; private set; }

    public int RelegationSlots { get; private set; }

    [ExcludeFromCodeCoverage]
    private League() : base(default!)
    {
    }

    private League(
        LeagueId id,
        string name,
        string shortName,
        Country country,
        DifficultyLevel difficultyLevel,
        LeagueType type,
        int maxTeams,
        int promotionSlots,
        int relegationSlots) : base(id)
    {
        Name = name;
        ShortName = shortName;
        Country = country;
        DifficultyLevel = difficultyLevel;
        Type = type;
        MaxTeams = maxTeams;
        PromotionSlots = promotionSlots;
        RelegationSlots = relegationSlots;
    }

    public static League Create(
        string name,
        string shortName,
        Country country,
        DifficultyLevel difficultyLevel,
        LeagueType type,
        int maxTeams,
        int promotionSlots,
        int relegationSlots)
    {
        League newLeague = new (
            LeagueId.Create(),
            name,
            shortName,
            country,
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

        if (Country is null)
            throw new ArgumentException("Country is required.", nameof(Country));

        if (DifficultyLevel < DifficultyLevel.Easy || DifficultyLevel > DifficultyLevel.Hard)
            throw new ArgumentException("Invalid DifficultyLevel value.", nameof(DifficultyLevel));

        if (MaxTeams < 2) 
            throw new ArgumentException("League must have at least 2 teams.", nameof(MaxTeams));

        if (PromotionSlots < 0)
            throw new ArgumentException("PromotionSlots cannot be negative.", nameof(PromotionSlots));

        if (RelegationSlots < 0)
            throw new ArgumentException("RelegationSlots cannot be negative.", nameof(RelegationSlots));

        if (PromotionSlots + RelegationSlots > MaxTeams)
            throw new ArgumentException("Sum of promotion and relegation slots cannot exceed MaxTeams.", nameof(PromotionSlots));
        
        if (!Enum.IsDefined(typeof(LeagueType), Type))
            throw new ArgumentException("Invalid LeagueType value.", nameof(Type));
    }
}