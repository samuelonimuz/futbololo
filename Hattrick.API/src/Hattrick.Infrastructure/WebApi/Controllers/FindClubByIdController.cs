using System.ComponentModel.DataAnnotations;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Shared;
using Hattrick.Application.SquadDashboard;
using Hattrick.Application.SquadManagement;
using Hattrick.Infrastructure.WebApi.Controllers.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public record FindClubByIdParameter(
    [property: FromRoute(Name = "clubId"), Required] string ClubId
);
public abstract class FindClubByIdController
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
            club.ShieldUrl,
            club.LeagueId,
            club.Tier.ToString(),
            club.tShirtColor,
            club.StadiumName,
            playerCount,
            club.IsBackgroundClub,
            players,
            club.TransferBudget,
            club.WageBudget,
            club.SeasonGoal,
            null
        );
    }

    private static List<PlayerResponse> MapPlayers(List<PlayerData> playersData)
    {
        List<PlayerResponse> players = new();
        foreach (var player in playersData)
        {
            players.Add(new PlayerResponse(
                Id: player.Id,
                FullName: player.Information.FullName,
                FaceUrl: player.Information.FaceUrl,
                DateOfBirth: player.Information.DateOfBirth,
                Age: player.Age,
                TrainingLevel: player.TrainingLevel,
                Nationality: (player.Information.Nationality != null 
                    ? new CountryResponse(
                        Name: player.Information.Nationality.Name,
                        IsoCode: player.Information.Nationality.IsoCode,
                        FlagUrl: player.Information.Nationality.FlagUrl)
                    : null)!, // of default CountryResponse als het required is
                HeightCm: player.Information.HeightCm,
                WeightKg: player.Information.WeightKg,
                PreferredFoot: player.Information.PreferredFoot.ToString(),
                NaturalPosition: player.Information.NaturalPosition.ToString(),
                SecondaryPosition: player.Information.SecondaryPosition?.ToString(),
                CurrentClubId: player.CurrentClubId ?? "", // Mag niet null zijn
                OverallRating: player.OverallRating,
                ContractDurationSeasons: player.ContractDurationSeasons, // Deze miste je
                ContractStart: player.ContractStart,
                ContractEnd: player.ContractEnd,
                IsOnTransferList: player.IsOnTransferList, // Deze miste je
                MarketValue: player.MarketValueAmount,
                ShirtNumber: player.ShirtNumber, // Deze miste je
                Titles: player.Titles ?? new List<string>(), // Deze miste je
                Stats: (player.Stats != null 
                    ? new PlayerStatsResponse(
                        Attacking: player.Stats.Attacking,
                        Defending: player.Stats.Defending,
                        Passing: player.Stats.Passing,
                        Dribbling: player.Stats.Dribbling,
                        Pace: player.Stats.Pace,
                        Stamina: player.Stats.Stamina,
                        Goalkeeping: player.Stats.Goalkeeping,
                        Mental: player.Stats.Mental)
                    : null)!
            ));
        }
        return players;
    }
}