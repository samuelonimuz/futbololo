// using Hattrick.Application.Contracts.Data;
// using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Data;

using Hattrick.Application.Contracts.Data;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Data;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Domain;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;

public class QueryContextBase: DbContext
{
    public DbSet<PlayerData> Players { get; set; } = null!;
    public DbSet<ClubData> Clubs { get; set; } = null!;
    public DbSet<PlayerStatsData> PlayerStats { get; set; } = null!;
    
    protected QueryContextBase()
    {
        ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new PlayerDataConfiguration());
        modelBuilder.ApplyConfiguration(new ClubDataConfiguration());
        modelBuilder.ApplyConfiguration(new PlayerStatsConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}