using System.ComponentModel.DataAnnotations;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Shared;
using Hattrick.Application.SquadDashboard;
using Hattrick.Infrastructure.WebApi.Controllers.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public record FindClubByIdRequest
{
    [property: FromRoute(Name = "clubId")] public string ClubId;
}

public class FindClubByIdController
{
    private static ILogger<FindClubByIdController> _logger = null!;
    public static async Task<Results<Ok<ClubResponse>, BadRequest<string>>> Invoke(
        [AsParameters] FindClubByIdRequest request,
        [FromServices] IUseCaseCustom<FindClubByIdInput, Task<ClubData>> findClubById
    )
    {
        _logger = new Logger<FindClubByIdController>(new LoggerFactory());
        try
        {
            FindClubByIdInput input = new(request.ClubId);
            ClubData club = await findClubById.Execute(input);
            return TypedResults.Ok(BuildResponse(club));
        }
        catch (Exception e)
        {
            _logger.LogError(e, "An error occurred while retrieving the club by ID.");
            return TypedResults.BadRequest("Club not found or invalid ID.");
        }
    }
    private static ClubResponse BuildResponse(ClubData club)
    {
        var players = club.Players
            .Select(player => new PlayerResponse(
                player.FullName,
                player.NaturalPosition.ToString(),
                player.Age,
                player.Nationality,
                player.OverallRating,
                player.MarketValue,
                player.Stats.Attacking,
                player.Stats.Defending,
                player.ContractStart,
                player.ContractEnd
            ))
            .ToList();
        int playerCount = players.Count;
        return new ClubResponse(
            club.Id,
            club.Name,
            club.League,
            players,
            playerCount
        );
    }
}