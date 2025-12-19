namespace Hattrick.Domain.Clubs;

public sealed class DefaultClubSetupPolicy : IClubSetupPolicy
{
    public string GetSeasonGoal(Tier tier) => tier switch
    {
        Tier.SS => SeasonGoals.WinLeague,
        Tier.S  => SeasonGoals.Top3,
        Tier.A  => SeasonGoals.Top5,
        Tier.B  => SeasonGoals.TopHalf,
        Tier.C  => SeasonGoals.AvoidRelegation,
        Tier.D  => SeasonGoals.AvoidRelegation,
        _       => SeasonGoals.TopHalf
    };

    public ClubFinances GetInitialFinances(Tier tier) => tier switch
    {
        Tier.SS => ClubFinances.Create(25_000_000m, 2_000_000m),
        Tier.S  => ClubFinances.Create(15_000_000m, 1_500_000m),
        Tier.A  => ClubFinances.Create(8_000_000m, 1_000_000m),
        Tier.B  => ClubFinances.Create(4_000_000m, 700_000m),
        Tier.C  => ClubFinances.Create(1_500_000m, 450_000m),
        Tier.D  => ClubFinances.Create(500_000m, 250_000m),
        _       => ClubFinances.Create(0m, 0m)
    };
}