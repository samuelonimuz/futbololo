namespace Hattrick.Application.Contracts.Data;

public class MatchData
{
    public string Id { get; init; } = string.Empty;
    public string HomeClubId { get; init; } = string.Empty;
    public string HomeClubName { get; init; } = string.Empty;
    public string AwayClubId { get; init; } = string.Empty;
    public string AwayClubName { get; init; } = string.Empty;
    public bool IsPlayed { get; init; }
    public int HomeGoals { get; init; }
    public int AwayGoals { get; init; }
    public int RoundNumber { get; init; }
}