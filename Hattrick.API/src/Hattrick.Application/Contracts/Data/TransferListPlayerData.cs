using Hattrick.Domain.Players;

namespace Hattrick.Application.Contracts.Data;

public sealed record TransferListPlayerData(
    string Id,
    string FullName,
    string FaceUrl,
    CountryData Nationality,
    PlayerPosition NaturalPosition,
    DateOnly DateOfBirth,
    int OverallRating,
    string CurrentClubId,
    string CurrentClubName,
    decimal MarketValueAmount,
    string MarketValueCurrency
);