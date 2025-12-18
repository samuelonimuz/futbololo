using System.ComponentModel.DataAnnotations;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Shared;
using Hattrick.Application.SquadDashboard;
using Hattrick.Infrastructure.WebApi.Controllers.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public record FindClubByIdParameter(
    [property: FromRoute(Name = "clubId"), Required] string ClubId
);
public class FindClubByIdController
{
    public static async Task<Results<Ok<ClubResponse>, BadRequest<string>>> Invoke(
        [AsParameters] FindClubByIdParameter parameter,
        [FromServices] IUseCaseCustom<FindClubByIdInput, Task<ClubData>> findClubById
    )
    {
        try
        {
            FindClubByIdInput input = new(parameter.ClubId);
            ClubData club = await findClubById.Execute(input);
            return TypedResults.Ok(BuildResponse(club));
        }
        catch (Exception)
        {
            return TypedResults.BadRequest("Club not found or invalid ID.");
        }
    }
    private static ClubResponse BuildResponse(ClubData club)
    {
        var players = MapPlayers(club.Players ?? new List<PlayerData>());
        int playerCount = players.Count;
        return new ClubResponse(
            club.Id,
            club.Name,
            players,
            playerCount
        );
    }

    private static List<PlayerResponse> MapPlayers(List<PlayerData> playersData)
    {
        List<PlayerResponse> players = new();
        foreach (var player in playersData)
        {
            players.Add(new PlayerResponse(
                player.FullName,
                player.NaturalPosition.ToString(),
                player.Age,
                player.OverallRating,
                player.MarketValue,
                player.Stats.Attacking,
                player.Stats.Defending,
                player.ContractStart,
                player.ContractEnd
            ));
        }
        return players;
    }
}