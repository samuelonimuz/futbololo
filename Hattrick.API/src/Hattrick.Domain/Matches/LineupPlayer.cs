using Domaincrafters.Domain;
using Hattrick.Domain.Players;


namespace Hattrick.Domain.Matches;

public class LineupPlayer
{
    public string FullName { get; private set; }
    /// Position key "GK", "RB", "CB-L", "ST-C"
    public PlayerPosition PositionOnPitch { get; private set; }

    public PlayerStats Stats { get; private set; }
    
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
    {
        LineupPlayer lineupPlayer = new LineupPlayer(
            fullName,
            positionOnPitch,
            shirtNumber,
            stats);
        lineupPlayer.ValidateState();
        return lineupPlayer;
    }

    private void ValidateState()
    {
        if (string.IsNullOrWhiteSpace(FullName))
            throw new ArgumentException("Name is required.");
        
        if (string.IsNullOrWhiteSpace(PositionOnPitch.ToString()))
            throw new ArgumentException("PositionOnPitch is required.");
        
        if (string.IsNullOrWhiteSpace(ShirtNumber.ToString()))
            throw new ArgumentException("ShirtNumber is required.");
        
        if (string.IsNullOrWhiteSpace(Stats.ToString()))
            throw new ArgumentException("Stats is required.");
    }
}