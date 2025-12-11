using Hattrick.Domain.Authentication;
using Hattrick.Domain.Club;
using Hattrick.Domain.World;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Domain;

public class ClubConfiguration : IEntityTypeConfiguration<Club>
{
    public void Configure(EntityTypeBuilder<Club> builder)
    {
        builder.ToTable("Clubs");

        // PK
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasConversion(
                id => id.Value,
                value => new ClubId(value))
            .ValueGeneratedNever();

        // Basic fields
        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.ShieldUrl)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.Catergory) // typo in domain, must match property name
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(c => c.tShirtColor)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(c => c.StadiumName)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(c => c.IsBackgroundClub)
            .IsRequired();

        builder.Property(c => c.TrainingSessionsLeft)
            .IsRequired();

        // Enum: Tier
        builder.Property(c => c.Tier)
            .IsRequired()
            .HasConversion<int>();

        // ManagerId: optional for now (club unassigned until user picks it)
        builder.Property(c => c.ManagerId)
            .HasConversion(
                id => id.Value,
                value => new ManagerId(value))
            .IsRequired(false); // allow "no manager yet"

        // CountryId FK
        builder.Property(c => c.CountryId)
            .HasConversion(
                id => id.Value,
                value => new CountryId(value))
            .IsRequired();

        // LeagueId FK
        builder.Property(c => c.LeagueId)
            .HasConversion(
                id => id.Value,
                value => new LeagueId(value))
            .IsRequired();

        // Relationships
        builder.HasOne<League>()                 // Club -> League (many clubs per league)
            .WithMany()
            .HasForeignKey(c => c.LeagueId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Country>()                // Club -> Country
            .WithMany()
            .HasForeignKey(c => c.CountryId)
            .OnDelete(DeleteBehavior.Restrict);

        // ⚠ Manager relationship:
        // For now we don't configure FK to Manager,
        // because clubs start "unassigned".
        // Later you can add:
        // builder.HasOne<Manager>()
        //     .WithMany()
        //     .HasForeignKey(c => c.ManagerId)
        //     .OnDelete(DeleteBehavior.SetNull);
        //
        // as long as ManagerId column is nullable.
        
        // Players: the navigation List<Player> is best configured
        // from the PlayerConfiguration (Player has ClubId).
    }
}