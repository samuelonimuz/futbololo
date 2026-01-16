using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Domain.Players;

namespace Hattrick.UnitTests.Shared;

public class DefaultMockGetTransferListQuery : IGetTransferListQuery
{
    public Exception? ThrowOnFetch { get; set; }

    private List<TransferListPlayerData> _transferListStore = new();

    public Task<(IReadOnlyList<TransferListPlayerData> Items, int TotalItems)> Fetch(
        int page,
        int pageSize,
        PlayerPosition? position,
        TransferSortField sortBy,
        Sorting direction,
        CancellationToken ct = default)
    {
        if (ThrowOnFetch is not null)
            throw ThrowOnFetch;

        // Filter by position if specified
        var filtered = position.HasValue
            ? _transferListStore.Where(p => p.NaturalPosition == position).ToList()
            : _transferListStore.ToList();

        // Apply sorting
        filtered = ApplySorting(filtered, sortBy, direction);

        // Apply pagination
        var total = filtered.Count;
        var items = filtered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return Task.FromResult<(IReadOnlyList<TransferListPlayerData>, int)>((items, total));
    }

    public void AddTransferListPlayer(TransferListPlayerData playerData)
    {
        _transferListStore.Add(playerData);
    }

    public void ClearPlayers()
    {
        _transferListStore.Clear();
    }

    private static List<TransferListPlayerData> ApplySorting(
        List<TransferListPlayerData> items,
        TransferSortField sortBy,
        Sorting direction)
    {
        var query = items.AsEnumerable();

        query = sortBy switch
        {
            TransferSortField.MarketValue => direction == Sorting.Asc
                ? query.OrderBy(x => x.MarketValueAmount)
                : query.OrderByDescending(x => x.MarketValueAmount),
            TransferSortField.PlayerName => direction == Sorting.Asc
                ? query.OrderBy(x => x.FullName)
                : query.OrderByDescending(x => x.FullName),
            TransferSortField.ClubName => direction == Sorting.Asc
                ? query.OrderBy(x => x.CurrentClubName)
                : query.OrderByDescending(x => x.CurrentClubName),
            TransferSortField.Age => direction == Sorting.Asc
                ? query.OrderBy(x => x.OverallRating)
                : query.OrderByDescending(x => x.OverallRating),
            _ => direction == Sorting.Asc
                ? query.OrderBy(x => x.MarketValueAmount)
                : query.OrderByDescending(x => x.MarketValueAmount)
        };

        return query.ToList();
    }
}
