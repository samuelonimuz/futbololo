using Hattrick.Application.Contracts.Data;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.World;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Data;

public class ClubDataConfiguration : IEntityTypeConfiguration<ClubData>
{
    public void Configure(EntityTypeBuilder<ClubData> builder)
    {
        builder.ToTable("Clubs");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasConversion(
                id => id.Value,
                value => new ClubId(value))
            .IsRequired();

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.ShieldUrl)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.CountryId)
            .HasConversion(
                id => id.Value,
                value => new CountryId(value))
            .IsRequired();

        builder.Property(c => c.LeagueId)
            .HasConversion(
                id => id.Value,
                value => new LeagueId(value))
            .IsRequired();

        builder.Property(c => c.Tier)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(c => c.tShirtColor)
            // .HasColumnName("tShirtColor")
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(c => c.StadiumName)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(c => c.IsBackgroundClub)
            .IsRequired();

        builder.Property(c => c.PlayerCount)
            .IsRequired()
            .HasDefaultValue(0);

        // Ignore calculated properties
        builder.Ignore(c => c.Players); // Of configureer de relatie als je die wilt

        // OPTIONEEL: Als je de relatie wilt behouden
        // builder.HasMany(c => c.Players)
        //     .WithOne(p => p.CurrentClub)
        //     .HasForeignKey(p => p.CurrentClubId)
        //     .OnDelete(DeleteBehavior.Restrict);
    }
}