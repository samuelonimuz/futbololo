using Domaincrafter.Domaincrafter;

public sealed class LineupPlayerId(string? id = "") : UuidEntityId(id)
{
    public static LineupPlayerId Create() => new LineupPlayerId(Guid.NewGuid().ToString());
}

public class LineupPlayer : Entity<LineupPlayerId>
{
    public LineupId LineupId { get; private set; }
    public PlayerId PlayerId { get; private set; }

    /// Position key "GK", "RB", "CB-L", "ST-C"
    public string PositionOnPitch { get; private set; }

    public bool IsStarter { get; private set; }
    public int ShirtNumber { get; private set; }

    private LineupPlayer(LineupPlayerId id) : base(id) { }

    public LineupPlayer(
        LineupPlayerId id,
        LineupId lineupId,
        PlayerId playerId,
        string positionOnPitch,
        bool isStarter,
        int shirtNumber) : base(id)
    {
        LineupId = lineupId;
        PlayerId = playerId;
        PositionOnPitch = positionOnPitch;
        IsStarter = isStarter;
        ShirtNumber = shirtNumber;
    }

    public static LineupPlayer Create(
        LineupId lineupId,
        PlayerId playerId,
        string positionOnPitch,
        bool isStarter,
        int shirtNumber)
        => new LineupPlayer(
            LineupPlayerId.Create(),
            lineupId,
            playerId,
            positionOnPitch,
            isStarter,
            shirtNumber);

    public override void ValidateState()
    {
        if (PlayerId is null)
            throw new InvalidEntityStateException(this, nameof(PlayerId), "PlayerId is required.");
        if (string.IsNullOrWhiteSpace(PositionOnPitch))
            throw new InvalidEntityStateException(this, nameof(PositionOnPitch), "PositionOnPitch required.");
        if (ShirtNumber is < 1 or > 99)
            throw new InvalidEntityStateException(this, nameof(ShirtNumber), "ShirtNumber must be between 1 and 99.");
    }
}