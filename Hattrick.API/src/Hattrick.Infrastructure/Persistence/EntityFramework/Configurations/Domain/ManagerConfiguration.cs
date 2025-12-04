using Hattrick.Domain.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.ChangeTracking;

using System;
using System.Text.Json;

public class ManagerConfiguration : IEntityTypeConfiguration<Manager>
{
    public void Configure(EntityTypeBuilder<Manager> builder)
    {
        builder.ToTable("Managers");

        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id)
            .HasConversion(
                id => id.Value,
                value => new ManagerId(value.ToString()));

        // maps your UserId property to the database column
        builder.Property(m => m.UserId)
            .IsRequired()
            .HasConversion(
                id => id.Value,
                value => new UserId(value.ToString()));

        builder.Property(m => m.DisplayName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(m => m.currentClubId)
            .HasMaxLength(50);

        builder.Property(m => m.CreatedAt)
            .IsRequired();

        
        // Saving as string is much safer than numbers (0, 1) for future updates
        builder.Property(m => m.Status)
            .HasConversion<string>();

        // Databases don't have "List" columns. We serialize it to JSON text.
        builder.Property(m => m.Titles)
     .HasConversion(
         v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
         v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions)null) ?? new List<string>())
     .Metadata.SetValueComparer(
         new ValueComparer<List<string>>(
             (c1, c2) => c1.SequenceEqual(c2),
             c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
             c => c.ToList()
         )
     );

        // 6. Relationship
        builder.HasOne(m => m.User)
            .WithOne(u => u.Manager)
            .HasForeignKey<Manager>(m => m.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
