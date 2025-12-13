using Hattrick.Application.Contracts.Data;
using Hattrick.Domain.Clubs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Data;

public class ClubDataConfiguration : IEntityTypeConfiguration<ClubData>
{
    public void Configure(EntityTypeBuilder<ClubData> builder)
    {
        builder.ToTable("Clubs");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).HasConversion(
            id => id.Value,           // ClubId → string
            value => new ClubId(value)) // string → ClubId
                                        .IsRequired();

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(c => c.PlayerCount)
            .IsRequired();

        builder.HasMany(c => c.Players)
            .WithOne(p => p.CurrentClub)
            .HasForeignKey(p => p.CurrentClubId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}