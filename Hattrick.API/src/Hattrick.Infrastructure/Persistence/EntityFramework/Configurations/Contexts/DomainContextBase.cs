using Hattrick.Domain.Authentication;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Domain;
using Hattrick.Domain.World;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Vendors.Seeders;
using Microsoft.EntityFrameworkCore;
using System;

public class DomainContextBase: DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Manager> Managers { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<Country> Countries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new ManagerConfiguration());
        modelBuilder.ApplyConfiguration(new RefreshTokenConfiguration());
        modelBuilder.ApplyConfiguration(new CountryConfiguration());
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DomainContextBase).Assembly);
        base.OnModelCreating(modelBuilder);

        modelBuilder.SeedCountries();

    }
    protected DomainContextBase(DbContextOptions options)
        : base(options)
    {
    }

    public DomainContextBase()
    {
    }
}
