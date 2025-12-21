using Hattrick.Application.Contracts.Data;
using Hattrick.Application.SquadDashboard;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Data;

using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;

public abstract class QueryContextBase: DbContext
{
    public DbSet<PlayerData> Players { get; set; } = null!;
    public DbSet<ClubData> Clubs { get; set; } = null!;
    public DbSet<LeagueData> Leagues { get; set; } = null!;
    public DbSet<SeasonData> Seasons { get; set; } = null!;
    public DbSet<MatchData> Matches { get; set; } = null!;
    public DbSet<ManagerData> Managers { get; set; } = null!;
    
    protected QueryContextBase()
    {
        ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new PlayerDataConfiguration());
        modelBuilder.ApplyConfiguration(new ClubDataConfiguration());
        modelBuilder.ApplyConfiguration(new LeagueDataConfiguration()); 
        modelBuilder.ApplyConfiguration(new SeasonDataConfiguration());
        modelBuilder.ApplyConfiguration(new MatchDataConfiguration());
        modelBuilder.ApplyConfiguration(new ManagerDataConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}