using Aornis;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Players;

namespace Hattrick.UnitTests.Shared;

public sealed class DefaultMockPlayerRepository : IPlayerRepository
{
    public List<Player> SavedPlayers { get; } = new();

    public Exception? ThrowOnSave { get; set; }
    public Exception? ThrowOnFindById { get; set; }
    public Exception? ThrowOnUpdate { get; set; }
    public Exception? ThrowOnIsShirtNumberTaken { get; set; }

    private readonly Dictionary<string, Player> _store = new();

    public Task<Optional<Player>> ById(PlayerId playerId)
    {
        if (ThrowOnFindById is not null) throw ThrowOnFindById;

        if (_store.TryGetValue(playerId.ToString(), out var player))
            return Task.FromResult(Optional.Of(player));

        return Task.FromResult<Optional<Player>>(Optional.Empty);
    }

    public async Task Save(Player player)
    {
        if (ThrowOnSave is not null) throw ThrowOnSave;

        await Task.Delay(1); // simulate latency (like your movie repo)
        _store[player.Id.ToString()] = player;
        if (!SavedPlayers.Contains(player))
            SavedPlayers.Add(player);
    }

    public Task Remove(Player player)
    {
        _store.Remove(player.Id.ToString());
        SavedPlayers.Remove(player);
        return Task.CompletedTask;
    }

    // Helper for tests (preload without marking as saved)
    public Task Seed(Player player)
    {
        _store[player.Id.ToString()] = player;
        return Task.CompletedTask;
    }

    // Your custom methods
    public Task Update(Player entity)
    {
        if (ThrowOnUpdate is not null) throw ThrowOnUpdate;

        _store[entity.Id.ToString()] = entity;
        if (!SavedPlayers.Contains(entity))
            SavedPlayers.Add(entity);

        return Task.CompletedTask;
    }

    public Task<bool> IsShirtNumberTaken(ClubId clubId, int shirtNumber)
    {
        if (ThrowOnIsShirtNumberTaken is not null) throw ThrowOnIsShirtNumberTaken;

        var taken = _store.Values.Any(p =>
            p.CurrentClubId == clubId &&
            p.ShirtNumber == shirtNumber
        );

        return Task.FromResult(taken);
    }
}
