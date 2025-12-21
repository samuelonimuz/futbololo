using Domaincrafters.Application;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Application.World;
using Hattrick.Infrastructure.WebApi.Controllers.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public static class GetAllLeaguesController
{
    public static async Task<Results<Ok<List<LeagueResponse>>, NotFound, BadRequest>> Invoke(
        [FromRoute] string managerId,
        [FromServices] IFindAllLeaguesQuery findAllLeaguesQuery
    )
    {
        if (string.IsNullOrWhiteSpace(managerId))
        {
            return TypedResults.BadRequest();
        }

        var leagues = await findAllLeaguesQuery.Fetch();

        if (!leagues.Any())
        {
            return TypedResults.NotFound();
        }
        
        var leagueResponses = leagues
            .Select(l => new LeagueResponse(
                l.Id,
                l.Name,
                l.ShortName,
                l.CountryName,
                l.CountryCode,
                l.FlagUrl,
                l.DifficultyLevel,
                l.Type,
                l.MaxTeams,
                l.PromotionSlots,
                l.RelegationSlots
        )).ToList();
        
        return TypedResults.Ok(leagueResponses);
        
        
    }
}