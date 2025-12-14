using Hattrick.Domain.Players;

namespace Hattrick.Application.Contracts.Data;

public sealed record PlayerData
{
    public required string Id { get; init; }
    public required string FullName { get; init; }
    public required string FaceUrl { get; init; }
    public required DateOnly DateOfBirth { get; init; }
    public required int TrainingLevel { get; init; }
    public required string NationalityId { get; init; }
    public required int? HeightCm { get; init; }
    public required int? WeightKg { get; init; }
    public required PreferredFoot PreferredFoot { get; init; }
    public required PlayerPosition NaturalPosition { get; init; }
    public required PlayerPosition? SecondaryPosition { get; init; }
    public required string CurrentClubId { get; init; }
    public required int OverallRating { get; init; }
    public required int ContractDurationSeasons { get; init; }
    public required DateOnly ContractStart { get; init; }
    public required DateOnly ContractEnd { get; init; }
    public required bool IsOnTransferList { get; init; }
    public required decimal MarketValue { get; init; }
    public required int ShirtNumber { get; init; }
    public required int Titles { get; init; }
    public required string PlayerStatsId { get; init; }
    
    // Navigation/related data
    public PlayerStatsData? Stats { get; init; }
    public ClubData? CurrentClub { get; init; }
    
    // Calculated properties
    public int Age
    {
        get
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var age = today.Year - DateOfBirth.Year;
            if (DateOfBirth > today.AddYears(-age)) age--;
            return age;
        }
    }
    
    public bool IsExpiringSoon
    {
        get
        {
            var threeMonthsFromNow = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(3));
            return ContractEnd <= threeMonthsFromNow;
        }
    }
    
    public bool CanIncreaseTrainingLevel => TrainingLevel < Player.MaxTrainingLevel;
}