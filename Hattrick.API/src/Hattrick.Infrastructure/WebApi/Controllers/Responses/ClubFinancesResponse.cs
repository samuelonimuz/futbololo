namespace Hattrick.Infrastructure.WebApi.Controllers.Responses;

public record ClubFinancesResponse(
    decimal TransferBudget,
    decimal WageBudget,
    decimal TotalBudget);