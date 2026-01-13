using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Application.Shared;
using Hattrick.Application.Standings.Contracts;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.Standings;

public record FindMatchesByLeagueIdInput(string LeagueId);

public class FindMatchesByLeagueId(
    IFindMatchesByLeagueIdQuery findMatchesByLeagueIdQuery,
    ILogger<FindMatchesByLeagueId> logger
    ): IUseCaseCustom<FindMatchesByLeagueIdInput, Task<FindFixturesByLeagueIdResult>>
{
    public async Task<FindFixturesByLeagueIdResult> Execute(FindMatchesByLeagueIdInput input, CancellationToken ct = default)
    {
        logger.LogInformation("FindFixturesByLeagueId Use Case Invoked");
        var matches = await findMatchesByLeagueIdQuery.Fetch(input.LeagueId);
        return MapToFindFixturesByLeagueIdResult(matches!);
    }
    private static FindFixturesByLeagueIdResult MapToFindFixturesByLeagueIdResult(List<MatchData> matches)
    {
        return new FindFixturesByLeagueIdResult(
            fixtures: matches
        );
    }
}