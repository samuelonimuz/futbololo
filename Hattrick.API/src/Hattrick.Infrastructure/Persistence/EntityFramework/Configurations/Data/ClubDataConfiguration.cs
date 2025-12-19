using Hattrick.Application.Contracts.Data;
using Hattrick.Domain.Clubs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Data;

public sealed class ClubDataConfiguration : IEntityTypeConfiguration<ClubData>
{
    public void Configure(EntityTypeBuilder<ClubData> builder)
    {
        builder.ToTable("Clubs").HasKey(c => c.Id);
        
        builder.Property(c => c.Id).IsRequired();
            
        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(c => c.ShieldUrl)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(c => c.LeagueId).IsRequired();
            
        builder.Property(c => c.Tier)
            .HasConversion(
                v => v.ToString(),
                v => (Tier)Enum.Parse(typeof(Tier), v)
            )
            .IsRequired();
            
        builder.Property(c => c.tShirtColor)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(c => c.PlayerCount)
            .IsRequired();
            
        builder.Property(c => c.StadiumName)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(c => c.IsBackgroundClub)
            .IsRequired();
        
        // BELANGRIJK: Bidirectionele relatie met PlayerData
        builder.HasMany(c => c.Players)  // Club heeft veel Players
            .WithOne(p => p.CurrentClub)  // Elke Player heeft één Club
            .HasForeignKey(p => p.CurrentClubId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.Property(c => c.TransferBudget)
            .HasColumnName("TransferBudget")
            .IsRequired();

        builder.Property(c => c.WageBudget)
            .HasColumnName("WageBudget")
            .IsRequired();

        builder.Property(c => c.SeasonGoal)
            .HasMaxLength(100)
            .IsRequired();
    }
}