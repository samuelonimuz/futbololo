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

        
        builder.Property(m => m.Status)
            .HasConversion<string>();

        builder.Property(m => m.Titles)
        .IsRequired();

        builder.HasOne(m => m.User)
            .WithOne(u => u.Manager)
            .HasForeignKey<Manager>(m => m.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
