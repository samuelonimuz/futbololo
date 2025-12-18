namespace Hattrick.Application.Contracts.Data;

public sealed record LeagueData(
    string Id,
    string Name,
    string ShortName,
    string CountryName,
    string CountryCode,
    string FlagUrl,
    string DifficultyLevel,
    string Type,
    int MaxTeams,
    int PromotionSlots,
    int RelegationSlots
);