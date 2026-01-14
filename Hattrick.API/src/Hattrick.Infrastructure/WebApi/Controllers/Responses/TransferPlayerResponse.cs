using Hattrick.Application.Contracts.Data;
using Hattrick.Domain.Players;

namespace Hattrick.Infrastructure.WebApi.Controllers.Responses;

public sealed record TransferPlayerResponse(
    string Id,
    string FullName,
    string FaceUrl,
    CountryData Nationality,
    string NaturalPosition,
    int Age,
    int OverallRating,
    string CurrentClubId,
    string CurrentClubName,
    decimal MarketValueAmount,
    string MarketValueCurrency
);