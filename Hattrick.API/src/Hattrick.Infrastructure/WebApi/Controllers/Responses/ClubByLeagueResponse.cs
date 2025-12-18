namespace Hattrick.Infrastructure.WebApi.Controllers.Responses;

public sealed record ClubByLeagueResponse(
    string Id,
    string Name,
    string ShieldUrl,
    string LeagueId,
    string Tier,
    string tShirtColor,
    string StadiumName,
    int PlayerCount,
    bool IsBackgroundClub
);