using Domaincrafters.Domain;
using Hattrick.Domain.Players;


namespace Hattrick.Domain.Matches;

public sealed class LineupPlayerId(string? id = "") : UuidEntityId(id)
{
    public static LineupPlayerId Create() => new LineupPlayerId(Guid.NewGuid().ToString());
}

public class LineupPlayer : Entity<LineupPlayerId>
{
    public LineupId LineupId { get; private set; }
    public string PlayerName { get; private set; }

    /// Position key "GK", "RB", "CB-L", "ST-C"
    public string PositionOnPitch { get; private set; }

    public bool IsStarter { get; private set; }
    public int ShirtNumber { get; private set; }

    private LineupPlayer(LineupPlayerId id) : base(id) { }

    public LineupPlayer(
        LineupPlayerId id,
        LineupId lineupId,
        string playerName,
        string positionOnPitch,
        bool isStarter,
        int shirtNumber) : base(id)
    {
        LineupId = lineupId;
        PlayerName = playerName;
        PositionOnPitch = positionOnPitch;
        IsStarter = isStarter;
        ShirtNumber = shirtNumber;
    }

    public static LineupPlayer Create(
        LineupId lineupId,
        string playerName,
        string positionOnPitch,
        bool isStarter,
        int shirtNumber)
        => new LineupPlayer(
            LineupPlayerId.Create(),
            lineupId,
            playerName,
            positionOnPitch,
            isStarter,
            shirtNumber);

    public override void ValidateState()
    {
        if (PlayerName is null or "")
            throw new ArgumentNullException(nameof(PlayerId), "Player name is required.");
        if (string.IsNullOrWhiteSpace(PositionOnPitch))
            throw new ArgumentException("PositionOnPitch required.", nameof(PositionOnPitch));
        if (ShirtNumber is < 1 or > 99)
            throw new ArgumentOutOfRangeException(nameof(ShirtNumber), "ShirtNumber must be between 1 and 99.");
    }
}