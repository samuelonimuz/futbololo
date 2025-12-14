using Hattrick.Domain.Players;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Vendors.Seeders;

public static class PlayerStatsSeeder
{
    public static async Task SeedAsync(DomainContextBase db)
    {
        var players = await db.Players
            .Select(p => new { p.Id, p.NaturalPosition, p.DateOfBirth })
            .ToListAsync();

        if (players.Count == 0) return;



        var toAdd = new List<PlayerStats>();
        var rng = new Random();

        foreach (var p in players)
        {

            var stats = GenerateStatsFor(p.NaturalPosition, CalculateAge(p.DateOfBirth), rng);

            toAdd.Add(PlayerStats.Create(
                attacking: stats.Attacking,
                defending: stats.Defending,
                passing: stats.Passing,
                dribbling: stats.Dribbling,
                pace: stats.Pace,
                stamina: stats.Stamina,
                goalkeeping: stats.Goalkeeping,
                mental: stats.Mental
            ));
        }

        if (toAdd.Count > 0)
        {
            await db.PlayerStats.AddRangeAsync(toAdd);
            await db.SaveChangesAsync();
        }
    }

    private static int CalculateAge(DateOnly dob)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        int age = today.Year - dob.Year;
        if (today < dob.AddYears(age)) age--;
        return age;
    }

    private static (int Attacking,int Defending,int Passing,int Dribbling,int Pace,int Stamina,int Goalkeeping,int Mental)
        GenerateStatsFor(PlayerPosition pos, int age, Random rng)
    {
        bool isGK = pos == PlayerPosition.GK;
        bool isDef = pos is PlayerPosition.CB or PlayerPosition.LB or PlayerPosition.RB or PlayerPosition.LWB or PlayerPosition.RWB;
        bool isMid = pos is PlayerPosition.CDM or PlayerPosition.CM or PlayerPosition.CAM or PlayerPosition.LM or PlayerPosition.RM;

        int baseMin = age switch
        {
            <= 19 => 45,
            <= 23 => 52,
            <= 28 => 58,
            <= 32 => 54,
            _ => 48
        };

        int baseMax = age switch
        {
            <= 19 => 70,
            <= 23 => 78,
            <= 28 => 84,
            <= 32 => 80,
            _ => 74
        };

        int Roll() => rng.Next(baseMin, baseMax + 1);
        int Clamp(int v) => Math.Clamp(v, 0, 99);

        int att = Roll();
        int def = Roll();
        int pas = Roll();
        int dri = Roll();
        int pac = Roll();
        int sta = Roll();
        int gk  = Roll();
        int men = Roll();

        if (isGK)
        {
            gk  = Clamp(Roll() + 12);
            men = Clamp(Roll() + 6);
            att = Clamp(Roll() - 20);
            dri = Clamp(Roll() - 15);
            def = Clamp(Roll() - 5);
        }
        else if (isDef)
        {
            def = Clamp(Roll() + 10);
            men = Clamp(Roll() + 6);
            att = Clamp(Roll() - 10);
        }
        else if (isMid)
        {
            pas = Clamp(Roll() + 10);
            dri = Clamp(Roll() + 6);
            sta = Clamp(Roll() + 6);
        }
        else // Forward
        {
            att = Clamp(Roll() + 12);
            pac = Clamp(Roll() + 8);
            dri = Clamp(Roll() + 8);
            def = Clamp(Roll() - 15);
        }

        return (att, def, pas, dri, pac, sta, gk, men);
    }
}
