using System.Text.Json;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Players;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Domain;

public sealed class PlayerConfiguration : IEntityTypeConfiguration<Player>
{
    public void Configure(EntityTypeBuilder<Player> builder)
    {
        builder.ToTable("Players");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id)
            .HasConversion(
                id => id.Value,
                value => new PlayerId(value))
            .ValueGeneratedNever();

        builder.Property(p => p.TrainingLevel).IsRequired();
        
        builder.OwnsOne(p => p.Information, info =>
        {
            info.Property(i => i.FullName).IsRequired().HasMaxLength(120);
            info.Property(i => i.FaceUrl).IsRequired().HasMaxLength(200);
            info.Property(i => i.DateOfBirth).IsRequired();
            info.Property(i => i.HeightCm);
            info.Property(i => i.WeightKg);
            
            info.Property(i => i.PreferredFoot)
                .HasConversion(
                    v => v.ToString(),
                    v => Enum.Parse<PreferredFoot>(v));

            info.Property(i => i.NaturalPosition)
                .HasConversion(
                    v => v.ToString(),
                    v => Enum.Parse<PlayerPosition>(v));

            info.Property(i => i.SecondaryPosition)
                .HasConversion(
                    v => v.HasValue ? v.Value.ToString() : null,
                    v => string.IsNullOrWhiteSpace(v) ? null : Enum.Parse<PlayerPosition>(v))
                .IsRequired(false);

            info.OwnsOne(i => i.Nationality, country =>
            {
                country.Property(c => c.IsoCode)
                    .HasColumnName("CountryCode")
                    .HasMaxLength(4)
                    .IsRequired();

                country.Property(c => c.Name)
                    .HasColumnName("CountryName")
                    .HasMaxLength(100)
                    .IsRequired();
                
                country.Property(c => c.FlagUrl)
                    .HasColumnName("FlagUrl")
                    .HasMaxLength(200)
                    .IsRequired();
            });
        });

        builder.Property(p => p.CurrentClubId)
            .HasConversion(
                id => id.Value,
                value => new ClubId(value))
            .IsRequired();
        
        builder.Property(p => p.OverallRating).IsRequired();
        builder.Property(p => p.ContractDurationSeasons).IsRequired();
        builder.Property(p => p.ContractStart).IsRequired();
        builder.Property(p => p.ContractEnd).IsRequired();
        builder.Property(p => p.IsOnTransferList).IsRequired();
        
        builder.OwnsOne(p => p.MarketValue, mv =>
        {
            mv.Property(x => x.Amount)
                .HasColumnName("MarketValueAmount")
                .HasColumnType("numeric(18,2)")
                .IsRequired();

            mv.Property(x => x.Currency)
                .HasColumnName("MarketValueCurrency")
                .HasMaxLength(3)
                .IsRequired();
        });
        
        builder.Property(p => p.ShirtNumber).IsRequired();
        builder.Property(m => m.Titles)
            .HasColumnType("jsonb")
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) 
                     ?? new List<string>()
            );

        builder.OwnsOne(p => p.Stats, stats =>
        {
            stats.Property(s => s.Attacking)
                .HasColumnName("Stats_Attacking")
                .IsRequired();

            stats.Property(s => s.Defending)
                .HasColumnName("Stats_Defending")
                .IsRequired();

            stats.Property(s => s.Passing)
                .HasColumnName("Stats_Passing")
                .IsRequired();

            stats.Property(s => s.Dribbling)
                .HasColumnName("Stats_Dribbling")
                .IsRequired();

            stats.Property(s => s.Pace)
                .HasColumnName("Stats_Pace")
                .IsRequired();

            stats.Property(s => s.Stamina)
                .HasColumnName("Stats_Stamina")
                .IsRequired();

            stats.Property(s => s.Goalkeeping)
                .HasColumnName("Stats_Goalkeeping")
                .IsRequired();

            stats.Property(s => s.Mental)
                .HasColumnName("Stats_Mental")
                .IsRequired();
        });

        builder.Ignore(p => p.Status);
    }
}
