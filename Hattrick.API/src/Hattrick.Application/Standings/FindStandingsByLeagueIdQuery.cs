using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Application.Shared;
using Hattrick.Application.SquadDashboard.Contracts;
using Hattrick.Application.Standings.Contracts;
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

        return MapToFindStandingsByLeagueIdResult(standings!);
    }
    private FindStandingsByLeagueIdResult MapToFindStandingsByLeagueIdResult(List<TableEntryData> standings)
    {
        return new FindStandingsByLeagueIdResult(
            LeagueId: standings.First().LeagueId,
            Standings: standings
        );
    }
}