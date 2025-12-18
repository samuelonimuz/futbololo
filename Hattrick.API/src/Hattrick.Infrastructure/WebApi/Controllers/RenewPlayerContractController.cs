using Hattrick.Application.Shared;
using Hattrick.Application.SquadDashboard;
using Hattrick.Application.SquadDashboard.Contracts;
using Hattrick.Infrastructure.WebApi.Controllers.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public record RenewPlayerContractRequest(
    string ManagerId,
    string PlayerId,
    int NewContractDurationInMonths
    );

public class RenewPlayerContractController
{
    public static async Task<Ok<RenewPlayerContractResponse>> Invoke(
        [FromBody] RenewPlayerContractRequest body,
        [FromServices] IUseCaseCustom<RenewPlayerContractInput, Task<RenewPlayerContractResult>> renewPlayerContractUseCase,
        CancellationToken ct
        )
    {
        var input = new RenewPlayerContractInput(
            body.ManagerId,
            body.PlayerId,
            body.NewContractDurationInMonths
            );
        
        var response = await renewPlayerContractUseCase.Execute(input);
        
        return TypedResults.Ok(BuildResponse(response));
    }
    
    private static RenewPlayerContractResponse BuildResponse(RenewPlayerContractResult result)
    {
        return new RenewPlayerContractResponse(
            new PlayerResponse(result.Player.FullName,
            result.Player.NaturalPosition.ToString(),
            result.Player.Age,
            result.Player.OverallRating,
            result.Player.OverallRating,
            result.Player.Stats.Attacking,
            result.Player.Stats.Defending,
            result.Player.ContractStart,
            result.Player.ContractEnd
        ));
    }
}