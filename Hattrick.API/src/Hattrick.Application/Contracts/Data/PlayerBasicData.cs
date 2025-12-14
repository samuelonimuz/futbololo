namespace Hattrick.Application.SquadDashboard;

public record PlayerBasicData
{
    public const int MaxTrainingLevel = 10;

    public string FullName { get; private set; } = default!;
    public string FaceUrl { get; private set; } = default!;
    public DateOnly DateOfBirth { get; private set; }
    public int TrainingLevel { get; private set; }
    public int OverallRating { get; private set; }
    public int ContractDurationSeasons { get; private set; }
    public decimal MarketValue { get; private set; }
    public int ShirtNumber { get; private set; }
    public DateOnly ContractStart { get; private set; }
    public DateOnly ContractEnd { get; private set; }
}