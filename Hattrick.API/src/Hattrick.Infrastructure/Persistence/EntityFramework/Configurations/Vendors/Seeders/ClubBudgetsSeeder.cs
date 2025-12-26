using Hattrick.Domain.Clubs;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Vendors.Seeders;

public static class ClubBudgetsSeeder
{
    public static async Task BackfillBudgetsAsync(DomainContextBase db)
    {
        // Only clubs that still have default budgets
        var clubs = await db.Clubs
            .Where(c =>
                c.Finances.Balance.Amount == 0m &&
                c.Finances.TransferBudget.Amount == 0m &&
                c.Finances.WageBudget.Amount == 0m)
            .ToListAsync();

        if (!clubs.Any())
            return;

        var policy = new DefaultClubSetupPolicy();

        foreach (var club in clubs)
        {
            var finances = policy.GetInitialFinances(club.Tier);

            // Because Finances has private set, you need a domain method:
            club.SetInitialFinances(finances);
        }

        await db.SaveChangesAsync();
    }
}