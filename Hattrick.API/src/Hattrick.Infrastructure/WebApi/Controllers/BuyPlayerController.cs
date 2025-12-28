using System.ComponentModel.DataAnnotations;
using Hattrick.Application.Shared;
using Hattrick.Application.SquadDashboard;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public sealed record BuyPlayerBody
{
    [Required] public required int ContractMonths { get; init; }
    [Required] public required int NewShirtNumber { get; init; }
    public string Currency { get; init; } = "EUR";
}

public static class BuyPlayerController
{
    public static async Task<Results<Ok<BuyPlayerResult>, BadRequest, NotFound>> Invoke(
        [FromRoute] string managerId,
        [FromRoute] string playerId,
        [FromBody] BuyPlayerBody body,
        [FromServices] IUseCaseCustom<BuyPlayerInput, Task<BuyPlayerResult>> useCase,
        CancellationToken ct
    )
    {
        if (string.IsNullOrWhiteSpace(managerId) || string.IsNullOrWhiteSpace(playerId))
            return TypedResults.BadRequest();

        try
        {
            var result = await useCase.Execute(new BuyPlayerInput(
                BuyerManagerId: managerId,
                PlayerId: playerId,
                ContractMonths: body.ContractMonths,
                NewShirtNumber: body.NewShirtNumber,
                Currency: body.Currency
            ), ct);

            return TypedResults.Ok(result);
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