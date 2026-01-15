using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;

namespace Hattrick.UnitTests.Shared;

public class FakeStandingsQuery : IFindStandingsByLeagueIdQuery
{
    private readonly List<TableEntryData> _data;
    public FakeStandingsQuery(List<TableEntryData> data) => _data = data;
    public Task<List<TableEntryData>?> Fetch(string leagueId, int year) => Task.FromResult<List<TableEntryData>?>(_data);
}
