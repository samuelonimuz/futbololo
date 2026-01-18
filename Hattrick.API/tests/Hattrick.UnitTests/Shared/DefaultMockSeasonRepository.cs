using Aornis;
using Hattrick.Domain.Leagues;
using Hattrick.Domain.Seasons;

namespace Hattrick.UnitTests.Shared;

public class DefaultMockSeasonRepository : ISeasonRepository
{
    public List<Season> SavedSeasons { get; } = new();
    public List<Season> UpdatedSeasons { get; } = new();
    public Exception? ThrowOnSave { get; set; }
    public Exception? ThrowOnUpdate { get; set; }
    public Exception? ThrowOnFindByLeagueId { get; set; }

    private readonly Dictionary<string, Season> _seasonStore = new();

    public Dictionary<string, Season> SeasonStore => _seasonStore;

    public Task<Optional<Season>> ByLeagueId(LeagueId leagueId)
    {
        if (ThrowOnFindByLeagueId is not null)
            throw ThrowOnFindByLeagueId;

        var season = _seasonStore.Values.FirstOrDefault(s => s.LeagueId == leagueId);
        return Task.FromResult(
            season != null ? Optional.Of(season) : Optional.Empty
        );
    }

    public async Task Save(Season season)
    {
        if (ThrowOnSave is not null)
            throw ThrowOnSave;

        await Task.Delay(1); // simulate latency
        _seasonStore[season.LeagueId.ToString()] = season;
        SavedSeasons.Add(season);
    }

    public async Task Update(Season season)
    {
        if (ThrowOnUpdate is not null)
            throw ThrowOnUpdate;

        await Task.Delay(1); // simulate latency
        _seasonStore[season.LeagueId.ToString()] = season;
        UpdatedSeasons.Add(season);
    }
}
