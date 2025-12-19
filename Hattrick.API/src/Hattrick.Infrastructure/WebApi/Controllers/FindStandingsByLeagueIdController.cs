using System.ComponentModel.DataAnnotations;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Shared;
using Hattrick.Application.SquadDashboard.Contracts;
using Hattrick.Application.Standings;
using Hattrick.Application.Standings.Contracts;
using Hattrick.Infrastructure.WebApi.Controllers.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public record FindStandingsByLeagueIdParameter(
    [property: FromRoute(Name = "leagueId"), Required] string LeagueId
);

public class FindStandingsByLeagueIdController
{
    public static async Task<Results<Ok<List<TableEntryResponse>>, BadRequest<string>>> Invoke(
        [AsParameters] FindStandingsByLeagueIdParameter parameter,
        [FromServices] IUseCaseCustom<FindStandingsByLeagueIdInput, Task<FindStandingsByLeagueIdResult>> findStandingsByLeagueId,
        [FromServices] ILogger<FindStandingsByLeagueIdController> logger
        )
    {
        FindStandingsByLeagueIdInput input = new(parameter.LeagueId);
        FindStandingsByLeagueIdResult result = await findStandingsByLeagueId.Execute(input);
        
        if (result?.Standings == null)
        {
            return TypedResults.Ok(new List<TableEntryResponse>());
        }
        
        foreach(var entry in result.Standings)
        {
            logger.LogInformation("{entry}", entry);
        }
        
        var response = MapToResponse(result);
        return TypedResults.Ok(response);
    }
    
    private static List<TableEntryResponse> MapToResponse(FindStandingsByLeagueIdResult data)
    {
        return data.Standings.Select(entry => new TableEntryResponse
        {
            ClubName = entry.ClubName,
            Position = entry.Position,
            Won = entry.Won,
            Drawn = entry.Drawn,
            Lost = entry.Lost,
            GoalsFor = entry.GoalsFor,
            GoalsAgainst = entry.GoalsAgainst,
            Points = entry.Points,
            PlayedGames = entry.PlayedGames,
            GoalDifference = entry.GoalDifference
        }).ToList();
    }
}