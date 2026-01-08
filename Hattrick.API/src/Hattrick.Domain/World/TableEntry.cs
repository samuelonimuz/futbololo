using System.Diagnostics.CodeAnalysis;
using Hattrick.Domain.Clubs;

namespace Hattrick.Domain.World;

public class TableEntry
{
    public ClubId ClubId { get; private set; }
    
    public int Position { get; private set; }
    public int Won { get; private set; }
    public int Drawn { get; private set; }
    public int Lost { get; private set; }
    public int GoalsFor { get; private set; }
    public int GoalsAgainst { get; private set; }
    public int Points { get; private set; }
    public int PlayedGames => Won + Drawn + Lost;
    public int GoalDifference => GoalsFor - GoalsAgainst;

    private TableEntry(ClubId clubId, int position, int won,  int drawn, int lost, int goalsFor, int goalsAgainst, int points)
    {
        ClubId = clubId;
        Position = position;
        Won = won;
        Drawn = drawn;
        Lost = lost;
        GoalsFor = goalsFor;
        GoalsAgainst = goalsAgainst;
        Points = points;
    }
    
    [ExcludeFromCodeCoverage]
    public TableEntry() { }
    
    public static TableEntry Create(ClubId clubId, int position = 0, int won = 0,  int drawn = 0, int lost = 0, int goalsFor = 0, int goalsAgainst = 0, int points = 0)
    {
        if(clubId is null) throw new ArgumentNullException(nameof(clubId));

        return new TableEntry(
            clubId,
            position,
            won, drawn, lost, goalsFor, goalsAgainst, points);
    }
    public static TableEntry Create(string clubId, int position = 0, int won = 0,  int drawn = 0, int lost = 0, int goalsFor = 0, int goalsAgainst = 0, int points = 0)
    {
        if(clubId is null) throw new ArgumentNullException(nameof(clubId));

        return new TableEntry(
            new ClubId(clubId),
            position,
            won, drawn, lost, goalsFor, goalsAgainst, points);
    }
    
    public void RecordMatch(int goalsFor, int goalsAgainst)
    {
        ValidateState(goalsFor, goalsAgainst);
        GoalsFor += goalsFor;
        GoalsAgainst += goalsAgainst;

        if (goalsFor > goalsAgainst)
        {
            Won++;
            Points += 3;
        }
        else if (goalsFor == goalsAgainst)
        {
            Drawn++;
            Points += 1;
        }
        else
        {
            Lost++;
        }
    }
    public void UpdatePosition(int position)
    {
        if(position <= 0) throw new ArgumentOutOfRangeException(nameof(position), "Position must be greater than zero.");
        Position = position;
    }
    
    private void ValidateState(int goalsFor, int goalsAgainst)
    {
        if (goalsFor < 0) throw new ArgumentOutOfRangeException(nameof(goalsFor), "GoalsFor cannot be negative.");
        if (goalsAgainst < 0) throw new ArgumentOutOfRangeException(nameof(goalsAgainst), "GoalsAgainst cannot be negative.");
    }
}