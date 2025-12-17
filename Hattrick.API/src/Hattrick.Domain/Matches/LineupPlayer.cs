using Domaincrafters.Domain;
using Hattrick.Domain.Players;


namespace Hattrick.Domain.Matches;

public class LineupPlayer
{
    public string FullName { get; private set; }
    /// Position key "GK", "RB", "CB-L", "ST-C"
    public PlayerPosition PositionOnPitch { get; private set; }

    public PlayerStats Stats { get; private set; } = default!;
    // TODO add status later
    public int ShirtNumber { get; private set; }

    private LineupPlayer(
        string fullName,
        PlayerPosition positionOnPitch,
        int shirtNumber,
        PlayerStats stats)
    {
        FullName = fullName;
        PositionOnPitch = positionOnPitch;
        ShirtNumber = shirtNumber;
        Stats = stats;
    }

    public static LineupPlayer Create(
        string fullName,
        PlayerPosition positionOnPitch,
        int shirtNumber,
        PlayerStats stats)
        => new LineupPlayer(
            fullName,
            positionOnPitch,
            shirtNumber,
            stats);
}