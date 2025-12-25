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
                v => Enum.Parse<Tier>(v))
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

        // finances columns (match Domain mapping)
        builder.Property(c => c.Balance)
            .HasColumnName("BalanceAmount")
            .HasColumnType("numeric(18,2)")
            .IsRequired();

        builder.Property(c => c.TransferBudget)
            .HasColumnName("TransferBudgetAmount")
            .HasColumnType("numeric(18,2)")
            .IsRequired();

        builder.Property(c => c.WageBudget)
            .HasColumnName("WageBudgetAmount")
            .HasColumnType("numeric(18,2)")
            .IsRequired();

        builder.Property(c => c.Currency)
            .HasColumnName("BalanceCurrency")
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(c => c.SeasonGoal)
            .HasMaxLength(100)
            .IsRequired();

        // If this is truly a read model, consider ignoring Players here,
        // unless you really query it as navigation with PlayerData.
        builder.HasMany(c => c.Players)
            .WithOne(p => p.CurrentClub)
            .HasForeignKey(p => p.CurrentClubId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}