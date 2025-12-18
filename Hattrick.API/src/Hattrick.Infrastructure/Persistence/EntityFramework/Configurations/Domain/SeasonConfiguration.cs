using System.Text.Json;
using Hattrick.Domain.Matches;
using Hattrick.Domain.World;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Domain;

public class SeasonConfiguration : IEntityTypeConfiguration<Season>
{
    public void Configure(EntityTypeBuilder<Season> builder)
    {
        builder.ToTable("Season");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id)
            .ValueGeneratedNever()
            .HasConversion(
                id => id.Value, value => new SeasonId(value))
            .IsRequired();
        builder.Property(s => s.LeagueId).IsRequired()
            .HasConversion(
                id => id.Value, value => new LeagueId(value));
        
        builder.Property(s => s.StartYear).IsRequired();
        
        builder.Property(m => m.Fixtures)
            .HasColumnType("jsonb")
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<MatchId>>(v, (JsonSerializerOptions?)null) 
                     ?? new List<MatchId>()
            );
        
        builder.Property(s => s.TableEntries)
            .HasField("_tableEntries") // Link naar private backing field
            .HasColumnName("TableEntriesJson")
            .HasColumnType("jsonb") // PostgreSQL, voor SQL Server: "nvarchar(max)"
            .HasConversion(
                entries => JsonSerializer.Serialize(entries.Select(e => new
                {
                    e.ClubId.Value,
                    e.Position,
                    e.Won,
                    e.Drawn,
                    e.Lost,
                    e.GoalsFor,
                    e.GoalsAgainst,
                    e.Points
                }), (JsonSerializerOptions?)null),
        
                json => JsonSerializer.Deserialize<List<TableEntry>>(json, (JsonSerializerOptions?)null)!
                            .Select(dto => TableEntry.Create(
                                dto.ClubId,
                                dto.Position,
                                dto.Won,
                                dto.Drawn,
                                dto.Lost,
                                dto.GoalsFor,
                                dto.GoalsAgainst,
                                dto.Points
                                )).ToList()
                        )
            .IsRequired();
    }
}