namespace Hattrick.Infrastructure.WebApi.Controllers.Responses;

public record PlayerResponse(
    string FullName,
    string Position,
    int Age,
    string Country,
    int OverallRating,
    int MarketValue,
    int Attacking,
    int Defending,
    DateTime ContractStartYear,
    DateTime ContractEndYear
);