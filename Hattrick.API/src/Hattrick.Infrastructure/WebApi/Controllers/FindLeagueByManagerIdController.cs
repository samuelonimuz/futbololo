using Domaincrafters.Application;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.World;
using Hattrick.Infrastructure.WebApi.Controllers.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public class FindLeagueByManagerIdController
{
    public static async Task<Results<Ok<LeagueResponse>, BadRequest<string>>> Invoke(
        [FromRoute] string managerId,
        [FromServices] IUseCase<AddFindLeagueByManagerIdInput, Task<LeagueData?>> useCase,
        [FromServices] ILogger<FindLeagueByManagerIdController> logger
        )
    {
        logger.LogInformation("FindLeagueByIdController.Invoke");
        
        AddFindLeagueByManagerIdInput input = new AddFindLeagueByManagerIdInput(managerId);

        LeagueData? data = await useCase.Execute(input);
        if (data == null) return TypedResults.BadRequest($"No league found with id {input.ManagerId}");
        
        return TypedResults.Ok(BuildResponse(data));
    }

    private static LeagueResponse BuildResponse(LeagueData data)
    {
        return new LeagueResponse(
            data.Id,
            data.Name,
            data.ShortName,
            data.CountryName,
            data.CountryCode,
            data.FlagUrl,
            data.DifficultyLevel,
            data.Type,
            data.MaxTeams,
            data.PromotionSlots,
            data.RelegationSlots);
    }
}