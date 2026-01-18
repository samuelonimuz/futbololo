using System.Text.Json;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Leagues;
using Hattrick.Domain.Matches;
using Hattrick.Domain.Seasons;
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
                v => JsonSerializer.Serialize(v.Select(id => id.Value).ToList(), (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null)!
                         .Select(g => new MatchId(g)).ToList() 
                     ?? new List<MatchId>()
            );
        
        builder.Property(s => s.TableEntries)
            .HasField("_tableEntries") // Link naar private backing field
            .HasColumnName("TableEntriesJson")
            .HasColumnType("jsonb") // PostgreSQL, voor SQL Server: "nvarchar(max)"
            .HasConversion(
                entries => JsonSerializer.Serialize(entries.Select(e => new
                {
                    ClubId = new { e.ClubId.Value },
                    e.Position,
                    e.Won,
                    e.Drawn,
                    e.Lost,
                    e.GoalsFor,
                    e.GoalsAgainst,
                    e.Points
                }), (JsonSerializerOptions?)null),
        
                json => (JsonSerializer.Deserialize<List<TableEntryRawDto>>(json, (JsonSerializerOptions?)null) ?? new List<TableEntryRawDto>())                            
                    .Select(dto => TableEntry.CreateFull(
                                dto.ClubId.Value,                                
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
    private sealed class TableEntryRawDto
    {
        // These must match the keys in your JSON exactly (case-insensitive by default)
        public ClubIdRawDto? ClubId { get; set; }
        public int Position { get; set; }
        public int Won { get; set; }
        public int Drawn { get; set; }
        public int Lost { get; set; }
        public int GoalsFor { get; set; }
        public int GoalsAgainst { get; set; }
        public int Points { get; set; }
    }

    private sealed class ClubIdRawDto
    {
        public string Value { get; set; } = string.Empty;
    }
}