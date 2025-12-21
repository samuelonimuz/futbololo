using System.Text.Json;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.SquadDashboard;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Data;

public class ManagerDataConfiguration : IEntityTypeConfiguration<ManagerData>
{
    public void Configure(EntityTypeBuilder<ManagerData> builder)
    {
        builder.ToTable("Managers").HasKey(m => m.Id);

        builder.Property(m => m.Id)
            .IsRequired()
            .ValueGeneratedNever()
            .HasMaxLength(50);

        builder.Property(m => m.DisplayName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(m => m.Status)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(m => m.CurrentClubId)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(m => m.CurrentLeagueId)
            .IsRequired()
            .HasMaxLength(50);

        // Configure Titles as JSONB
        builder.Property(m => m.Titles)
            .HasColumnType("jsonb")
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonSerializerOptions.Default),
                v => JsonSerializer.Deserialize<List<string>>(v, JsonSerializerOptions.Default) ?? new List<string>()
            );

    }
}