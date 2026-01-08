using Hattrick.Domain.Players;

namespace Hattrick.Application.Contracts.Data;

public class PlayerInformationData
{
    public required string FullName { get; init; }
    public required string FaceUrl { get; init; }
    public required DateOnly DateOfBirth { get; init; }
    public required CountryData? Nationality { get; init; }
    public required int HeightCm { get; init; }
    public required int WeightKg { get; init; }
    public required PreferredFoot PreferredFoot { get; init; }
    public required PlayerPosition NaturalPosition { get; init; }
    public required PlayerPosition? SecondaryPosition { get; init; }
}