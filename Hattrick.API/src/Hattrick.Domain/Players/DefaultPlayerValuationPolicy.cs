using Hattrick.Domain.Clubs;
using Hattrick.Domain.Finances;

namespace Hattrick.Domain.Players;

public sealed class DefaultPlayerValuationPolicy : IPlayerValuationPolicy
{
    private const decimal BaseScale = 120_000m;
    private const decimal MinimumValue = 25_000m;
    private const decimal MaximumValue = 35_000_000m;
    private const decimal RoundingStep = 5_000m;

    public Money CalculateMarketValue(PlayerPosition position, int age, PlayerStats stats, Tier clubTier)
    {
        var tierMultiplier = GetTierMultiplier(clubTier);
        var positionMultiplier = GetPositionMultiplier(position);
        var ageMultiplier = GetAgeMultiplier(age);
        var ratingMultiplier = GetRatingMultiplier(GetPositionRating(position, stats));

        var rawValue = CalculateRawValue(tierMultiplier, positionMultiplier, ageMultiplier, ratingMultiplier);
        var clampedValue = Clamp(rawValue, MinimumValue, MaximumValue);
        var roundedValue = RoundToNearest(clampedValue, RoundingStep);

        return new Money(roundedValue);
    }

    private static decimal GetTierMultiplier(Tier clubTier) => clubTier switch
    {
        Tier.SS => 1.35m,
        Tier.S  => 1.20m,
        Tier.A  => 1.00m,
        Tier.B  => 0.85m,
        Tier.C  => 0.70m,
        Tier.D  => 0.55m,
        _ => 1.00m
    };

    private static decimal GetPositionMultiplier(PlayerPosition position) => position switch
    {
        PlayerPosition.GK => 0.85m,
        PlayerPosition.CB or PlayerPosition.LB or PlayerPosition.RB or PlayerPosition.LWB or PlayerPosition.RWB => 0.95m,
        PlayerPosition.CDM or PlayerPosition.CM => 1.00m,
        PlayerPosition.CAM or PlayerPosition.LM or PlayerPosition.RM => 1.08m,
        PlayerPosition.LW or PlayerPosition.RW => 1.15m,
        PlayerPosition.CF or PlayerPosition.ST or PlayerPosition.LF or PlayerPosition.RF => 1.25m,
        _ => 1.00m
    };

    private static decimal CalculateRawValue(decimal tierMultiplier, decimal positionMultiplier, decimal ageMultiplier, decimal ratingMultiplier)
        => BaseScale * ratingMultiplier * ageMultiplier * positionMultiplier * tierMultiplier;

    private static decimal GetAgeMultiplier(int age)
    {
        if (age <= 17) return 1.10m;
        if (age <= 20) return 1.25m;
        if (age <= 23) return 1.45m;
        if (age <= 27) return 1.60m; // peak
        if (age <= 30) return 1.25m;
        if (age <= 33) return 0.95m;
        return 0.70m;
    }

    private static decimal GetRatingMultiplier(int rating)
    {
        // ratings around:
        // 60 => ~1.0
        // 70 => ~2.0
        // 80 => ~4.0
        // 90 => ~8.0
        // This gives a nice “football feel” without exploding too hard.
        var x = Math.Clamp(rating, 40, 99) - 60; // -20..39
        return (decimal)Math.Pow(1.07, (double)x); // exponential growth
    }

    private static int GetPositionRating(PlayerPosition pos, PlayerStats s)
    {
        decimal rating = pos switch
        {
            PlayerPosition.GK =>
                0.55m * s.Goalkeeping + 0.20m * s.Mental + 0.15m * s.Passing + 0.10m * s.Stamina,

            PlayerPosition.CB =>
                0.40m * s.Defending + 0.20m * s.Mental + 0.15m * s.Stamina + 0.15m * s.Passing + 0.10m * s.Pace,

            PlayerPosition.LB or PlayerPosition.RB or PlayerPosition.LWB or PlayerPosition.RWB =>
                0.30m * s.Defending + 0.20m * s.Pace + 0.15m * s.Passing + 0.15m * s.Stamina + 0.10m * s.Dribbling + 0.10m * s.Mental,

            PlayerPosition.CDM =>
                0.30m * s.Defending + 0.25m * s.Passing + 0.15m * s.Mental + 0.15m * s.Stamina + 0.15m * s.Pace,

            PlayerPosition.CM =>
                0.30m * s.Passing + 0.20m * s.Dribbling + 0.15m * s.Stamina + 0.15m * s.Mental + 0.10m * s.Attacking + 0.10m * s.Defending,

            PlayerPosition.CAM =>
                0.30m * s.Passing + 0.25m * s.Dribbling + 0.20m * s.Attacking + 0.15m * s.Mental + 0.10m * s.Pace,

            PlayerPosition.LM or PlayerPosition.RM or PlayerPosition.LW or PlayerPosition.RW =>
                0.30m * s.Pace + 0.25m * s.Dribbling + 0.20m * s.Attacking + 0.15m * s.Passing + 0.10m * s.Stamina,

            PlayerPosition.CF or PlayerPosition.ST or PlayerPosition.LF or PlayerPosition.RF =>
                0.40m * s.Attacking + 0.25m * s.Pace + 0.20m * s.Dribbling + 0.10m * s.Mental + 0.05m * s.Passing,

            _ =>
                (s.Attacking + s.Defending + s.Passing + s.Dribbling + s.Pace + s.Stamina + s.Goalkeeping + s.Mental) / 8m
        };

        return (int)Math.Round(rating);
    }

    private static decimal Clamp(decimal v, decimal min, decimal max)
    {
        if (v < min) return min;
        if (v > max) return max;

        return v;
    }


    private static decimal RoundToNearest(decimal value, decimal step)
        => Math.Round(value / step, MidpointRounding.AwayFromZero) * step;
}