using System.ComponentModel.DataAnnotations;
using Domaincrafters.Application;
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
    [Required] public required int ContractDuration { get; init; } // seasons for now
    [Required] public required int NewShirtNumber { get; init; }
}

public static class BuyPlayerController
{
    
    private static BadRequest<ProblemDetails> Bad(string detail)
        => TypedResults.BadRequest(new ProblemDetails
        {
            Title = "Bad Request",
            Detail = detail,
            Status = StatusCodes.Status400BadRequest
        });

    private static NotFound<ProblemDetails> NotFoundP(string detail)
        => TypedResults.NotFound(new ProblemDetails
        {
            Title = "Not Found",
            Detail = detail,
            Status = StatusCodes.Status404NotFound
        });

    private static Conflict<ProblemDetails> ConflictP(string detail)
        => TypedResults.Conflict(new ProblemDetails
        {
            Title = "Conflict",
            Detail = detail,
            Status = StatusCodes.Status409Conflict
        });

    
    
    public static async Task<Results<
        Ok<TransferDealResponse>,
        BadRequest<ProblemDetails>,
        NotFound<ProblemDetails>,
        Conflict<ProblemDetails>
    >> Invoke(
        [FromRoute] string managerId,
        [FromRoute] string playerId,
        [FromBody] BuyPlayerBody? body,
        [FromServices] IUseCaseCustom<BuyPlayerInput, Task<BuyPlayerResult>> buyPlayerUseCase,
        [FromServices] IFindPlayerByIdQuery findPlayerByIdQuery,
        [FromServices] IFindClubByIdQuery findClubByIdQuery,
        CancellationToken ct
    )
    {

        try
        {
            var playerBefore = await findPlayerByIdQuery.Fetch(playerId);
            if (playerBefore is null)
                return TypedResults.NotFound(new ProblemDetails()
                {
                    Title = "Player not found.",
                    Status = StatusCodes.Status404NotFound
                });

            var fromClub = await findClubByIdQuery.Fetch(playerBefore.CurrentClubId);
            if (fromClub is null)
                return TypedResults.NotFound(new ProblemDetails()
                {
                    Title = "From club not found.",
                    Status = StatusCodes.Status404NotFound
                });

            // Execute use case (does transfer + validations)
            var result = await buyPlayerUseCase.Execute(
                new BuyPlayerInput(
                    BuyerManagerId: managerId,
                    PlayerId: playerId,
                    ContractSeasons: body.ContractDuration,
                    NewShirtNumber: body.NewShirtNumber
                ),
                ct
            );

            var playerAfter = await findPlayerByIdQuery.Fetch(playerId);
            if (playerAfter is null)
                return Bad("Player not found after purchase.");

            var toClub = await findClubByIdQuery.Fetch(result.ToClubId);
            if (toClub is null)
                return Bad("To club not found after purchase.");
            
            
            var playerResponse = new TransferPlayerResponse(
                Id: playerAfter.Id,
                FullName: playerAfter.FullName,
                FaceUrl: playerAfter.FaceUrl,
                NaturalPosition: playerAfter.NaturalPosition.ToString(),
                Age: CalculateAge(playerAfter.DateOfBirth),
                OverallRating: playerAfter.OverallRating,
                CurrentClubId: toClub.Id,
                CurrentClubName: toClub.Name,
                MarketValueAmount: playerAfter.MarketValueAmount,
                MarketValueCurrency: playerAfter.MarketValueCurrency
            );

            var fromClubResponse = new TransferClubInfoResponse(
                ClubId: fromClub.Id,
                ClubName: fromClub.Name,
                ShieldUrl: fromClub.ShieldUrl
            );

            var toClubResponse = new TransferClubInfoResponse(
                ClubId: toClub.Id,
                ClubName: toClub.Name,
                ShieldUrl: toClub.ShieldUrl
            );

            var deal = new TransferDealResponse(
                Player: playerResponse,
                FromClub: fromClubResponse,
                ToClub: toClubResponse,
                ContractSeasons: body.ContractDuration
            );

            return TypedResults.Ok(deal);
        }
        catch (InvalidOperationException ex)
        {
            if (ex.Message.Contains("Shirt number", StringComparison.OrdinalIgnoreCase) &&
                ex.Message.Contains("already taken", StringComparison.OrdinalIgnoreCase))
                return ConflictP(ex.Message);

            if (ex.Message.Contains("not found", StringComparison.OrdinalIgnoreCase))
                return NotFoundP(ex.Message);

            return Bad(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return Bad(ex.Message);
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