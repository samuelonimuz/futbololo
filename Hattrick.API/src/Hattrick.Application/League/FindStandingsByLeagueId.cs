using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Application.Shared;
using Hattrick.Application.Standings.Contracts;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.League;

public record FindStandingsByLeagueIdInput(string LeagueId, int Year);

public class FindStandingsByLeagueId(
    IFindStandingsByLeagueIdQuery findStandingsByLeagueIdQuery,
    ILogger<FindStandingsByLeagueId> logger
    ) : IUseCaseCustom<FindStandingsByLeagueIdInput, Task<FindStandingsByLeagueIdResult>>
{
    public async Task<FindStandingsByLeagueIdResult> Execute(FindStandingsByLeagueIdInput input, CancellationToken ct = default) // we wilden dit implementeren "ct" maar geen tijd en niet MVP
    {
        logger.LogInformation("FindStandingsByLeagueId Use Case Invoked");
        var standings = await findStandingsByLeagueIdQuery.Fetch(input.LeagueId, input.Year);

        return MapToFindStandingsByLeagueIdResult(standings!);
    }
    
    private static FindStandingsByLeagueIdResult MapToFindStandingsByLeagueIdResult(List<TableEntryData> standings)
    {
        return new FindStandingsByLeagueIdResult(
            Standings: standings
        );
    }
}