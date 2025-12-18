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
        builder.Property(l => l.Id)
            .HasConversion(
                id => id.Value,
                value => new LeagueId(value))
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
            .HasConversion(
                d => d.ToString(),
                d => Enum.Parse<DifficultyLevel>(d)
            )
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(l => l.Type)
            .HasConversion(
                t => t.ToString(),
                t => Enum.Parse<LeagueType>(t)
            )
            .HasMaxLength(20)
            .IsRequired();
        
        builder.OwnsOne(c => c.Country, country =>
        {
            country.Property(c => c.IsoCode)
                .HasColumnName("CountryCode")
                .HasMaxLength(3)
                .IsRequired();

            country.Property(c => c.Name)
                .HasColumnName("CountryName")
                .HasMaxLength(100)
                .IsRequired();
            
            country.Property(c => c.FlagUrl)
                .HasColumnName("FlagUrl")
                .HasMaxLength(200)
                .IsRequired(false);
        });
    }
}