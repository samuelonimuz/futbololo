namespace Hattrick.Application.Contracts.Data;

public class TableEntriesData
{
    public string ClubId { get; private set; }
    
    public int Position { get; private set; }
    public int Won { get; private set; }
    public int Drawn { get; private set; }
    public int Lost { get; private set; }
    public int GoalsFor { get; private set; }
    public int GoalsAgainst { get; private set; }
    public int Points { get; private set; }
    public int PlayedGames { get; private set; }
    public int GoalDifference { get; private set; }

}