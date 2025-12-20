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
                v => JsonSerializer.Deserialize<List<string>>(v, JsonSerializerOptions.Default)!.Select(id => new MatchId(id)).ToList() ?? new List<MatchId>()
            );
            
        builder.Property(s => s.TableEntries)
            .HasColumnName("TableEntriesJson")
            .HasColumnType("jsonb")
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonSerializerOptions.Default),
                v => JsonSerializer.Deserialize<List<TableEntryRawDto>>(v, JsonSerializerOptions.Default)!.Select(dto => new TableEntryData
                {
                    ClubId = dto.ClubId.Value,
                    Position = dto.Position,
                    Won = dto.Won,
                    Drawn = dto.Drawn,
                    Lost = dto.Lost,
                    GoalsFor = dto.GoalsFor,
                    GoalsAgainst = dto.GoalsAgainst,
                    Points = dto.Points
                }).ToList()
            );
    }
}
