using System.ComponentModel.DataAnnotations;
using Domaincrafters.Application;
using Hattrick.Application.MatchEngine;
using Hattrick.Application.MatchEngine.Contracts;
using Hattrick.Domain.Matches;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public sealed record StartMatchBody
{
    [Required] public required StartMatchClubBody ClubHome { get; init; }
    [Required] public required StartMatchClubBody ClubAway { get; init; }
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
    [Required] public required List<StartingLineupPlayerBody> StartingLineup { get; init; }
}

public sealed record StartingLineupPlayerBody
{
    [Required] public required string FullName { get; init; }
    [Required] public required int PositionOnPitch { get; init; }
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
        StartMatchInput input = new StartMatchInput(body.ClubHome.Id, body.ClubAway.Id, live); // TODO: add lineups

        Console.WriteLine($"[DEBUG] StartMatchController invoked, Lineup name: {body.ClubHome.Lineup.Name}");

        MatchResultResponse matchReport = await startMatch.Execute(input);

        return TypedResults.Ok(new MatchResultResponse(matchReport.Events));
    }
}