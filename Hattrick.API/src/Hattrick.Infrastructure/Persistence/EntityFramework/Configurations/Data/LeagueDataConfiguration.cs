using Hattrick.Application.Contracts.Data;
using Hattrick.Domain.World;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Data;

public sealed class LeagueDataConfiguration : IEntityTypeConfiguration<LeagueData>
{
    public void Configure(EntityTypeBuilder<LeagueData> builder)
    {
        builder.ToTable("Leagues");
        builder.HasKey(l => l.Id);

        builder.Property(l => l.Id).IsRequired();

        builder.Property(l => l.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(l => l.ShortName)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(l => l.CountryName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(l => l.CountryCode)
            .IsRequired()
            .HasMaxLength(3);

        builder.Property(l => l.FlagUrl)
            .HasMaxLength(200);

        builder.Property(l => l.DifficultyLevel)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(l => l.Type)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(l => l.MaxTeams).IsRequired();
        builder.Property(l => l.PromotionSlots).IsRequired();
        builder.Property(l => l.RelegationSlots).IsRequired();
    }
}