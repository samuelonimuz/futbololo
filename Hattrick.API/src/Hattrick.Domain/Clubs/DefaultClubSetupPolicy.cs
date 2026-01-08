using System.Diagnostics.CodeAnalysis;

namespace Hattrick.Domain.Clubs;

[ExcludeFromCodeCoverage]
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
        Tier.SS => ClubFinances.Create(initialBalance: 40_000_000m, transferBudget: 25_000_000m, wageBudget: 2_000_000m),
        Tier.S  => ClubFinances.Create(initialBalance: 25_000_000m, transferBudget: 15_000_000m, wageBudget: 1_500_000m),
        Tier.A  => ClubFinances.Create(initialBalance: 12_000_000m, transferBudget:  8_000_000m, wageBudget: 1_000_000m),
        Tier.B  => ClubFinances.Create(initialBalance:  6_000_000m, transferBudget:  4_000_000m, wageBudget:   700_000m),
        Tier.C  => ClubFinances.Create(initialBalance:  2_500_000m, transferBudget:  1_500_000m, wageBudget:   450_000m),
        Tier.D  => ClubFinances.Create(initialBalance:  1_000_000m, transferBudget:    500_000m, wageBudget:   250_000m),
        _       => ClubFinances.Create(0m, 0m, 0m)
    };
}