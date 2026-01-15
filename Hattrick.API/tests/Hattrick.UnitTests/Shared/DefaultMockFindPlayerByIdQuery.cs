using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Domain.Players;

namespace Hattrick.UnitTests.Shared;

public class DefaultMockFindPlayerByIdQuery : IFindPlayerByIdQuery
{
    public List<string> QueriedPlayerIds { get; } = new();
    public Exception? ThrowOnFetch { get; set; }

    private readonly Dictionary<string, PlayerData> _playerStore = new();

    public Task<PlayerData?> Fetch(string playerId, CancellationToken ct = default)
    {
        if (ThrowOnFetch is not null)
            throw ThrowOnFetch;

        QueriedPlayerIds.Add(playerId);

        if (_playerStore.TryGetValue(playerId, out var playerData))
        {
            return Task.FromResult<PlayerData?>(playerData);
        }

        // Return null when not found rather than throw - callers expect nullable result
        return Task.FromResult<PlayerData?>(null);
    }

    public void AddPlayerData(string playerId, PlayerData playerData)
    {
        _playerStore[playerId] = playerData;
    }
}
