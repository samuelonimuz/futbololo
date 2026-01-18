using System.ComponentModel.DataAnnotations;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.League;
using Hattrick.Application.Shared;
using Hattrick.Application.SquadDashboard;
using Hattrick.Application.Standings;
using Hattrick.Application.Standings.Contracts;
using Hattrick.Infrastructure.WebApi.Controllers.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public record FindMatchesByLeagueIdParameter(
    [property: FromRoute(Name = "leagueId"), Required] string LeagueId
);

public class FindMatchesByLeagueIdController
{
    public static async Task<Results<Ok<List<MatchResponse>>, BadRequest<string>>> Invoke(
        [AsParameters] FindMatchesByLeagueIdParameter parameter,
        [FromServices] IUseCaseCustom<FindMatchesByLeagueIdInput, Task<FindFixturesByLeagueIdResult>> findFixturesByLeagueId,
        [FromServices] ILogger<FindMatchesByLeagueIdController> logger

    )
    {
        FindMatchesByLeagueIdInput input = new(parameter.LeagueId);
        var result = await findFixturesByLeagueId.Execute(input);
        if(result?.Fixtures == null)
        {
            return TypedResults.Ok(new List<MatchResponse>());
        }
        var response = MapToResponse(result);
        return TypedResults.Ok(response);
    }
    public static List<MatchResponse> MapToResponse(FindFixturesByLeagueIdResult data)
    {
        return data.Fixtures.Select(match => new MatchResponse
        {
            Id = match.Id,
            HomeClubId = match.HomeClubId,
            HomeClubName = match.HomeClubName,
            AwayClubId = match.AwayClubId,
            AwayClubName = match.AwayClubName,
            HomeGoals = match.HomeGoals,
            AwayGoals = match.AwayGoals,
            IsPlayed = match.IsPlayed,
            RoundNumber =  match.RoundNumber
        }).ToList();
    }
}