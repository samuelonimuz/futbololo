using Domaincrafters.Application;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Domain.Players;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.SquadDashboard;


public sealed record GetTransferListInput(
    int Page = 1,
    int PageSize = 20,
    PlayerPosition? Position = null,
    TransferSortField SortBy = TransferSortField.MarketValue,
    Sorting Direction = Sorting.Desc
);
public sealed record GetTransferListResult(
    IReadOnlyList<TransferListPlayerData> Items,
    int Page,
    int PageSize,
    int TotalItems
);


public sealed class GetTransferList(
    IGetTransferListQuery query,
    ILogger<GetTransferList> logger
) : IUseCase<GetTransferListInput, Task<GetTransferListResult>>
{
    public async Task<GetTransferListResult> Execute(GetTransferListInput input)
    {
        logger.LogInformation("Fetching transfer list: Page={Page}, PageSize={PageSize}, Position={Position}, SortBy={SortBy}, Direction={Direction}",
            input.Page, input.PageSize, input.Position, input.SortBy, input.Direction);
        
        if (input.Page <= 0) throw new ArgumentException("Page must be >= 1");
        if (input.PageSize <= 0) throw new ArgumentException("PageSize must be >= 1");

        var (items, total) = await query.Fetch(
            input.Page,
            input.PageSize,
            input.Position,
            input.SortBy,
            input.Direction
        );

        return new GetTransferListResult(
            Items: items,
            Page: input.Page,
            PageSize: input.PageSize,
            TotalItems: total
        );
    }
}