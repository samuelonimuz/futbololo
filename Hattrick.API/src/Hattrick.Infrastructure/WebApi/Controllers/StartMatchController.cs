using System.ComponentModel.DataAnnotations;
using Domaincrafters.Application;
using Hattrick.Application.Authentication;
using Hattrick.Application.MatchEngine;
using Hattrick.Application.MatchEngine.Contracts;
using Hattrick.Domain.MatchEngine;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public sealed record StartMatchBody
{
    [Required] public required Lineup LineupA { get; init; }
    [Required] public required Lineup LineupB { get; init; }
}

public class StartMatchController
{
    public static async Task<IResult> Invoke(
        [FromBody] StartMatchBody body,
        [FromServices] IUseCase<StartMatchInput, Task<MatchResultResponse>> startMatch
    )
    {
        Console.WriteLine("[DEBUG] StartMatchController invoked");
        StartMatchInput input = new StartMatchInput(body.LineupA, body.LineupB);

        MatchResultResponse matchReport = await startMatch.Execute(input);

        return TypedResults.Ok(new MatchResultResponse(matchReport.Events));
    }
}