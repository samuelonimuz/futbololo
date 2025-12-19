namespace Hattrick.Infrastructure.WebApi.Controllers.Responses;

public record MatchResponse
{
    public string Id { get; init; }
    public string HomeClubId { get; init; }
    public string HomeClubName { get; init; }
    public string AwayClubId { get; init; }
    public string AwayClubName { get; init; }
    public bool IsPlayed { get; init; }
    public int HomeGoals { get; init; }
    public int AwayGoals { get; init; }
    public int RoundNumber { get; init; }
}