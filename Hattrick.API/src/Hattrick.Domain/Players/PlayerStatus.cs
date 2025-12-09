using Domaincrafter.Domaincrafter;

namespace Hattrick.Domain.Players;

public sealed class PlayerStatusId(string? id = "") : UuidEntityId(id)
{
    public static PlayerStatusId create() => new PlayerStatusId(Guid.NewGuid().ToString());
}

public class PlayerStatus : Entity<PlayerStatusId>
{
    public PlayerId PlayerId { get; private set; }

    public bool IsAvailable { get; private set; }
    public bool IsInjured { get; private set; }
    public DateOnly? InjuryUntil { get; private set; }

    /// 0–100 (0 fresh, 100 exhausted) used by match engine :contentReference[oaicite:9]{index=9}
    public int FatigueLevel { get; private set; }

    /// What this player is currently focusing in training :contentReference[oaicite:10]{index=10}
    public TrainingFocus TrainingFocus { get; private set; }

    /// 0–100 progress bar for micro-stat training
    public int TrainingProgress { get; private set; }

    /// 0–100 (used for morale bonuses in match engine) :contentReference[oaicite:11]{index=11}
    public int MoraleLevel { get; private set; }

    public int SuspensionMatchesLeft { get; private set; }

    private PlayerStatus(PlayerStatusId id) : base(id) { }

    public PlayerStatus(
        PlayerStatusId id,
        PlayerId playerId,
        bool isAvailable,
        bool isInjured,
        DateOnly? injuryUntil,
        int fatigueLevel,
        TrainingFocus trainingFocus,
        int trainingProgress,
        int moraleLevel,
        int suspensionMatchesLeft) : base(id)
    {
        PlayerId = playerId;
        IsAvailable = isAvailable;
        IsInjured = isInjured;
        InjuryUntil = injuryUntil;
        FatigueLevel = fatigueLevel;
        TrainingFocus = trainingFocus;
        TrainingProgress = trainingProgress;
        MoraleLevel = moraleLevel;
        SuspensionMatchesLeft = suspensionMatchesLeft;
    }

    public static PlayerStatus CreateFresh(PlayerId playerId)
    {
        var status = new PlayerStatus(
            PlayerStatusId.Create(),
            playerId,
            isAvailable: true,
            isInjured: false,
            injuryUntil: null,
            fatigueLevel: 0,
            trainingFocus: TrainingFocus.None,
            trainingProgress: 0,
            moraleLevel: 50,
            suspensionMatchesLeft: 0);

        status.ValidateState();
        return status;
    }

    public override void ValidateState()
    {
        if (PlayerId is null)
            throw new InvalidEntityStateException(this, nameof(PlayerId), "PlayerId is required.");

        if (FatigueLevel is < 0 or > 100)
            throw new InvalidEntityStateException(this, nameof(FatigueLevel), "FatigueLevel must be 0–100.");

        if (MoraleLevel is < 0 or > 100)
            throw new InvalidEntityStateException(this, nameof(MoraleLevel), "MoraleLevel must be 0–100.");

        if (TrainingProgress is < 0 or > 100)
            throw new InvalidEntityStateException(this, nameof(TrainingProgress), "TrainingProgress must be 0–100.");

        if (SuspensionMatchesLeft < 0)
            throw new InvalidEntityStateException(this, nameof(SuspensionMatchesLeft), "SuspensionMatchesLeft cannot be negative.");
    }

    // ---- Match engine for fatiguu
    public void ApplyMatchFatigue(int delta)
    {
        FatigueLevel = Math.Clamp(FatigueLevel + delta, 0, 100);
    }

    // ---- Later for training and recovery (cost money)

    public void RecoverFatigue(int amount)
    {
        FatigueLevel = Math.Clamp(FatigueLevel - amount, 0, 100);
    }
    // ---- Later for morale management but i think is simple to have it here in the future ;-)

    public void ChangeMorale(int delta)
    {
        MoraleLevel = Math.Clamp(MoraleLevel + delta, 0, 100);
    }
    // ---- Injury and suspension management, interesting for the match engine 

    public void SetInjury(DateOnly until)
    {
        IsInjured = true;
        InjuryUntil = until;
        IsAvailable = false;
    }
    // ---- THis happend in time, this can be implementent in the match engine and healing in the training system 

    public void ClearInjury()
    {
        IsInjured = false;
        InjuryUntil = null;
        IsAvailable = true;
    }

    public void StartSuspension(int matches)
    {
        SuspensionMatchesLeft = Math.Max(matches, 0);
        IsAvailable = SuspensionMatchesLeft == 0 && !IsInjured;
    }

    public void ConsumeSuspensionMatch()
    {
        if (SuspensionMatchesLeft <= 0) return;
        SuspensionMatchesLeft--;
        IsAvailable = SuspensionMatchesLeft == 0 && !IsInjured;
    }

    // ---- Training micro-loop hooks :contentReference[oaicite:13]{index=13}

    public void SetTrainingFocus(TrainingFocus focus)
    {
        TrainingFocus = focus;
        TrainingProgress = 0;
    }

    public bool AddTrainingProgress(int amount)
    {
        if (TrainingFocus is TrainingFocus.None or TrainingFocus.Recovery)
            return false;

        TrainingProgress = Math.Clamp(TrainingProgress + amount, 0, 100);
        return TrainingProgress >= 100;
    }

    public void ResetTrainingProgress()
    {
        TrainingProgress = 0;
    }
}