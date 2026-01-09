using System.Diagnostics.CodeAnalysis;
using Hattrick.Domain.Clubs;

namespace Hattrick.Domain.World;

public sealed class TableEntry
{
    public ClubId ClubId { get; private set; } = default!; // EF
    public int Position { get; private set; }

    public int Won { get; private set; }
    public int Drawn { get; private set; }
    public int Lost { get; private set; }

    public int GoalsFor { get; private set; }
    public int GoalsAgainst { get; private set; }

    public int Points { get; private set; }

    public int PlayedGames => Won + Drawn + Lost;
    public int GoalDifference => GoalsFor - GoalsAgainst;

    // Required by EF
    private TableEntry() { }

    private TableEntry(
        ClubId clubId,
        int position,
        int won,
        int drawn,
        int lost,
        int goalsFor,
        int goalsAgainst,
        int points)
    {
        ClubId = clubId ?? throw new ArgumentNullException(nameof(clubId));

        SetPosition(position);

        Won = won;
        Drawn = drawn;
        Lost = lost;

        GoalsFor = goalsFor;
        GoalsAgainst = goalsAgainst;

        Points = points;
    }

    public static TableEntry CreateFull(
        string clubId,
        int position,
        int won,
        int drawn,
        int lost,
        int goalsFor,
        int goalsAgainst,
        int points)
    {
        GuardNonNegative(won, nameof(won));
        GuardNonNegative(drawn, nameof(drawn));
        GuardNonNegative(lost, nameof(lost));
        GuardNonNegative(goalsFor, nameof(goalsFor));
        GuardNonNegative(goalsAgainst, nameof(goalsAgainst));
        GuardNonNegative(points, nameof(points));

        return new TableEntry(
            Clubs.ClubId.Create(clubId),
            position,
            won,
            drawn,
            lost,
            goalsFor,
            goalsAgainst,
            points);
    }

    /// <summary>
    /// Convenience overload when only the club is known.
    /// </summary>
    public static TableEntry Create(ClubId clubId, int position = 0) =>
        new(clubId, position, 0, 0, 0, 0, 0, 0);

    public void RecordMatch(int goalsFor, int goalsAgainst)
    {
        GuardNonNegative(goalsFor, nameof(goalsFor));
        GuardNonNegative(goalsAgainst, nameof(goalsAgainst));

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

    public void UpdatePosition(int position) => SetPosition(position);

    private void SetPosition(int position)
    {
        if (position < 0)
            throw new ArgumentOutOfRangeException(nameof(position), "Position cannot be negative.");

        Position = position;
    }

    private static void GuardNonNegative(int value, string name)
    {
        if (value < 0)
            throw new ArgumentOutOfRangeException(name, "Value cannot be negative.");
    }
}
