using Hattrick.Domain.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Domain;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).ValueGeneratedNever()
            .HasConversion(
                id => id.Value,
                value => new UserId(value.ToString()));

        builder.Property(u => u.Username)
               .IsRequired()
               .HasMaxLength(50);
        builder.HasIndex(u => u.Username)
                .IsUnique();

        builder.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(100);

        builder.HasIndex(u => u.Email)
               .IsUnique();

        builder.Property(u => u.PasswordHash)
                .IsRequired()
                .HasMaxLength(256);


        // builder.HasOne(u => u.Manager)
        //                .WithOne(m => m.User)
        //                .HasForeignKey<Manager>(m => m.UserId) 
        //                .OnDelete(DeleteBehavior.Cascade); //user deleted = manager deleted

        
        
        builder.HasMany(u => u.AuthTokens)
               .WithOne(t => t.User)
               .HasForeignKey(t => t.UserId)
               .OnDelete(DeleteBehavior.Cascade); //user deleted = tokens deleted

    }
}
