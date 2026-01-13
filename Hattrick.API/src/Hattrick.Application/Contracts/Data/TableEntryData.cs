namespace Hattrick.Application.Contracts.Data;

public class TableEntryData
{
    public string ClubName { get; init; } = string.Empty;
    public string ClubId { get; init; } = string.Empty;

    public int Position { get; init; }
    public int Won { get; init; }
    public int Drawn { get; init; }
    public int Lost { get; init; }
    public int GoalsFor { get; init; }
    public int GoalsAgainst { get; init; }
    public int Points { get; init; }
    public int PlayedGames => Won + Drawn + Lost;
    public int GoalDifference => GoalsFor - GoalsAgainst;

}