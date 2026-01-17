using Hattrick.Application.Shared;
using Hattrick.Application.SquadDashboard;
using Hattrick.Application.SquadDashboard.Contracts;
using Hattrick.Application.SquadManagement;
using Hattrick.Infrastructure.WebApi.Controllers.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public record RenewPlayerContractRequest(
    string ManagerId,
    int NewContractDurationInMonths
    );

public class RenewPlayerContractController
{
    public static async Task<Ok<RenewPlayerContractResponse>> Invoke(
        [FromBody] RenewPlayerContractRequest body,
        [FromRoute] string playerId,
        [FromServices] IUseCaseCustom<RenewPlayerContractInput, Task<RenewPlayerContractResult>> renewPlayerContractUseCase,
        [FromServices] ILogger<RenewPlayerContractController> logger,
        CancellationToken ct
        )
    {
        var input = new RenewPlayerContractInput(
            body.ManagerId,
            playerId,
            body.NewContractDurationInMonths
            );
        
        logger.LogInformation("Received request to renew player contract for PlayerId: {PlayerId} by ManagerId: {ManagerId}",
            input.PlayerId, input.ManagerId);
        var response = await renewPlayerContractUseCase.Execute(input);
        
        return TypedResults.Ok(BuildResponse(response));
    }
    
    private static RenewPlayerContractResponse BuildResponse(RenewPlayerContractResult result)
    {
        return new RenewPlayerContractResponse(result.NewWageBudget,
            new PlayerResponse(
                Id: result.Player.Id,
                FullName: result.Player.Information.FullName,
                FaceUrl: result.Player.Information.FaceUrl,
                DateOfBirth: result.Player.Information.DateOfBirth,
                Age: result.Player.Age,
                TrainingLevel: result.Player.TrainingLevel,
                Nationality: (result.Player.Information.Nationality != null 
                    ? new CountryResponse(
                        Name: result.Player.Information.Nationality.Name,
                        IsoCode: result.Player.Information.Nationality.IsoCode,
                        FlagUrl: result.Player.Information.Nationality.FlagUrl)
                    : null)!,
                HeightCm: result.Player.Information.HeightCm,
                WeightKg: result.Player.Information.WeightKg,
                PreferredFoot: result.Player.Information.PreferredFoot.ToString(),
                NaturalPosition: result.Player.Information.NaturalPosition.ToString(),
                SecondaryPosition: result.Player.Information.SecondaryPosition?.ToString(),
                CurrentClubId: result.Player.CurrentClubId ?? "",
                OverallRating: result.Player.OverallRating,
                ContractDurationSeasons: result.Player.ContractDurationSeasons,
                ContractStart: result.Player.ContractStart,
                ContractEnd: result.Player.ContractEnd,
                IsOnTransferList: result.Player.IsOnTransferList,
                MarketValue: result.Player.MarketValueAmount,
                ShirtNumber: result.Player.ShirtNumber,
                Titles: result.Player.Titles ?? new List<string>(),
                Stats: new PlayerStatsResponse(
                    Attacking: result.Player.Stats!.Attacking,
                    Defending: result.Player.Stats.Defending,
                    Passing: result.Player.Stats.Passing,
                    Dribbling: result.Player.Stats.Dribbling,
                    Pace: result.Player.Stats.Pace,
                    Stamina: result.Player.Stats.Stamina,
                    Goalkeeping: result.Player.Stats.Goalkeeping,
                    Mental: result.Player.Stats.Mental
                )
            )
        );
    }
}