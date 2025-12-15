using Hattrick.Domain.World;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Domain;

public class LeagueConfiguration : IEntityTypeConfiguration<League>
{
    public void Configure(EntityTypeBuilder<League> builder)
    {
        builder.ToTable("Leagues");

        builder.HasKey(l => l.Id);

        // 🔹 Convert LeagueId <-> Guid
        builder.Property(l => l.Id)
            .HasConversion(
                id => id.Value,          // to DB
                value => new LeagueId(value))  // from DB
            .ValueGeneratedNever();

        builder.Property(l => l.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(l => l.ShortName)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(l => l.MaxTeams)
            .IsRequired();

        builder.Property(l => l.PromotionSlots)
            .IsRequired();

        builder.Property(l => l.RelegationSlots)
            .IsRequired();

        builder.Property(l => l.DifficultyLevel)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(l => l.Type)
            .IsRequired()
            .HasConversion<int>();

        // builder.Property(l => l.CountryId)
        //     .HasConversion(
        //         id => id.Value,
        //         value => new CountryId(value))
        //     .IsRequired();
        //
        // builder.HasOne(l => l.Country)          // 👈 navigation property
        //     .WithMany()                      // or .WithMany(c => c.Leagues)
        //     .HasForeignKey(l => l.CountryId) // 👈 FK property
        //     .OnDelete(DeleteBehavior.Restrict);
    }
}