namespace Hattrick.Domain.Finances;

public sealed record FinanceTransaction(
    DateTime OccurredAtUtc,
    FinanceCategory Category,
    Money Amount,
    string Description,
    string? ReferenceId = null
);