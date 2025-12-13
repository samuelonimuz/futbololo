using Hattrick.Application.Contracts.Data;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Players;
using Hattrick.Domain.World;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Data;

public class PlayerDataConfiguration : IEntityTypeConfiguration<PlayerData>
    {
        public void Configure(EntityTypeBuilder<PlayerData> builder)
        {
            builder.ToTable("Players");
            
            builder.HasKey(p => p.Id);
            
            builder.Property(p => p.Id)
                .HasConversion(
                    id => id.Value,
                    value => new PlayerId(value))
                .IsRequired();
                
            builder.Property(p => p.FullName)
                .IsRequired()
                .HasMaxLength(120);
                
            builder.Property(p => p.FaceUrl)
                .IsRequired()
                .HasMaxLength(200);
                
            builder.Property(p => p.DateOfBirth)
                .IsRequired();
                
            builder.Property(p => p.TrainingLevel)
                .IsRequired();
                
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
                .HasConversion<string>() // Of .HasConversion<int>() als je int opslaat
                .IsRequired();
                
            builder.Property(p => p.NaturalPosition)
                .HasConversion<string>()
                .IsRequired();
                
            builder.Property(p => p.SecondaryPosition)
                .HasConversion<string?>()
                .IsRequired(false);
                
            builder.Property(p => p.OverallRating)
                .IsRequired();
                
            builder.Property(p => p.ContractDurationSeasons)
                .IsRequired();
                
            builder.Property(p => p.ContractStart)
                .IsRequired();
                
            builder.Property(p => p.ContractEnd)
                .IsRequired();
                
            builder.Property(p => p.IsOnTransferList)
                .IsRequired();
                
            builder.Property(p => p.MarketValue)
                .HasColumnType("numeric(18,2)")
                .IsRequired();
                
            builder.Property(p => p.ShirtNumber)
                .IsRequired();
                
            builder.Property(p => p.Titles)
                .IsRequired();
            
            // Ignore calculated properties
            builder.Ignore(p => p.Age);
            builder.Ignore(p => p.IsExpiringSoon);
            
            // Navigation property (optioneel)
            builder.HasOne(p => p.CurrentClub)
                .WithMany() // Geen inverse property als ClubData.Players niet bestaat
                .HasForeignKey(p => p.CurrentClubId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }