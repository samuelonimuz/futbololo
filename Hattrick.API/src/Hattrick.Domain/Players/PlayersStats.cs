using Domaincrafters.Domain;

namespace Hattrick.Domain.Players;

public sealed class PlayerStatsId(string? id = "") : UuidEntityId(id)
{
    public static PlayerStatsId create() => new PlayerStatsId(Guid.NewGuid().ToString());
}

public class PlayerStats : Entity<PlayerStatsId>
{
    int MAX_STAT_VALUE = 99;
    public PlayerId PlayerId { get; private set; }

    public int Attacking { get; private set; }
    public int Defending { get; private set; }
    public int Passing { get; private set; }
    public int Dribbling { get; private set; }
    public int Pace { get; private set; }
    public int Stamina { get; private set; }
    public int Goalkeeping { get; private set; }
    public int Mental { get; private set; }

    private PlayerStats(PlayerStatsId id) : base(id) { }

    public PlayerStats(
        PlayerStatsId id,
        PlayerId playerId,
        int attacking,
        int defending,
        int passing,
        int dribbling,
        int pace,
        int stamina,
        int goalkeeping,
        int mental) : base(id)
    {
        PlayerId = playerId;
        Attacking = attacking;
        Defending = defending;
        Passing = passing;
        Dribbling = dribbling;
        Pace = pace;
        Stamina = stamina;
        Goalkeeping = goalkeeping;
        Mental = mental;
    }

    public static PlayerStats Create(
        PlayerId playerId,
        int attacking,
        int defending,
        int passing,
        int dribbling,
        int pace,
        int stamina,
        int goalkeeping,
        int mental)
    {
        var stats = new PlayerStats(
            PlayerStatsId.create(),
            playerId,
            attacking, defending, passing, dribbling, pace, stamina, goalkeeping, mental);

        stats.ValidateState();
        return stats;
    }

    public override void ValidateState()
    {
        if (PlayerId is null)
            throw new ArgumentNullException(nameof(PlayerId), "PlayerId is required.");

        int[] all = { Attacking, Defending, Passing, Dribbling, Pace, Stamina, Goalkeeping, Mental };
        if (all.Any(v => v is < 0 or > MAX_STAT_VALUE))
            throw new ArgumentOutOfRangeException("Stats", "All stats must be between 0 and 99.");
    }

    // Hook for stat-based training (small +1 bumps later)
    public void IncreaseStat(TrainingFocus focus)
    {
        switch (focus)
        {
            case TrainingFocus.Attacking:
                if (Attacking < MAX_STAT_VALUE) Attacking++;
                break;
            case TrainingFocus.Defending:
                if (Defending < MAX_STAT_VALUE) Defending++;
                break;
            case TrainingFocus.Passing:
                if (Passing < MAX_STAT_VALUE) Passing++;
                break;
            case TrainingFocus.Dribbling:
                if (Dribbling < MAX_STAT_VALUE) Dribbling++;
                break;
            case TrainingFocus.Pace:
                if (Pace < MAX_STAT_VALUE) Pace++;
                break;
            case TrainingFocus.Stamina:
                if (Stamina < MAX_STAT_VALUE) Stamina++;
                break;
            case TrainingFocus.Goalkeeping:
                if (Goalkeeping < MAX_STAT_VALUE) Goalkeeping++;
                break;
            case TrainingFocus.Mental:
                if (Mental < MAX_STAT_VALUE) Mental++;
                break;
        }
    }
}
