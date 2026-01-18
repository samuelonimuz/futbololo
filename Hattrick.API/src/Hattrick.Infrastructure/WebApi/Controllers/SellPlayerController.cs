using Hattrick.Application.Shared;
using Hattrick.Application.SquadDashboard;
using Hattrick.Application.SquadManagement;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public static class SellPlayerController
{
    public static async Task<Results<NoContent, BadRequest, NotFound>> Invoke(
        [FromRoute] string managerId,
        [FromRoute] string playerId,
        [FromServices] IUseCaseCustom<SellPlayerInput, Task> useCase,
        CancellationToken ct
    )
    {
        if (string.IsNullOrWhiteSpace(managerId) || string.IsNullOrWhiteSpace(playerId))
            return TypedResults.BadRequest();

        try
        {
            await useCase.Execute(new SellPlayerInput(managerId, playerId), ct);
            return TypedResults.NoContent();
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not found", StringComparison.OrdinalIgnoreCase))
        {
            return TypedResults.NotFound();
        }
        catch
        {
            return TypedResults.BadRequest();
        }
    }
}
    
