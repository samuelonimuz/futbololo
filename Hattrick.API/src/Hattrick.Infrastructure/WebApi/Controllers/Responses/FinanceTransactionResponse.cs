namespace Hattrick.Infrastructure.WebApi.Controllers.Responses;

public sealed record FinanceTransactionResponse(
    DateTime OccurredAtUtc,
    string Category,
    decimal Amount,
    string Currency,
    string Description,
    string? ReferenceId
);