// using Hattrick.Application.Contracts.Data;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.World;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Domain;

public class ClubConfiguration : IEntityTypeConfiguration<Club>
{
    public void Configure(EntityTypeBuilder<Club> builder)
    {
        builder.ToTable("Clubs");
        
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id)
            .HasConversion(
                id => id.Value,
                value => new ClubId(value))
            .ValueGeneratedNever();

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.ShieldUrl)
            .IsRequired()
            .HasMaxLength(200);
        
        builder.Property(c => c.PlayerCount)
            .IsRequired()
            .HasDefaultValue(0);
        
        builder.Property(c => c.tShirtColor)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(c => c.StadiumName)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(c => c.IsBackgroundClub)
            .IsRequired();
        
        builder.Property(c => c.Tier)
            .HasConversion(
                v => v.ToString(),
                v => Enum.Parse<Tier>(v))
            .IsRequired();
        
        builder.Ignore(c => c.CurrentLineup);

        builder.Property(c => c.LeagueId)
            .HasConversion(
                id => id.Value,
                value => new LeagueId(value))
            .IsRequired();
        
        builder.Property(c => c.SeasonGoal);
        
        builder.HasOne<League>()
            .WithMany()
            .HasForeignKey(c => c.LeagueId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.OwnsOne(c => c.Finances, finances =>
        {
            finances.Property(f => f.TransferBudget)
                .HasColumnName("TransferBudget")
                .HasColumnType("numeric(18,2)")
                .IsRequired();

            finances.Property(f => f.WageBudget)
                .HasColumnName("WageBudget")
                .HasColumnType("numeric(18,2)")
                .IsRequired();
        });
        
        

    }
}