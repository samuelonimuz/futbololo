using Hattrick.Domain.Clubs;
using Hattrick.Domain.Players;
using Hattrick.Domain.World;

namespace Hattrick.Application.Contracts.Data;

public class PlayerData
{
    public required PlayerId Id { get; set; }
    public required string FullName { get; set; }
    public required string FaceUrl { get; set; }
    public required DateOnly DateOfBirth { get; set; }
    public required int TrainingLevel { get; set; }
    public required CountryId NationalityId { get; set; }
    public required ClubId CurrentClubId { get; set; }
    public required int? HeightCm { get; set; }
    public required int? WeightKg { get; set; }
    public required PreferredFoot PreferredFoot { get; set; }
    public required PlayerPosition NaturalPosition { get; set; }
    public required PlayerPosition? SecondaryPosition { get; set; }
    public required int OverallRating { get; set; }
    public required int ContractDurationSeasons { get; set; }
    public required DateOnly ContractStart { get; set; }
    public required DateOnly ContractEnd { get; set; }
    public required bool IsOnTransferList { get; set; }
    public required decimal MarketValue { get; set; }
    public required int ShirtNumber { get; set; }
    public required int Titles { get; set; }
        
    // Navigation properties
    public ClubData CurrentClub { get; set; } = null!;
        
    // Calculated properties (niet in database)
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
}