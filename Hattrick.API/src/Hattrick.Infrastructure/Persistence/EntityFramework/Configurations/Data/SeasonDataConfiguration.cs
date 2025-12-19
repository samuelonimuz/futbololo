using System.Text.Json;
using Hattrick.Application.Contracts.Data;
using Hattrick.Domain.Matches;
using Hattrick.Domain.World;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Data;

public class SeasonDataConfiguration : IEntityTypeConfiguration<SeasonData>
{
    public void Configure(EntityTypeBuilder<SeasonData> builder)
    {
        builder.ToTable("Season").HasKey(s => s.Id);
        
        builder.Property(s => s.Id).IsRequired().ValueGeneratedNever();
        builder.Property(s => s.LeagueId).IsRequired();
        builder.Property(s => s.StartYear).IsRequired();
        
        builder.Property(s => s.Fixtures)
            .HasColumnType("jsonb")
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonSerializerOptions.Default),
                v => JsonSerializer.Deserialize<List<MatchId>>(v, JsonSerializerOptions.Default) ?? new List<MatchId>()
            );
            
        builder.Property(s => s.TableEntries)
            .HasColumnName("TableEntriesJson")
            .HasColumnType("jsonb")
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonSerializerOptions.Default),
                v => JsonSerializer.Deserialize<List<TableEntryData>>(v, JsonSerializerOptions.Default) ?? new List<TableEntryData>()
            );
    }
}
