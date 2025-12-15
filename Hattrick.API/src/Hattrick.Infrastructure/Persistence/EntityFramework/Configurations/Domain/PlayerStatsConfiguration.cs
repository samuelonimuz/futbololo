using Hattrick.Domain.Players;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Domain;

public sealed class PlayerStatsConfiguration : IEntityTypeConfiguration<PlayerStats>
{
    public void Configure(EntityTypeBuilder<PlayerStats> builder)
    {
       /* builder.ToTable("PlayerStats");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id)
            .HasConversion(
                id => id.Value,
                value => new PlayerStatsId(value))
            .ValueGeneratedNever();

        // Foreign key naar Player
        builder.Property(s => s.PlayerId)
            .HasConversion(
                id => id.Value,
                value => new PlayerId(value))
            .IsRequired();

        // UNIQUE CONSTRAINT voor one-to-one relatie
       builder.HasIndex(s => s.PlayerId)
            .IsUnique();

        builder.Property(s => s.Attacking).IsRequired();
        builder.Property(s => s.Defending).IsRequired();
        builder.Property(s => s.Passing).IsRequired();
        builder.Property(s => s.Dribbling).IsRequired();
        builder.Property(s => s.Pace).IsRequired();
        builder.Property(s => s.Stamina).IsRequired();
        builder.Property(s => s.Goalkeeping).IsRequired();
        builder.Property(s => s.Mental).IsRequired();*/
    }
}