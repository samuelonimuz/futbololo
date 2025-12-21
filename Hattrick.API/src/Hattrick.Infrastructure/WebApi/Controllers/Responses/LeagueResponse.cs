namespace Hattrick.Infrastructure.WebApi.Controllers.Responses;

public record LeagueResponse
(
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