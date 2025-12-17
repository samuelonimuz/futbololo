// using Hattrick.Application.Contracts.Data;
// using Hattrick.Domain.Players;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.EntityFrameworkCore.Metadata.Builders;
//
// namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Data;
//
// public sealed class PlayerStatsDataConfiguration : IEntityTypeConfiguration<PlayerStatsData>
// {
//     public void Configure(EntityTypeBuilder<PlayerStatsData> builder)
//     {
//         builder.ToTable("PlayerStats").HasKey(s => s.Id);
//         
//         builder.Property(s => s.Id).IsRequired();
//             
//         builder.Property(s => s.PlayerId).IsRequired();
//             
//         builder.Property(s => s.Attacking).IsRequired();
//         builder.Property(s => s.Defending).IsRequired();
//         builder.Property(s => s.Passing).IsRequired();
//         builder.Property(s => s.Dribbling).IsRequired();
//         builder.Property(s => s.Pace).IsRequired();
//         builder.Property(s => s.Stamina).IsRequired();
//         builder.Property(s => s.Goalkeeping).IsRequired();
//         builder.Property(s => s.Mental).IsRequired();
//         
//         // UNIQUE CONSTRAINT voor one-to-one relatie
//         builder.HasIndex(s => s.PlayerId)
//             .IsUnique();
//             
//         // Ignore calculated properties
//         builder.Ignore(s => s.TotalStats);
//         builder.Ignore(s => s.AverageStats);
//     }
// }