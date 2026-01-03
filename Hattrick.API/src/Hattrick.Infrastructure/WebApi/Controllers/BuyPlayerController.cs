using System.ComponentModel.DataAnnotations;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Application.Shared;
using Hattrick.Application.SquadDashboard;
using Hattrick.Infrastructure.WebApi.Controllers.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public sealed record BuyPlayerBody
{
    [Required] public required int ContractDuration { get; init; }
    [Required] public required int NewShirtNumber { get; init; }
}


public static class BuyPlayerController
{
    public static async Task<Results<Ok<TransferDealResponse>, BadRequest, NotFound>> Invoke(
        [FromRoute] string managerId,
        [FromRoute] string playerId,
        [FromBody] BuyPlayerBody body,
        [FromServices] IUseCaseCustom<BuyPlayerInput, Task<BuyPlayerResult>> buyPlayerUseCase,
        [FromServices] IFindPlayerByIdQuery findPlayerByIdQuery,
        [FromServices] IFindClubByIdQuery findClubByIdQuery,
        CancellationToken ct
    )
    {
        if (string.IsNullOrWhiteSpace(managerId) || string.IsNullOrWhiteSpace(playerId))
            return TypedResults.BadRequest();

        if (body.ContractDuration <= 0 || body.NewShirtNumber is < 1 or > 99)
            return TypedResults.BadRequest();

        try
        {
            // Snapshot BEFORE (so we can return before/after budgets)
            var playerBefore = await findPlayerByIdQuery.Fetch(playerId);
            if (playerBefore is null) return TypedResults.NotFound();

            var fromClubBefore = await findClubByIdQuery.Fetch(playerBefore.CurrentClubId);
            if (fromClubBefore is null) return TypedResults.NotFound();

            // Execute buy use case (this does the actual transfer + budgets update)
            var result = await buyPlayerUseCase.Execute(
                new BuyPlayerInput(
                    BuyerManagerId: managerId,
                    PlayerId: playerId,
                    ContractSeasons: body.ContractDuration,
                    NewShirtNumber: body.NewShirtNumber
                    ),
                ct
            );

            // Snapshot AFTER
            var playerAfter = await findPlayerByIdQuery.Fetch(playerId);
            if (playerAfter is null) return TypedResults.NotFound();

            var toClubAfter = await findClubByIdQuery.Fetch(result.ToClubId);
            if (toClubAfter is null) return TypedResults.NotFound();

            var fromClubAfter = await findClubByIdQuery.Fetch(result.FromClubId);
            if (fromClubAfter is null) return TypedResults.NotFound();

            // Build response objects
            var playerResponse = new TransferPlayerResponse(
                Id: playerAfter.Id,
                FullName: playerAfter.FullName,
                Age: CalculateAge(playerAfter.DateOfBirth),
                Position: playerAfter.NaturalPosition.ToString(),
                OverallRating: playerAfter.OverallRating,
                FaceUrl: playerAfter.FaceUrl,
                CurrentClubId: toClubAfter.Id,
                CurrentClubName: toClubAfter.Name,
                MarketValueAmount: playerAfter.MarketValueAmount,
                MarketValueCurrency: playerAfter.MarketValueCurrency   
            );

            var fromClubResponse = new TransferClubInfoResponse(
                ClubId: fromClubAfter.Id,
                ClubName: fromClubAfter.Name,
                ShieldUrl: fromClubAfter.ShieldUrl
            );

            var toClubResponse = new TransferClubInfoResponse(
                ClubId: toClubAfter.Id,
                ClubName: toClubAfter.Name,
                ShieldUrl: toClubAfter.ShieldUrl
            );

            // Budgets
            var buyerBudgetResponse = new TransferBudgetChangeResponse(
                Before: toClubAfter.TransferBudget,                // after snapshot only has "after"
                After: result.BuyerTransferBudgetAfter,
                Currency: result.FeeCurrency
            );



            var dealResponse = new TransferDealResponse(
                Player: playerResponse,
                FromClub: fromClubResponse,
                ToClub: toClubResponse,
                ContractMonths: body.ContractDuration,
                BuyerBudget: buyerBudgetResponse
            );

            return TypedResults.Ok(dealResponse);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not found", StringComparison.OrdinalIgnoreCase))
        {
            return TypedResults.NotFound();
        }
        catch (ArgumentException)
        {
            return TypedResults.BadRequest();
        }
        catch
        {
            return TypedResults.BadRequest();
        }
    }

    private static int CalculateAge(DateOnly dob)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var age = today.Year - dob.Year;
        if (dob > today.AddYears(-age)) age--;
        return age;
    }
}