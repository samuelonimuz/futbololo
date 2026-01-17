using Domaincrafters.Application;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Application.SquadDashboard;
using Hattrick.Application.SquadManagement;
using Hattrick.Infrastructure.WebApi.Controllers.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Hattrick.Infrastructure.WebApi.Controllers;


public sealed class FindPlayerByIdController
{
    public static async Task<Results<Ok<PlayerData>, NotFound, BadRequest>> Invoke(
        [FromRoute] string playerId,
        [FromServices] IUseCase<FindPlayerByIdInput, Task<PlayerData?>> useCase)
    {
        if (string.IsNullOrWhiteSpace(playerId))
            return TypedResults.BadRequest();

        var player = await useCase.Execute(new FindPlayerByIdInput(playerId));

        return player is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(player);
    }
}