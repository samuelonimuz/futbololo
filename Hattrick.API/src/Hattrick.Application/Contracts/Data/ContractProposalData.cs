using Hattrick.Domain.Clubs;

namespace Hattrick.Application.Contracts.Data;

public  record ContractProposalData
{
    public required string ClubId { get; init; }
    public required string LeagueId { get; init; }
    public required string ClubName { get; init; }
    public required string StadiumName { get; init; }
    public required string ShieldUrl { get; init; }
    public required Tier Tier { get; init; }
    public required decimal Balance { get; init; } 
    public required decimal TransferBudget { get; init; }
    public required decimal WageBudget { get; init; }
    public required string Currency { get; init; }
    public required string SeasonGoal { get; init; }
}