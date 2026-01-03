namespace Hattrick.Infrastructure.WebApi.Controllers.Responses;

public sealed record TransferListingResponse(
    TransferPlayerResponse Player,
    TransferClubInfoResponse Club,
    decimal MarketValueAmount,
    string MarketValueCurrency,
    bool IsOnTransferList
);