// using Hattrick.Application.Contracts.Data;
// using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Data;

using Hattrick.Application.Contracts.Data;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Players;
using Hattrick.Domain.World;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Data;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Domain;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;

public abstract class QueryContextBase: DbContext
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
        // FIRST: Ignore ALL domain entities and value objects
        // modelBuilder.Ignore<Player>();
        // modelBuilder.Ignore<Club>();
        // modelBuilder.Ignore<Country>();
        // modelBuilder.Ignore<League>();
        // modelBuilder.Ignore<PlayerStats>();
        // modelBuilder.Ignore<PlayerSeasonStats>();
        // modelBuilder.Ignore<PlayerStatus>();
        //
        // modelBuilder.Ignore<PlayerId>();
        // modelBuilder.Ignore<ClubId>();
        // modelBuilder.Ignore<CountryId>();
        // modelBuilder.Ignore<LeagueId>();
        // modelBuilder.Ignore<PlayerStatsId>();
        // modelBuilder.Ignore<PlayerSeasonStatsId>();
        // modelBuilder.Ignore<SeasonId>();
        
        modelBuilder.ApplyConfiguration(new PlayerDataConfiguration());
        modelBuilder.ApplyConfiguration(new ClubDataConfiguration());
        modelBuilder.ApplyConfiguration(new PlayerStatsDataConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}