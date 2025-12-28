namespace Hattrick.Infrastructure.WebApi.Controllers.Responses;

public sealed record TransferOperationResponse(
    string ClubId,
    ClubFinancesResponse Finances,
    FinanceTransactionResponse Transaction
);