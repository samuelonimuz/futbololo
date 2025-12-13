using Hattrick.Domain.Players;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Vendors.Seeders;

public static class PlayerStatsSeeder
{
    public static async Task SeedAsync(DomainContextBase db)
    {
        // idempotent: only seed missing stats
        var playersMissingStats = await db.Players
            .Where(p => !db.PlayerStats.Any(s => s.PlayerId == p.Id))
            .ToListAsync();

        if (playersMissingStats.Count == 0) return;

        var statsToAdd = new List<PlayerStats>();

        foreach (var p in playersMissingStats)
        {
            int age = CalculateAge(p.DateOfBirth);

            // deterministic randomness per player => stable across runs
            var rng = new Random(HashCode.Combine(p.Id.Value));

            var generated = GenerateStats(p.NaturalPosition, age, rng);

            statsToAdd.Add(PlayerStats.Create(
                playerId: p.Id,
                attacking: generated.Attacking,
                defending: generated.Defending,
                passing: generated.Passing,
                dribbling: generated.Dribbling,
                pace: generated.Pace,
                stamina: generated.Stamina,
                goalkeeping: generated.Goalkeeping,
                mental: generated.Mental
            ));
        }

        await db.PlayerStats.AddRangeAsync(statsToAdd);
        await db.SaveChangesAsync();
    }

    // ---------------- Core logic ----------------

    private static (int Attacking, int Defending, int Passing, int Dribbling, int Pace, int Stamina, int Goalkeeping, int Mental)
        GenerateStats(PlayerPosition pos, int age, Random rng)
    {
        var role = GetRole(pos);

        // FIFA-like "overall band" depending on role, then stats derived from it.
        // If you want tiers to matter later, you can add +X based on club tier.
        int baseOverall = role switch
        {
            Role.GK  => Rand(rng, 52, 78),
            Role.DEF => Rand(rng, 50, 77),
            Role.MID => Rand(rng, 52, 80),
            Role.FWD => Rand(rng, 54, 82),
            _ => Rand(rng, 50, 75),
        };

        // Age curve modifiers (peak ~27)
        var ageMod = AgeModifiers(age);

        // Role target weights (sum doesn’t need to be 1; it’s “importance”)
        var w = RoleWeights(role);

        int attacking = StatFrom(baseOverall, w.Attacking, rng) + ageMod.Attacking;
        int defending = StatFrom(baseOverall, w.Defending, rng) + ageMod.Defending;
        int passing   = StatFrom(baseOverall, w.Passing,   rng) + ageMod.Passing;
        int dribbling = StatFrom(baseOverall, w.Dribbling, rng) + ageMod.Dribbling;
        int pace      = StatFrom(baseOverall, w.Pace,      rng) + ageMod.Pace;
        int stamina   = StatFrom(baseOverall, w.Stamina,   rng) + ageMod.Stamina;
        int gk        = StatFrom(baseOverall, w.Goalkeeping,rng) + ageMod.Goalkeeping;
        int mental    = StatFrom(baseOverall, w.Mental,    rng) + ageMod.Mental;

        // clamp
        return (
            Clamp(attacking), Clamp(defending), Clamp(passing), Clamp(dribbling),
            Clamp(pace), Clamp(stamina), Clamp(gk), Clamp(mental)
        );
    }

    private static Role GetRole(PlayerPosition pos) => pos switch
    {
        PlayerPosition.GK => Role.GK,

        PlayerPosition.CB or PlayerPosition.LB or PlayerPosition.RB
        or PlayerPosition.LWB or PlayerPosition.RWB => Role.DEF,

        PlayerPosition.CDM or PlayerPosition.CM or PlayerPosition.CAM
        or PlayerPosition.LM or PlayerPosition.RM => Role.MID,

        PlayerPosition.ST or PlayerPosition.CF or PlayerPosition.LW
        or PlayerPosition.RW or PlayerPosition.LF or PlayerPosition.RF => Role.FWD,

        _ => Role.MID
    };

    private static (int Attacking, int Defending, int Passing, int Dribbling, int Pace, int Stamina, int Goalkeeping, int Mental)
        AgeModifiers(int age)
    {
        // Simple but believable:
        // - young: pace/dribble +, mental -
        // - peak: balanced
        // - older: pace/dribble -, mental/passing +
        return age switch
        {
            <= 20 => (0, 0, 0, +4, +5, +2, 0, -3),
            <= 23 => (0, 0, +1, +3, +3, +2, 0, -1),
            <= 27 => (+1, +1, +1, +1, +1, +1, +1, +1),
            <= 31 => (+1, +1, +2, 0, -1, 0, +1, +3),
            _     => (0, +1, +3, -2, -4, -2, 0, +5),
        };
    }

    private static (double Attacking, double Defending, double Passing, double Dribbling, double Pace, double Stamina, double Goalkeeping, double Mental)
        RoleWeights(Role role) => role switch
    {
        Role.GK  => (0.1, 0.2, 0.35, 0.1, 0.2, 0.25, 1.2, 0.7),
        Role.DEF => (0.25, 1.0, 0.55, 0.35, 0.55, 0.6, 0.05, 0.55),
        Role.MID => (0.6, 0.5, 1.0, 0.75, 0.6, 0.7, 0.05, 0.6),
        Role.FWD => (1.0, 0.25, 0.6, 0.9, 0.85, 0.6, 0.0, 0.55),
        _ => (0.5, 0.5, 0.5, 0.5, 0.5, 0.5, 0.0, 0.5)
    };

    private static int StatFrom(int baseOverall, double weight, Random rng)
    {
        // Convert overall into stat with noise and weighting:
        // - weight > 1 => above overall
        // - weight < 1 => below overall
        // Noise keeps variety
        var noise = Rand(rng, -6, +6);
        var val = baseOverall + noise + (int)Math.Round((weight - 0.6) * 25);
        return val;
    }

    // ---------------- Utils ----------------

    private static int CalculateAge(DateOnly dob)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        int age = today.Year - dob.Year;
        if (today < dob.AddYears(age)) age--;
        return age;
    }

    private static int Clamp(int v) => Math.Clamp(v, 0, 99);

    private static int Rand(Random rng, int min, int maxInclusive)
        => rng.Next(min, maxInclusive + 1);

    private enum Role { GK, DEF, MID, FWD }
}
