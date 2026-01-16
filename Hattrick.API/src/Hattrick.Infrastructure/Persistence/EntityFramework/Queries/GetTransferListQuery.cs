using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Domain.Players;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;
using TransferSortField = Hattrick.Application.Contracts.Ports.TransferSortField;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Queries;

public sealed class GetTransferListQuery(
    QueryContextBase context) : IGetTransferListQuery
{
public async Task<(IReadOnlyList<TransferListPlayerData> Items, int TotalItems)> Fetch(
    int page,
    int pageSize,
    PlayerPosition? position,
    TransferSortField sortBy,
    Sorting direction,
    CancellationToken ct
)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 50) pageSize = 50;

        var query =
            from p in context.Players.AsNoTracking()
            join c in context.Clubs.AsNoTracking()
                on p.CurrentClubId equals c.Id
            where p.IsOnTransferList
            select new { p, c };

        if (position.HasValue)
            query = query.Where(x => x.p.Information.NaturalPosition == position.Value);

        query = (sortBy, direction) switch
        {
            (TransferSortField.PlayerName, Sorting.Asc)  => query.OrderBy(x => x.p.Information.FullName),
            (TransferSortField.PlayerName, Sorting.Desc) => query.OrderByDescending(x => x.p.Information.FullName),

            (TransferSortField.ClubName, Sorting.Asc)    => query.OrderBy(x => x.c.Name),
            (TransferSortField.ClubName, Sorting.Desc)   => query.OrderByDescending(x => x.c.Name),

            (TransferSortField.MarketValue, Sorting.Asc) => query.OrderBy(x => x.p.MarketValueAmount),
            (TransferSortField.MarketValue, Sorting.Desc)=> query.OrderByDescending(x => x.p.MarketValueAmount),

            // Age: older first = smaller DateOfBirth
            (TransferSortField.Age, Sorting.Asc)         => query.OrderBy(x => x.p.Information.DateOfBirth),
            // younger first = bigger DateOfBirth
            (TransferSortField.Age, Sorting.Desc)        => query.OrderByDescending(x => x.p.Information.DateOfBirth),

            _ => query.OrderByDescending(x => x.p.MarketValueAmount)
        };

        var total = await query.CountAsync(ct);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new TransferListPlayerData(
                x.p.Id,
                x.p.Information.FullName,
                x.p.Information.FaceUrl,
                x.p.Information.Nationality,
                x.p.Information.NaturalPosition,
                x.p.Information.DateOfBirth,
                x.p.OverallRating,
                x.p.CurrentClubId,
                x.c.Name,
                x.p.MarketValueAmount,
                x.p.MarketValueCurrency
            ))
            .ToListAsync(ct);

        return (items, total);
    }

}