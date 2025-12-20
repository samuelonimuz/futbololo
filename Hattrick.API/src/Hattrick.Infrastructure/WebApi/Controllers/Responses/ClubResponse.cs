namespace Hattrick.Infrastructure.WebApi.Controllers.Responses;

public record ClubResponse(
    string? Id,
    string? Name,
    string? ShieldUrl,
    string? LeagueId,
    string? Tier,
    string? TShirtColor,
    string? StadiumName,
    int PlayerCount,
    bool IsBackgroundClub,
    List<PlayerResponse>? Players,
    decimal TransferBudget,
    decimal WageBudget,
    string? SeasonGoal,
    ClubFinancesResponse? Finances
);
