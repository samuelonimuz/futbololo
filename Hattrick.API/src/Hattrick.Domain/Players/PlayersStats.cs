using Domaincrafters.Domain;

namespace Hattrick.Domain.Players;

public sealed class PlayerStatsId(string? id = "") : UuidEntityId(id)
{
    public static PlayerStatsId create() => new PlayerStatsId(Guid.NewGuid().ToString());
}

public class PlayerStats : Entity<PlayerStatsId>
{
    public PlayerId PlayerId { get; private set; }  // Foreign key naar Player
    public int Attacking { get; private set; }
    public int Defending { get; private set; }
    public int Passing { get; private set; }
    public int Dribbling { get; private set; }
    public int Pace { get; private set; }
    public int Stamina { get; private set; }
    public int Goalkeeping { get; private set; }
    public int Mental { get; private set; }

    // Navigation property terug naar Player
    public Player Player { get; private set; }

    public PlayerStats(
        PlayerStatsId id,
        PlayerId playerId,  // ← NIEUW: PlayerId parameter toevoegen
        int attacking,
        int defending,
        int passing,
        int dribbling,
        int pace,
        int stamina,
        int goalkeeping,
        int mental) : base(id)
    {
        PlayerId = playerId;  // ← PlayerId instellen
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
        PlayerId playerId,  // ← NIEUW: PlayerId parameter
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
            playerId,  // ← PlayerId meegeven
            attacking, defending, passing, dribbling, pace, stamina, goalkeeping, mental);

        stats.ValidateState();
        return stats;
    }

    public override void ValidateState()
    {
        int[] all = { Attacking, Defending, Passing, Dribbling, Pace, Stamina, Goalkeeping, Mental };
        if (all.Any(v => v < 0 || v > 99))
            throw new ArgumentOutOfRangeException("Stats", "All stats must be between 0 and 99.");
    }

    // Hook for stat-based training (small +1 bumps later)
    public void IncreaseStat(TrainingFocus focus)
    {
        switch (focus)
        {
            case TrainingFocus.Attacking:
                if (Attacking < 99) Attacking++;
                break;
            case TrainingFocus.Defending:
                if (Defending < 99) Defending++;
                break;
            case TrainingFocus.Passing:
                if (Passing < 99) Passing++;
                break;
            case TrainingFocus.Dribbling:
                if (Dribbling < 99) Dribbling++;
                break;
            case TrainingFocus.Pace:
                if (Pace < 99) Pace++;
                break;
            case TrainingFocus.Stamina:
                if (Stamina < 99) Stamina++;
                break;
            case TrainingFocus.Goalkeeping:
                if (Goalkeeping < 99) Goalkeeping++;
                break;
            case TrainingFocus.Mental:
                if (Mental < 99) Mental++;
                break;
        }
    }
}