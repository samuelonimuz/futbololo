using Hattrick.Application.Contracts.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Data;

public class MatchDataConfiguration : IEntityTypeConfiguration<MatchData>
{
    public void Configure(EntityTypeBuilder<MatchData> builder)
    {
        builder.ToTable("Matches").HasKey(m => m.Id);
        
        builder.Property(m => m.Id).IsRequired().ValueGeneratedNever();
        builder.Property(m => m.HomeClubId).IsRequired();
        builder.Property(m => m.AwayClubId).IsRequired();
        builder.Property(m => m.IsPlayed).IsRequired();
        builder.Property(m => m.HomeGoals).IsRequired();
        builder.Property(m => m.AwayGoals).IsRequired();
        builder.Property(m => m.RoundNumber).IsRequired();
    }
}
