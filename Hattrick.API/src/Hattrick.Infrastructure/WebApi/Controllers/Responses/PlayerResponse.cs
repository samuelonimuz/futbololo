namespace Hattrick.Infrastructure.WebApi.Controllers.Responses;

public record PlayerResponse(
    string Id,
    string FullName,
    string FaceUrl,
    DateOnly DateOfBirth,
    int Age,
    int TrainingLevel,
    CountryResponse Nationality,
    int HeightCm,
    int WeightKg,
    string PreferredFoot,
    string NaturalPosition,
    string? SecondaryPosition,
    string CurrentClubId,
    int OverallRating,
    int ContractDurationSeasons,
    DateOnly ContractStart,
    DateOnly ContractEnd,
    bool IsOnTransferList,
    decimal MarketValue,
    int ShirtNumber,
    List<string> Titles,
    PlayerStatsResponse Stats
);