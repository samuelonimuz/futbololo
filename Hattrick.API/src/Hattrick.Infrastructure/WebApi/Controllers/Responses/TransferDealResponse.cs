namespace Hattrick.Infrastructure.WebApi.Controllers.Responses;

public sealed record TransferDealResponse(
    TransferPlayerResponse Player,
    TransferClubInfoResponse FromClub,
    TransferClubInfoResponse ToClub,
    int ContractMonths,
    TransferBudgetChangeResponse BuyerBudget
);

public sealed record TransferBudgetChangeResponse(
    decimal Before,
    decimal After,
    string Currency
);