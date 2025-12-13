using System.ComponentModel.DataAnnotations;
using Domaincrafters.Application;
using Hattrick.Application.MatchEngine;
using Hattrick.Application.MatchEngine.Contracts;
using Hattrick.Domain.Matches;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public sealed record StartMatchBody // TODO: fix alleen match id hier en zoek zo alles voor game engine
{
    [Required] public required Lineup LineupA { get; init; }
    [Required] public required Lineup LineupB { get; init; }
}

public class StartMatchController
{
    public static async Task<IResult> Invoke(
        [FromBody] StartMatchBody body,
        [FromServices] IUseCase<StartMatchInput, Task<MatchResultResponse>> startMatch,
        [FromQuery] bool live = true)
    {
        Console.WriteLine($"[DEBUG] body: {body}");
        Console.WriteLine($"[DEBUG] StartMatchController invoked, live: {live}");
        StartMatchInput input = new StartMatchInput(body.LineupA, body.LineupB, live);

        MatchResultResponse matchReport = await startMatch.Execute(input);

        return TypedResults.Ok(new MatchResultResponse(matchReport.Events));
    }
}