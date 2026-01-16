using System.ComponentModel.DataAnnotations;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Application.Shared;
using Hattrick.Application.SquadDashboard;
using Hattrick.Application.SquadManagement;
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
    public static async Task<Results<Ok<TransferDealResponse>, BadRequest<string>, NotFound<string>>> Invoke(        [FromRoute] string managerId,
        [FromRoute] string playerId,
        [FromBody] BuyPlayerBody? body,
        [FromServices] IUseCaseCustom<BuyPlayerInput, Task<BuyPlayerResult>> buyPlayerUseCase,
        [FromServices] IFindPlayerByIdQuery findPlayerByIdQuery,
        [FromServices] IFindClubByIdQuery findClubByIdQuery,
        CancellationToken ct
    )
    {
        {
            if (string.IsNullOrWhiteSpace(managerId))
                return TypedResults.BadRequest("managerId is required.");

            if (string.IsNullOrWhiteSpace(playerId))
                return TypedResults.BadRequest("playerId is required.");

            if (body is null)
                return TypedResults.BadRequest("Request body is required.");

            if (body.ContractDuration <= 0)
                return TypedResults.BadRequest("contractDuration must be >= 1.");

            if (body.NewShirtNumber is < 1 or > 99)
                return TypedResults.BadRequest("newShirtNumber must be between 1 and 99.");
        }

        try
        {
            // Snapshot BEFORE (so we can return before/after budgets)
            var playerBefore = await findPlayerByIdQuery.Fetch(playerId);
            if (playerBefore is null) return TypedResults.NotFound("Player not found.");

            var fromClubBefore = await findClubByIdQuery.Fetch(playerBefore.CurrentClubId);
            if (fromClubBefore is null) return TypedResults.NotFound("From club not found.");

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
            if (playerAfter is null) return TypedResults.NotFound("Player not found after transfer.");

            var toClubAfter = await findClubByIdQuery.Fetch(result.ToClubId);
            if (toClubAfter is null) return TypedResults.NotFound("To club not found.");

            var fromClubAfter = await findClubByIdQuery.Fetch(result.FromClubId);
            if (fromClubAfter is null) return TypedResults.NotFound("  From club not found after transfer.");

            // Build response objects
            var playerResponse = new TransferPlayerResponse(
                Id: playerAfter.Id,
                FullName: playerAfter.Information.FullName,
                Age: CalculateAge(playerAfter.Information.DateOfBirth),
                Nationality: playerAfter.Information.Nationality,
                NaturalPosition: playerAfter.Information.NaturalPosition.ToString(),
                OverallRating: playerAfter.OverallRating,
                FaceUrl: playerAfter.Information.FaceUrl,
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


            var dealResponse = new TransferDealResponse(
                Player: playerResponse,
                FromClub: fromClubResponse,
                ToClub: toClubResponse,
                ContractSeasons: body.ContractDuration
            );

            return TypedResults.Ok(dealResponse);
        }
        catch (InvalidOperationException ex)
        {
            return TypedResults.BadRequest(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return TypedResults.BadRequest(ex.Message);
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