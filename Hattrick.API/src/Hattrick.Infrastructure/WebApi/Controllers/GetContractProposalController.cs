using Hattrick.Application.Contracts.Ports;
using Hattrick.Infrastructure.WebApi.Controllers.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public static class GetContractProposalController
{
    
    public static async Task<Results<Ok<ContractProposalResponse>, NotFound, BadRequest>> Invoke(
        [FromRoute] string clubId,
        [FromServices] IGetContractProposalQuery query,
        CancellationToken ct
    )
    {
        if (string.IsNullOrWhiteSpace(clubId))
            return TypedResults.BadRequest();

        var proposal = await query.Fetch(clubId, ct);
        if (proposal is null)
            return TypedResults.NotFound();

        var response = new ContractProposalResponse(
            proposal.ClubId,
            proposal.LeagueId,
            proposal.ClubName,
            proposal.StadiumName,
            proposal.ShieldUrl,
            proposal.Tier.ToString(),
            proposal.TransferBudget,
            proposal.WageBudget,
            proposal.SeasonGoal
        );

        return TypedResults.Ok(response);
    }
}