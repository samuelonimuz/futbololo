using Hattrick.Domain.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Hattrick.Domain.Authentication.Users;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Domain;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens");

        builder.HasKey(rt => rt.Id);
        builder.Property(rt => rt.Id)
            .ValueGeneratedNever()
            .HasConversion(
                id => id.Value,
                value => new RefreshTokenId(value));

        builder.Property(rt => rt.UserId)
            .IsRequired()
            .HasConversion(
                id => id.Value,
                value => new UserId(value.ToString()));

        // the secret token
        builder.Property(rt => rt.Token).HasMaxLength(100).IsRequired();
        builder.HasIndex(rt => rt.Token).IsUnique();

        builder.Property(rt => rt.ExpiresAt).IsRequired();
        builder.Property(rt => rt.CreatedAt).IsRequired();
        builder.Property(rt => rt.IsRevoked).IsRequired();
        builder.Property(rt => rt.IsUsed).IsRequired();

    }
}
