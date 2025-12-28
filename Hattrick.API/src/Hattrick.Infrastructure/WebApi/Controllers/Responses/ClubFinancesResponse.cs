namespace Hattrick.Infrastructure.WebApi.Controllers.Responses;

public sealed record ClubFinancesResponse(
    decimal Balance,
    decimal TransferBudget,
    decimal WageBudget,
    string Currency
);