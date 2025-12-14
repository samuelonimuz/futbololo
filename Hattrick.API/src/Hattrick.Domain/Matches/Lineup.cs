using Domaincrafters.Domain;
using Hattrick.Domain.Clubs;

namespace Hattrick.Domain.Matches;

public sealed class LineupId(string? id = "") : UuidEntityId(id)
{
    public static LineupId create() => new LineupId(Guid.NewGuid().ToString());
}

public enum LineupName
{
    _4_3_3,
    _4_2_3_1,
    _4_4_2,
    _4_1_4_1,
    _4_3_1_2,
    _3_5_2,
    _3_4_3,
    _5_3_2,
    _4_5_1
}

public static class LineupNameExtensions
{
    public static string ToCode(this LineupName name) => name switch
    {
        LineupName._4_3_3   => "4-3-3",
        LineupName._4_2_3_1 => "4-2-3-1",
        LineupName._4_4_2   => "4-4-2",
        LineupName._4_1_4_1 => "4-1-4-1",
        LineupName._4_3_1_2 => "4-3-1-2",
        LineupName._3_5_2   => "3-5-2",
        LineupName._3_4_3   => "3-4-3",
        LineupName._5_3_2   => "5-3-2",
        LineupName._4_5_1   => "4-5-1",
        _ => throw new ArgumentOutOfRangeException(nameof(name), name, null)
    };
}
public class Lineup : Entity<LineupId>
{
    public MatchId MatchId { get; private set; }
    public ClubId ClubId { get; private set; }

    public string Name { get; private set; }

    public string FotoUrl { get; private set; }

    public LineupProfileId LineupProfileId { get; private set; }

    private readonly List<LineupPlayer> _startingLineup = new();
    private readonly List<LineupPlayer> _substitutes = new();

    public IReadOnlyCollection<LineupPlayer> StartingLineup => _startingLineup.AsReadOnly();
    // public IReadOnlyCollection<LineupPlayer> Substitutes   => _substitutes.AsReadOnly();

    private Lineup(LineupId id) : base(id) { }

    public Lineup(
        LineupId id,
        MatchId matchId,
        ClubId clubId,
        string name,
        string fotoUrl,
        LineupProfileId lineupProfileId,
        IEnumerable<LineupPlayer> startingLineup) : base(id)
    {
        MatchId = matchId;
        ClubId = clubId;
        Name = name;
        FotoUrl = fotoUrl;
        LineupProfileId = lineupProfileId;
        _startingLineup = startingLineup.ToList();
    }
    
    // TODO: put back old one if new one fails, dont forget the create
    // public Lineup(
    //     LineupId id,
    //     MatchId matchId,
    //     ClubId clubId,
    //     string name,
    //     string fotoUrl,
    //     LineupProfileId lineupProfileId,
    //     IEnumerable<LineupPlayer> startingLineup,
    //     IEnumerable<LineupPlayer> substitutes) : base(id)
    // {
    //     MatchId = matchId;
    //     ClubId = clubId;
    //     Name = name;
    //     FotoUrl = fotoUrl;
    //     LineupProfileId = lineupProfileId;
    //     _startingLineup = startingLineup.ToList();
    //     _substitutes = substitutes.ToList();
    // }

    public static Lineup Create(
        MatchId matchId,
        ClubId clubId,
        string name,
        string fotoUrl,
        LineupProfileId lineupProfileId,
        IEnumerable<LineupPlayer> startingLineup,
        IEnumerable<LineupPlayer> substitutes)
    {
        var newLineup = new Lineup(
            LineupId.create(),
            matchId,
            clubId,
            name,
            fotoUrl,
            lineupProfileId,
            startingLineup);

        newLineup.ValidateState();
        return newLineup;
    }

    public override void ValidateState()
    {
        if (MatchId is null)
            throw new ArgumentNullException(nameof(MatchId), "MatchId is required.");
        if (ClubId is null)
            throw new ArgumentNullException(nameof(ClubId), "ClubId is required.");
        if (LineupProfileId is null)
            throw new ArgumentNullException(nameof(LineupProfileId), "LineupProfileId is required.");
        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("Name is required.", nameof(Name));

        if (_startingLineup.Count != 11)
            throw new ArgumentException("Exactly 11 starters are required.", nameof(StartingLineup));

        if (_startingLineup.Any(p => !p.IsStarter))
            throw new ArgumentException("All players in StartingLineup must have IsStarter=true.", nameof(StartingLineup));

        var allPlayers = _startingLineup.Concat(_substitutes).ToList();
        if (allPlayers.GroupBy(p => p.PlayerName).Any(g => g.Count() > 1))
            throw new ArgumentException("A player cannot appear twice in a lineup.", nameof(StartingLineup));

        if (!allPlayers.Any(p => p.PositionOnPitch.StartsWith("GK", StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException("Lineup must contain at least one goalkeeper.", nameof(StartingLineup));
    }
}