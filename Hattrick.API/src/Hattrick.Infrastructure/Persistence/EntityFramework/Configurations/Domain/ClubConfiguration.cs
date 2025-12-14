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
        
        // relation with club data
        // builder.HasOne<ClubData>()
        //     .WithOne()
        //     .HasForeignKey<ClubData>(cd => cd.Id)
        //     .HasPrincipalKey<Club>(c => c.Id);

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
        

        // Enum: Tier
        builder.Property(c => c.Tier)
            .IsRequired()
            .HasConversion<int>();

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

    }
}