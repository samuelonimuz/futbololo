using System.Text.Json;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Authentication.Managers;
using Hattrick.Domain.Authentication.Users;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Leagues;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Domain;

public class ManagerConfiguration : IEntityTypeConfiguration<Manager>
{
    public void Configure(EntityTypeBuilder<Manager> builder)
    {
        builder.ToTable("Managers");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id)
            .ValueGeneratedNever()
            .HasConversion(id => id.Value, value => ManagerId.Create(value));

        builder.Property(m => m.UserId)
            .HasConversion(id => id.Value, value => UserId.Create(value))
            .IsRequired();

        builder.HasIndex(m => m.UserId).IsUnique();

        builder.Property(m => m.DisplayName)
            .IsRequired();

        // Country Value Object (owned)
        builder.OwnsOne(m => m.Nationality, country =>
        {
            country.Property(c => c.IsoCode)
                .HasColumnName("CountryCode")
                .HasMaxLength(4)
                .IsRequired();

            country.Property(c => c.Name)
                .HasColumnName("CountryName")
                .HasMaxLength(100)
                .IsRequired();

            country.Property(c => c.FlagUrl)
                .HasColumnName("FlagUrl")
                .HasMaxLength(200)
                .IsRequired(false); // FlagUrl can be null, though Create() generates one
        });

        builder.Property(m => m.ProfilePictureUrl)
            .IsRequired(false)
            .HasMaxLength(200);

        builder.Property(m => m.Status)
            .HasConversion(v => v.ToString(), v => Enum.Parse<Status>(v))
            .IsRequired();

        builder.Property(m => m.CurrentClubId)
            .HasConversion(
                id => id != null ? id.Value : null,
                value => value != null ? ClubId.Create(value) : null
            )
            .IsRequired(false);

        builder.Property(m => m.CurrentLeagueId)
            .HasConversion(
                id => id != null ? id.Value : null,
                value => value != null ? LeagueId.Create(value) : null
            )
            .IsRequired(false);

        builder.Property(m => m.Titles)
            .IsRequired()
            .HasColumnType("jsonb")
            .HasDefaultValueSql("'[]'::jsonb")
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>()
            );
    }
}