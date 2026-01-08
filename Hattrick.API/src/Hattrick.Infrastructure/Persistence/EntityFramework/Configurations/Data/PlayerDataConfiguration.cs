using System.Text.Json;
using Hattrick.Application.Contracts.Data;
using Hattrick.Domain.Finances;
using Hattrick.Domain.Players;
using Hattrick.Domain.World;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Data;

public class PlayerDataConfiguration : IEntityTypeConfiguration<PlayerData>
{
    public void Configure(EntityTypeBuilder<PlayerData> builder)
    {
        builder.ToTable("Players").HasKey(p => p.Id);
        
        builder.Property(p => p.Id).IsRequired().ValueGeneratedNever();
        builder.Property(p => p.CurrentClubId).IsRequired();
            
        // Map PlayerInformation properties to correct column names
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
        // Map Nationality as owned entity
        // builder.OwnsOne(p => p.Nationality, country =>
        // {
        //     country.Property(c => c.IsoCode).HasColumnName("CountryCode");
        //     country.Property(c => c.Name).HasColumnName("CountryName");
        //     country.Property(c => c.FlagUrl).HasColumnName("FlagUrl");
        // });
        
        builder.OwnsOne(p => p.Stats, stats =>
        {
            stats.Property(s => s.Attacking).HasColumnName("Stats_Attacking").IsRequired();
            stats.Property(s => s.Defending).HasColumnName("Stats_Defending").IsRequired();
            stats.Property(s => s.Passing).HasColumnName("Stats_Passing").IsRequired();
            stats.Property(s => s.Dribbling).HasColumnName("Stats_Dribbling").IsRequired();
            stats.Property(s => s.Pace).HasColumnName("Stats_Pace").IsRequired();
            stats.Property(s => s.Stamina).HasColumnName("Stats_Stamina").IsRequired();
            stats.Property(s => s.Goalkeeping).HasColumnName("Stats_Goalkeeping").IsRequired();
            stats.Property(s => s.Mental).HasColumnName("Stats_Mental").IsRequired();
        });
            
        builder.Property(p => p.TrainingLevel).IsRequired();
        builder.Property(p => p.OverallRating).IsRequired();
            
        builder.Property(p => p.ContractDurationSeasons)
            .IsRequired();
            
        builder.Property(p => p.ContractStart)
            .IsRequired();
            
        builder.Property(p => p.ContractEnd)
            .IsRequired();
            
        builder.Property(p => p.IsOnTransferList)
            .IsRequired();
            
        builder.Property(p => p.MarketValueAmount)
            .HasColumnName("MarketValueAmount")
            .HasColumnType("numeric(18,2)")
            .IsRequired();

        builder.Property(p => p.MarketValueCurrency)
            .HasColumnName("MarketValueCurrency")
            .HasMaxLength(3)
            .IsRequired();
        
        builder.Property(p => p.ShirtNumber)
            .IsRequired();
            
        builder.Property(p => p.Titles)
            .HasColumnType("jsonb")
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonSerializerOptions.Default),
                v => JsonSerializer.Deserialize<List<string>>(v, JsonSerializerOptions.Default) ?? new List<string>()
            );
            
        
        // Ignore DTO/navigation properties
        // builder.Ignore(p => p.Stats);
        // builder.Ignore(p => p.CurrentClub);
        builder.Ignore(p => p.Age);
        // builder.Ignore(p => p.IsExpiringSoon);
        builder.Ignore(p => p.CanIncreaseTrainingLevel);
        
        // RELATIE met ClubData
        // builder.HasOne(p => p.CurrentClub)
        //     .WithMany(c => c.Players)  // ← VERANDERD: WithMany(c => c.Players)
        //     .HasForeignKey(p => p.CurrentClubId)
        //     .OnDelete(DeleteBehavior.Restrict);
        
        // ONE-TO-ONE RELATIE met PlayerStatsData
        // builder.HasOne(p => p.Stats)
        //     .WithOne()  // PlayerStatsData heeft GEEN navigation property terug
        //     .HasForeignKey<PlayerStatsData>(s => s.PlayerId)  // FK zit in PlayerStatsData
        //     .HasPrincipalKey<PlayerData>(p => p.Id)  // PK in PlayerData
        //     .OnDelete(DeleteBehavior.Cascade);
            
    }
}