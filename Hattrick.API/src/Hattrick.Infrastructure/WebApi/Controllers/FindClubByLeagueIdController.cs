using Hattrick.Application.Contracts.Ports;
using Hattrick.Infrastructure.WebApi.Controllers.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public static class GetClubsByLeagueController
{
    public static async Task<Results<Ok<List<ClubByLeagueResponse>>, NotFound, BadRequest>> Invoke(
        [FromRoute] string managerId,
        [FromRoute] string leagueId,
        [FromServices] IFindClubsByLeagueIdQuery query,
        CancellationToken ct
    )
    {
        if (string.IsNullOrWhiteSpace(managerId) || string.IsNullOrWhiteSpace(leagueId))
            return TypedResults.BadRequest();

        // (Optional) Later: validate manager exists & selected league matches.
        // For now, just return the clubs for the league.

        var clubs = await query.Fetch(leagueId, ct);

        if (!clubs.Any())
            return TypedResults.NotFound();

        var response = clubs.Select(c => new ClubByLeagueResponse(
            c.Id,
            c.Name,
            c.ShieldUrl,
            c.LeagueId,
            c.Tier.ToString(),
            c.tShirtColor,
            c.StadiumName,
            c.PlayerCount,
            c.IsBackgroundClub
        )).ToList();

        return TypedResults.Ok(response);
    }
}