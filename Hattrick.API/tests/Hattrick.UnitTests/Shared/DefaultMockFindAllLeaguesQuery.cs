using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;

namespace Hattrick.UnitTests.Shared;

public class DefaultMockFindAllLeaguesQuery : IFindAllLeaguesQuery
{
    private readonly List<LeagueData> _leagues = new();
    public int FetchCallCount { get; private set; }

    public Task<IReadOnlyList<LeagueData>> Fetch(CancellationToken ct = default)
    {
        FetchCallCount++;
        return Task.FromResult<IReadOnlyList<LeagueData>>(_leagues.AsReadOnly());
    }

    public void AddLeague(LeagueData league)
    {
        _leagues.Add(league);
    }

    public void AddLeagues(params LeagueData[] leagues)
    {
        _leagues.AddRange(leagues);
    }

    public void ClearLeagues()
    {
        _leagues.Clear();
        FetchCallCount = 0;
    }
}
