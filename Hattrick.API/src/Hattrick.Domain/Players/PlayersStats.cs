using Domaincrafters.Domain;

namespace Hattrick.Domain.Players;

public sealed class PlayerStatsId(string? id = "") : UuidEntityId(id)
{
    public static PlayerStatsId Create(string id = "") => new PlayerStatsId(id);
}

public class PlayerStats
{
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
        int attacking,
        int defending,
        int passing,
        int dribbling,
        int pace,
        int stamina,
        int goalkeeping,
        int mental)
    {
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
            attacking, defending, passing, dribbling, pace, stamina, goalkeeping, mental);

        return stats;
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