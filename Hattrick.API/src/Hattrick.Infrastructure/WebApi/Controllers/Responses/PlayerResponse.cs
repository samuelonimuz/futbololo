namespace Hattrick.Infrastructure.WebApi.Controllers.Responses;

public record PlayerResponse(
    string FullName,
    string Position,
    int Age,
    int OverallRating,
    decimal MarketValue,
    int Attacking,
    int Defending,
    DateOnly ContractStartYear,
    DateOnly ContractEndYear
);