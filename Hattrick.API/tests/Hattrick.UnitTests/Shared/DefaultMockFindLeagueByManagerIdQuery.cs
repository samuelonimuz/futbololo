using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;

namespace Hattrick.UnitTests.Shared;

public class DefaultMockFindLeagueByManagerIdQuery : IFindLeagueByManagerIdQuery
{
    private readonly Dictionary<string, LeagueData> _leagueStore = new();
    public List<string> QueriedManagerIds { get; } = new();

    public Task<LeagueData?> Fetch(string managerId)
    {
        QueriedManagerIds.Add(managerId);
        return Task.FromResult(
            _leagueStore.TryGetValue(managerId, out var league) ? league : null
        );
    }

    public void AddLeagueData(string managerId, LeagueData leagueData)
    {
        _leagueStore[managerId] = leagueData;
    }

    public void ClearStore()
    {
        _leagueStore.Clear();
        QueriedManagerIds.Clear();
    }
}
