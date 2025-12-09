using Domaincrafter.Domaincrafter;

namespace Hattrick.Domain.Players;

public sealed class PlayerSeasonStatsId(string? id = "") : UuidEntityId(id)
{
    public static PlayerSeasonStatsId create() => new PlayerSeasonStatsId(Guid.NewGuid().ToString());
}

public class PlayerSeasonStats : Entity<PlayerSeasonStatsId>
{
    public PlayerId PlayerId { get; private set; }
    public SeasonId SeasonId { get; private set; }
    public LeagueId LeagueId { get; private set; }

    public int MatchesPlayed { get; private set; }
    public int MinutesPlayed { get; private set; }

    public int Goals { get; private set; }
    public int Assists { get; private set; }

    public int YellowCards { get; private set; }
    public int RedCards { get; private set; }

    public double? AverageRating { get; private set; }

    private PlayerSeasonStats(PlayerSeasonStatsId id) : base(id) { }

    public PlayerSeasonStats(
        PlayerSeasonStatsId id,
        PlayerId playerId,
        SeasonId seasonId,
        LeagueId leagueId,
        int matchesPlayed,
        int minutesPlayed,
        int goals,
        int assists,
        int yellowCards,
        int redCards,
        double? averageRating) : base(id)
    {
        PlayerId = playerId;
        SeasonId = seasonId;
        LeagueId = leagueId;
        MatchesPlayed = matchesPlayed;
        MinutesPlayed = minutesPlayed;
        Goals = goals;
        Assists = assists;
        YellowCards = yellowCards;
        RedCards = redCards;
        AverageRating = averageRating;
    }

    public static PlayerSeasonStats Create(PlayerId playerId, SeasonId seasonId, LeagueId leagueId)
    {
        var stats = new PlayerSeasonStats(
            PlayerSeasonStatsId.Create(),
            playerId,
            seasonId,
            leagueId,
            0, 0, 0, 0, 0, 0, null);

        stats.ValidateState();
        return stats;
    }

    public override void ValidateState()
    {
        if (PlayerId is null)
            throw new InvalidEntityStateException(this, nameof(PlayerId), "PlayerId is required.");
        if (SeasonId is null)
            throw new InvalidEntityStateException(this, nameof(SeasonId), "SeasonId is required.");
        if (LeagueId is null)
            throw new InvalidEntityStateException(this, nameof(LeagueId), "LeagueId is required.");
        if (MatchesPlayed < 0 || MinutesPlayed < 0)
            throw new InvalidEntityStateException(this, "Counts", "Matches and minutes cannot be negative.");
    }

}