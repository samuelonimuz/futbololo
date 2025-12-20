namespace Hattrick.Infrastructure.WebApi.Controllers.Responses;

public sealed record ContractProposalResponse(
    string ClubId,
    string LeagueId,
    string ClubName,
    string StadiumName,
    string ShieldUrl,
    string Tier,
    decimal TransferBudget,
    decimal WageBudget,
    string SeasonGoal
);