using System.Text.Json;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Clubs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.DependencyInjection;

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
        
        builder.Ignore(m => m.User);
        
        builder.Property(m => m.DisplayName)
            .IsRequired();

        builder.Property(m => m.Status)
            .HasConversion(
                v => v.ToString(),
                v => Enum.Parse<Status>(v)
            )
            .IsRequired();

        // Current club (nullable value object)
        builder.Property(m => m.CurrentClubId)
            .HasConversion(
                id => id != null ? id.Value : null,
                value => value != null ? ClubId.Create(value) : null
            )
            .IsRequired(false);

        builder.Property(m => m.Titles)
            .HasColumnType("jsonb")
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) 
                     ?? new List<string>()
            );

    }
}