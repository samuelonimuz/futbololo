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

    private TableEntry(ClubId clubId)
    {
        ClubId = clubId;
        Position = 0;
        Won = 0;
        Drawn = 0;
        Lost = 0;
        GoalsFor = 0;
        GoalsAgainst = 0;
        Points = 0;
    }

    public static TableEntry Create(ClubId clubId)
    {
        if(clubId is null) throw new ArgumentNullException(nameof(clubId));
        return new TableEntry(clubId);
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