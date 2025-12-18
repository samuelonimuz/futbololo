using System.ComponentModel.DataAnnotations;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Shared;
using Hattrick.Application.SquadDashboard.Contracts;
using Hattrick.Application.Standings;
using Hattrick.Infrastructure.WebApi.Controllers.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public record FindStandingsByLeagueIdParameter(
    [property: FromRoute(Name = "leagueId"), Required] string ClubId
);

public class FindStandingsByLeagueIdController
{
    public static async Task<Results<Ok<TableEntriesResponse>, BadRequest<string>>> Invoke(
        [AsParameters] FindStandingsByLeagueIdParameter parameter,
        [FromServices] IUseCaseCustom<FindStandingsByLeagueIdInput, Task<FindStandingsByLeagueIdResult>> findStandingsByLeagueId
    )
    {
        FindStandingsByLeagueIdInput input = new(parameter.ClubId);
        FindStandingsByLeagueIdResult result = await findStandingsByLeagueId.Execute(input);
        return TypedResults.Ok(BuildResponse(result));
    }
    private static TableEntriesResponse BuildResponse(FindStandingsByLeagueIdResult result)
    {
        var entries = MapEntries(result.Standings);
        return new TableEntriesResponse(entries);
    }
    private static List<TableEntryResponse> MapEntries(List<TableEntriesData> entriesData)
    {
        List<TableEntryResponse> entries = new();
        foreach (var entry in entriesData)
        {
            entries.Add(new TableEntryResponse(
                entry.ClubId,
                entry.Position,
                entry.Won,
                entry.Drawn,
                entry.Lost,
                entry.GoalsFor, 
                entry.GoalsAgainst,
                entry.Points,
                entry.PlayedGames,
                entry.GoalDifference
            ));
        }
        return entries;
    }
    
}