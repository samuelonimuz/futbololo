using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;

namespace Hattrick.UnitTests.Shared;

public class FakeMatchesQuery : IFindMatchesByLeagueIdQuery
{
    private readonly List<MatchData> _data;
    public FakeMatchesQuery(List<MatchData> data) => _data = data;
    public Task<List<MatchData>?> Fetch(string leagueId) => Task.FromResult<List<MatchData>?>(_data);
}