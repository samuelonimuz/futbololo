using System.Diagnostics.CodeAnalysis;
using Domaincrafters.Domain;
using Hattrick.Domain.Clubs;

namespace Hattrick.Domain.Matches;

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
    // Isn't used
    [ExcludeFromCodeCoverage]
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
public class Lineup
{
    public string Name { get; private set; }

    public string FotoUrl { get; private set; }


    private readonly List<LineupPlayer> _startingLineup = new();
    private readonly List<LineupPlayer> _substitutes = new();

    public IReadOnlyCollection<LineupPlayer> StartingLineup => _startingLineup.AsReadOnly();
    // public IReadOnlyCollection<LineupPlayer> Substitutes   => _substitutes.AsReadOnly();

    [ExcludeFromCodeCoverage]
    private Lineup()
    {
    }

    private Lineup(
        string name,
        string fotoUrl,
        IEnumerable<LineupPlayer> startingLineup)
    {
        Name = name;
        FotoUrl = fotoUrl;
        _startingLineup = startingLineup.ToList();
    }

    public static Lineup Create(
        string name,
        string fotoUrl,
        IEnumerable<LineupPlayer> startingLineup)
    {
        var newLineup = new Lineup(
            name,
            fotoUrl,
            startingLineup);

        newLineup.ValidateState();
        return newLineup;
    }

    public void ValidateState()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("Name is required.", nameof(Name));

        if (_startingLineup.Count != 11)
            throw new ArgumentException("Exactly 11 starters are required.", nameof(StartingLineup));
        // TODO add more validations later
    }
}