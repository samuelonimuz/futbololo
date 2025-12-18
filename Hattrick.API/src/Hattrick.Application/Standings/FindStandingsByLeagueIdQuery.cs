using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Application.Shared;
using Hattrick.Application.SquadDashboard.Contracts;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.Standings;

public record FindStandingsByLeagueIdInput(string LeagueId);

public class FindStandingsByLeagueIdQuery(
    IFindStandingsByLeagueIdQuery findStandingsByLeagueIdQuery,
    ILogger<FindStandingsByLeagueIdQuery> logger
    ) : IUseCaseCustom<FindStandingsByLeagueIdInput, Task<FindStandingsByLeagueIdResult>>
{
    public async Task<FindStandingsByLeagueIdResult> Execute(FindStandingsByLeagueIdInput input, CancellationToken ct = default)
    {
        var standings = await findStandingsByLeagueIdQuery.Fetch(input.LeagueId);
        MapToFindStandingsByLeagueIdResult(standings);
        return MapToFindStandingsByLeagueIdResult(standings);
    }
    private FindStandingsByLeagueIdResult MapToFindStandingsByLeagueIdResult(TableEntriesData? standings)
    {
        if (standings == null)
        {
            return new FindStandingsByLeagueIdResult(new List<TableEntriesData>());
        }

        return new FindStandingsByLeagueIdResult(new List<TableEntriesData> { standings });
    }
}