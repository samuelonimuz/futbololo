using Hattrick.Domain.Clubs;

namespace Hattrick.Application.Contracts.Data;

public class ClubData
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string ShieldUrl { get; init; }
    public required string LeagueId { get; init; }
    public required Tier Tier { get; init; }
    public string tShirtColor { get; set; } = string.Empty;
    public string StadiumName { get; set; } = string.Empty;
    public required int PlayerCount { get; init; }
    public required bool IsBackgroundClub { get; init; }
    public List<PlayerData>? Players { get; init; }
    public decimal Balance { get; init; }
    public decimal TransferBudget { get; init; }
    public decimal WageBudget { get; init; }
    public required string Currency { get; init; } 
    public string SeasonGoal { get; init; } = string.Empty;
}