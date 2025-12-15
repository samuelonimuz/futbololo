using Hattrick.Domain.Authentication;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Players;
using Hattrick.Domain.World;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Domain;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;

public abstract class DomainContextBase: DbContext
{
    // public DbSet<User> Users { get; set; }
    // public DbSet<Manager> Managers { get; set; }
    // public DbSet<RefreshToken> RefreshTokens { get; set; }
    // public DbSet<Country> Countries { get; set; }
    // public DbSet<League> Leagues { get; set; }
    // public DbSet<Club> Clubs { get; set; }
    // public DbSet<Player> Players { get; set; }
    // public DbSet<PlayerStats> PlayerStats { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
        // Ignore ID value objects to prevent EF from trying to map them directly
        modelBuilder.Ignore<ClubId>();
        modelBuilder.Ignore<CountryId>();
        modelBuilder.Ignore<LeagueId>();
        modelBuilder.Ignore<ManagerId>();
        modelBuilder.Ignore<PlayerId>();
        modelBuilder.Ignore<PlayerStatsId>();
        

        // Ignore Player entity mapping as it's handled elsewhere
        // modelBuilder.Ignore<Player>();
        
        //
        // modelBuilder.ApplyConfiguration(new UserConfiguration());
        // modelBuilder.ApplyConfiguration(new ManagerConfiguration());
        // modelBuilder.ApplyConfiguration(new RefreshTokenConfiguration());
        // modelBuilder.ApplyConfiguration(new CountryConfiguration());
        // modelBuilder.ApplyConfiguration(new LeagueConfiguration());
        // modelBuilder.ApplyConfiguration(new ClubConfiguration());
        // modelBuilder.ApplyConfiguration(new PlayerConfiguration());
        // modelBuilder.ApplyConfiguration(new PlayerStatsConfiguration());
        // modelBuilder.ApplyConfigurationsFromAssembly(typeof(DomainContextBase).Assembly);
        base.OnModelCreating(modelBuilder);



    }
    protected DomainContextBase(DbContextOptions options)
        : base(options)
    {
    }

    public DomainContextBase()
    {
    }
}