using Hattrick.Application.Contracts.Data;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Players;
using Hattrick.Domain.World;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Domain;

public sealed class PlayerConfiguration : IEntityTypeConfiguration<Player>
{
    public void Configure(EntityTypeBuilder<Player> builder)
    {
        builder.ToTable("Players");
        
        builder.HasOne<PlayerData>()
            .WithOne()
            .HasForeignKey<PlayerData>(pd => pd.Id)
            .HasPrincipalKey<Player>(p => p.Id);

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasConversion(
                id => id.Value,
                value => new PlayerId(value))
            .ValueGeneratedNever();

        builder.Property(p => p.FullName).IsRequired().HasMaxLength(120);
        builder.Property(p => p.FaceUrl).IsRequired().HasMaxLength(200);
        builder.Property(p => p.DateOfBirth).IsRequired();

        builder.Property(p => p.TrainingLevel).IsRequired();

        builder.Property(p => p.NationalityId)
            .HasConversion(
                id => id.Value,
                value => new CountryId(value))
            .IsRequired();

        builder.Property(p => p.CurrentClubId)
            .HasConversion(
                id => id.Value,
                value => new ClubId(value))
            .IsRequired();

        builder.Property(p => p.HeightCm);
        builder.Property(p => p.WeightKg);

        builder.Property(p => p.PreferredFoot)
            .HasConversion(
                v => v.ToString(),
                v => Enum.Parse<PreferredFoot>(v));

        builder.Property(p => p.NaturalPosition)
            .HasConversion(
                v => v.ToString(),
                v => Enum.Parse<PlayerPosition>(v));

        builder.Property(p => p.SecondaryPosition)
            .HasConversion(
                v => v.HasValue ? v.Value.ToString() : null,
                v => string.IsNullOrWhiteSpace(v) ? null : Enum.Parse<PlayerPosition>(v))
            .IsRequired(false);
        
        builder.Property(p => p.OverallRating).IsRequired();
        builder.Property(p => p.ContractDurationSeasons).IsRequired();
        builder.Property(p => p.ContractStart).IsRequired();
        builder.Property(p => p.ContractEnd).IsRequired();
        builder.Property(p => p.IsOnTransferList).IsRequired();
        builder.Property(p => p.MarketValue).HasColumnType("numeric(18,2)").IsRequired();
        builder.Property(p => p.ShirtNumber).IsRequired();
        builder.Property(p => p.Titles).IsRequired();
        
        builder.Property(p => p.PlayerStatsId)
            .HasConversion(
                id => id.Value,
                value => new PlayerStatsId(value))
            .IsRequired();

        builder.HasOne(p => p.Stats)                // navigation on Player
            .WithOne()                              // no navigation on PlayerStats
            .HasForeignKey<Player>(p => p.PlayerStatsId)        // FK lives in Players
            .HasPrincipalKey<PlayerStats>(s => s.Id)            // PK in PlayerStats
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasIndex(p => p.PlayerStatsId).IsUnique();
        
        builder.Ignore(p => p.Status);
        builder.Ignore(p => p.SeasonStats);

        builder.Ignore(p => p.Nationality);
    }
}
