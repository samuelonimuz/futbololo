using Hattrick.Domain.Players;

namespace Hattrick.UnitTests.Domain.Players;

public class PlayerStatusTests
{
    [Fact]
    public void CreateFresh_SetsDefaults()
    {
        var playerId = PlayerId.Create("p1");

        var status = PlayerStatus.CreateFresh(playerId);

        Assert.True(status.IsAvailable);
        Assert.False(status.IsInjured);
        Assert.Null(status.InjuryUntil);
        Assert.Equal(0, status.FatigueLevel);
        Assert.Equal(TrainingFocus.None, status.TrainingFocus);
        Assert.Equal(0, status.TrainingProgress);
        Assert.Equal(50, status.MoraleLevel);
        Assert.Equal(0, status.SuspensionMatchesLeft);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void ValidateState_InvalidFatigue_Throws(int fatigue)
    {
        var s = new PlayerStatus(
            playerId: PlayerId.Create("p1"),
            isAvailable: true,
            isInjured: false,
            injuryUntil: null,
            fatigueLevel: fatigue,
            trainingFocus: TrainingFocus.None,
            trainingProgress: 0,
            moraleLevel: 50,
            suspensionMatchesLeft: 0);

        Assert.Throws<ArgumentOutOfRangeException>(() => s.ValidateState());
    }

    [Fact]
    public void ApplyMatchFatigue_ClampsBetween0And100()
    {
        var status = PlayerStatus.CreateFresh(PlayerId.Create("p1"));

        status.ApplyMatchFatigue(120);
        Assert.Equal(100, status.FatigueLevel);

        status.ApplyMatchFatigue(-250);
        Assert.Equal(0, status.FatigueLevel);
    }

    [Fact]
    public void RecoverFatigue_ClampsBetween0And100()
    {
        var status = PlayerStatus.CreateFresh(PlayerId.Create("p1"));

        status.ApplyMatchFatigue(80);
        status.RecoverFatigue(30);
        Assert.Equal(50, status.FatigueLevel);

        status.RecoverFatigue(999);
        Assert.Equal(0, status.FatigueLevel);
    }

    [Fact]
    public void ChangeMorale_ClampsBetween0And100()
    {
        var status = PlayerStatus.CreateFresh(PlayerId.Create("p1"));

        status.ChangeMorale(1000);
        Assert.Equal(100, status.MoraleLevel);

        status.ChangeMorale(-1000);
        Assert.Equal(0, status.MoraleLevel);
    }

    [Fact]
    public void SetInjury_MakesPlayerUnavailable()
    {
        var status = PlayerStatus.CreateFresh(PlayerId.Create("p1"));
        var until = new DateOnly(2026, 1, 1);

        status.SetInjury(until);

        Assert.True(status.IsInjured);
        Assert.Equal(until, status.InjuryUntil);
        Assert.False(status.IsAvailable);
    }

    [Fact]
    public void ClearInjury_MakesPlayerAvailable()
    {
        var status = PlayerStatus.CreateFresh(PlayerId.Create("p1"));
        status.SetInjury(new DateOnly(2026, 1, 1));

        status.ClearInjury();

        Assert.False(status.IsInjured);
        Assert.Null(status.InjuryUntil);
        Assert.True(status.IsAvailable);
    }

    [Fact]
    public void StartSuspension_SetsMatchesAndAvailability()
    {
        var status = PlayerStatus.CreateFresh(PlayerId.Create("p1"));

        status.StartSuspension(2);

        Assert.Equal(2, status.SuspensionMatchesLeft);
        Assert.False(status.IsAvailable);
    }

    [Fact]
    public void ConsumeSuspensionMatch_DecreasesAndBecomesAvailableWhenZero()
    {
        var status = PlayerStatus.CreateFresh(PlayerId.Create("p1"));
        status.StartSuspension(2);

        status.ConsumeSuspensionMatch();
        Assert.Equal(1, status.SuspensionMatchesLeft);
        Assert.False(status.IsAvailable);

        status.ConsumeSuspensionMatch();
        Assert.Equal(0, status.SuspensionMatchesLeft);
        Assert.True(status.IsAvailable);
    }

    [Fact]
    public void SetTrainingFocus_ResetsProgress()
    {
        var status = PlayerStatus.CreateFresh(PlayerId.Create("p1"));

        status.SetTrainingFocus(TrainingFocus.Attacking);
        Assert.Equal(TrainingFocus.Attacking, status.TrainingFocus);
        Assert.Equal(0, status.TrainingProgress);
    }

    [Fact]
    public void AddTrainingProgress_NoneOrRecovery_ReturnsFalseAndDoesNotProgress()
    {
        var status = PlayerStatus.CreateFresh(PlayerId.Create("p1"));

        status.SetTrainingFocus(TrainingFocus.None);
        var completed = status.AddTrainingProgress(50);
        Assert.False(completed);
        Assert.Equal(0, status.TrainingProgress);

        status.SetTrainingFocus(TrainingFocus.Recovery);
        completed = status.AddTrainingProgress(50);
        Assert.False(completed);
        Assert.Equal(0, status.TrainingProgress);
    }

    [Fact]
    public void AddTrainingProgress_Reaches100_ReturnsTrueAndClamps()
    {
        var status = PlayerStatus.CreateFresh(PlayerId.Create("p1"));
        status.SetTrainingFocus(TrainingFocus.Passing);

        var completed = status.AddTrainingProgress(60);
        Assert.False(completed);
        Assert.Equal(60, status.TrainingProgress);

        completed = status.AddTrainingProgress(60);
        Assert.True(completed);
        Assert.Equal(100, status.TrainingProgress);
    }

    [Fact]
    public void ResetTrainingProgress_SetsToZero()
    {
        var status = PlayerStatus.CreateFresh(PlayerId.Create("p1"));
        status.SetTrainingFocus(TrainingFocus.Dribbling);
        status.AddTrainingProgress(80);

        status.ResetTrainingProgress();

        Assert.Equal(0, status.TrainingProgress);
    }
}