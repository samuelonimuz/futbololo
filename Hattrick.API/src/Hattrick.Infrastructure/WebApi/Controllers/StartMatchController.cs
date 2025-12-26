using System.ComponentModel.DataAnnotations;
using Domaincrafters.Application;
using Hattrick.Application.MatchEngine;
using Hattrick.Application.MatchEngine.Contracts;
using Hattrick.Domain.Matches;
using Hattrick.Domain.Players;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public sealed record StartMatchBody
{
    [Required] public required StartMatchClubBody ClubHome { get; init; }
    [Required] public required StartMatchClubBody ClubAway { get; init; }
    [Required] public required string MatchId { get; init; }
    
}

public sealed record StartMatchClubBody
{
    [Required] public required string Id { get; init; }
    [Required] public required StartMatchLineupBody Lineup { get; init; }
}

public sealed record StartMatchLineupBody
{
    [Required] public required string Name { get; init; }
    [Required] public required string FotoUrl { get; init; }
    [Required] public required List<StartingLineupPlayerBody>? StartingLineup { get; init; }
}

public sealed record StartingLineupPlayerBody
{
    [Required] public required string FullName { get; init; }
    [Required] public required string PositionOnPitch { get; init; }
    [Required] public required int ShirtNumber { get; init; }
    [Required] public required PlayerStatsBody Stats { get; init; }
}

public sealed record PlayerStatsBody
{
    [Required] public required int Attacking { get; init; }
    [Required] public required int Defending { get; init; }
    [Required] public required int Passing { get; init; }
    [Required] public required int Dribbling { get; init; }
    [Required] public required int Pace { get; init; }
    [Required] public required int Stamina { get; init; }
    [Required] public required int Goalkeeping { get; init; }
    [Required] public required int Mental { get; init; }
}

public class StartMatchController
{
    public static async Task<IResult> Invoke(
        [FromBody] StartMatchBody body,
        [FromServices] IUseCase<StartMatchInput, Task<MatchResultResponse>> startMatch,
        [FromQuery] bool live = true)
    {
        Console.WriteLine($"[DEBUG] StartMatchController invoked, live: {live}");

        Lineup? lHome = body.ClubHome.Lineup.StartingLineup != null ? CreateLinupFromRequest(body.ClubHome.Lineup) : null;
        Lineup? lAway = body.ClubAway.Lineup.StartingLineup != null ? CreateLinupFromRequest(body.ClubAway.Lineup) : null;
        
        StartMatchInput input = new StartMatchInput(body.ClubHome.Id, body.ClubAway.Id, lHome, lAway, body.MatchId, live); // TODO: add lineups
        
        MatchResultResponse response = await startMatch.Execute(input);

        return TypedResults.Ok(response);
    }

    private static Lineup? CreateLinupFromRequest(StartMatchLineupBody? lineupBody)
    {
        if (lineupBody == null) return null;
        List<LineupPlayer> lineupPlayers = new();
        foreach (StartingLineupPlayerBody playerBody in lineupBody.StartingLineup!)
        {
            lineupPlayers.Add(MapToLineupPlayer(playerBody));
            if (lineupPlayers.Count >= 11) break;
        }
        
        
        return Lineup.Create(
            lineupBody.Name,
            lineupBody.FotoUrl,
            lineupPlayers
        );
    }

    private static LineupPlayer MapToLineupPlayer(StartingLineupPlayerBody body)
    {
        return LineupPlayer.Create(
            body.FullName,
            Enum.Parse<PlayerPosition>(body.PositionOnPitch),
            body.ShirtNumber,
            MapToPlayerStats(body.Stats)
        );
    }
    
    private static PlayerStats MapToPlayerStats(PlayerStatsBody? data)
    {
        if  (data == null) throw new ArgumentException("No player stats found.");

        return PlayerStats.Create(
            data.Attacking,
            data.Defending,
            data.Passing,
            data.Dribbling,
            data.Pace,
            data.Stamina,
            data.Goalkeeping,
            data.Mental
        );
    }
}