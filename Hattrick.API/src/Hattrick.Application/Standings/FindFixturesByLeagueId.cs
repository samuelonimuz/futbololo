using Hattrick.Application.Shared;
using Hattrick.Application.Standings.Contracts;

namespace Hattrick.Application.Standings;

public record FindFixturesByLeagueIdInput(string LeagueId);

public class FindFixturesByLeagueId(
    ): IUseCaseCustom<FindFixturesByLeagueIdInput, Task<FindFixturesByLeagueIdResult>>
{
    public Task<FindFixturesByLeagueIdResult> Execute(FindFixturesByLeagueIdInput input, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}