using Hattrick.Domain.Clubs;
using Hattrick.Domain.Matches;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Domain;

public class MatchConfiguration : IEntityTypeConfiguration<Match>
{
    public void Configure(EntityTypeBuilder<Match> builder)
    {
        builder.ToTable("Matches");
        
        // Configure primary key
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id)
            .HasConversion(
                id => id.Value,
                value => new MatchId(value)
            );
        
        // Configure foreign keys
        builder.Property(m => m.HomeClubId)
            .HasConversion(
                id => id.Value,
                value => new ClubId(value)
            );
        
        builder.Property(m => m.AwayClubId)
            .HasConversion(
                id => id.Value,
                value => new ClubId(value)
            );
        
        // Configure relationships
        builder.HasOne<Club>()
            .WithMany()
            .HasForeignKey(m => m.HomeClubId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne<Club>()
            .WithMany()
            .HasForeignKey(m => m.AwayClubId)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Configure simple properties
        builder.Property(m => m.IsPlayed)
            .IsRequired();
        
        builder.Property(m => m.HomeGoals)
            .IsRequired()
            .HasDefaultValue(0);
        
        builder.Property(m => m.AwayGoals)
            .IsRequired()
            .HasDefaultValue(0);
        
        builder.Property(m => m.RoundNumber)
            .IsRequired();
        
        // Configure indexes for performance
        builder.HasIndex(m => m.HomeClubId);
        builder.HasIndex(m => m.AwayClubId);
        builder.HasIndex(m => m.IsPlayed);
        builder.HasIndex(m => m.RoundNumber);
    }
}