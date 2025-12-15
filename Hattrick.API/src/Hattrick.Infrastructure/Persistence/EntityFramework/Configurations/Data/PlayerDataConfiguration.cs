// using Hattrick.Application.Contracts.Data;
// using Hattrick.Domain.Players;
// using Hattrick.Domain.World;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.EntityFrameworkCore.Metadata.Builders;
//
// namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Data;
//
// public class PlayerDataConfiguration : IEntityTypeConfiguration<PlayerData>
// {
//         public void Configure(EntityTypeBuilder<PlayerData> builder)
//     {
//         builder.ToTable("Players").HasKey(p => p.Id);
//         
//         // builder.Property(p => p.Id).IsRequired();
//         
//         builder.Property(p => p.Id)
//             .HasConversion(
//                 id => id, // PlayerData.Id is al string, dus doorgeven
//                 value => value) // Database string komt terug als string
//             .IsRequired();
//         
//         builder.Property(p => p.CurrentClubId)
//             .HasConversion(
//                 id => id, // string doorgeven
//                 value => value) // string terugkrijgen
//             .IsRequired();
//             
//         builder.Property(p => p.FullName)
//             .IsRequired()
//             .HasMaxLength(120);
//             
//         builder.Property(p => p.FaceUrl)
//             .IsRequired()
//             .HasMaxLength(200);
//             
//         builder.Property(p => p.DateOfBirth)
//             .IsRequired();
//             
//         builder.Property(p => p.TrainingLevel)
//             .IsRequired();
//             
//         builder.Property(p => p.NationalityId).IsRequired();
//             
//         builder.Property(p => p.CurrentClubId).IsRequired();
//             
//         builder.Property(p => p.HeightCm);
//         builder.Property(p => p.WeightKg);
//         
//         builder.Property(p => p.PreferredFoot)
//             .HasConversion<string>()
//             .IsRequired();
//             
//         builder.Property(p => p.NaturalPosition)
//             .HasConversion<string>()
//             .IsRequired();
//             
//         builder.Property(p => p.SecondaryPosition)
//             .HasConversion<string?>()
//             .IsRequired(false);
//             
//         builder.Property(p => p.OverallRating)
//             .IsRequired();
//             
//         builder.Property(p => p.ContractDurationSeasons)
//             .IsRequired();
//             
//         builder.Property(p => p.ContractStart)
//             .IsRequired();
//             
//         builder.Property(p => p.ContractEnd)
//             .IsRequired();
//             
//         builder.Property(p => p.IsOnTransferList)
//             .IsRequired();
//             
//         builder.Property(p => p.MarketValue)
//             .HasColumnType("numeric(18,2)")
//             .IsRequired();
//             
//         builder.Property(p => p.ShirtNumber)
//             .IsRequired();
//             
//         builder.Property(p => p.Titles)
//             .IsRequired();
//             
//         builder.Property(p => p.PlayerStatsId).IsRequired();
//         
//         // Ignore DTO/navigation properties
//         builder.Ignore(p => p.Stats);
//         // builder.Ignore(p => p.CurrentClub);
//         builder.Ignore(p => p.Age);
//         builder.Ignore(p => p.IsExpiringSoon);
//         builder.Ignore(p => p.CanIncreaseTrainingLevel);
//         
//         // RELATIE met ClubData
//         builder.HasOne(p => p.CurrentClub)
//             .WithMany(c => c.Players)  // ← VERANDERD: WithMany(c => c.Players)
//             .HasForeignKey(p => p.CurrentClubId)
//             .OnDelete(DeleteBehavior.Restrict);
//         
//         // ONE-TO-ONE RELATIE met PlayerStatsData
//         builder.HasOne(p => p.Stats)
//             .WithOne()  // PlayerStatsData heeft GEEN navigation property terug
//             .HasForeignKey<PlayerStatsData>(s => s.PlayerId)  // FK zit in PlayerStatsData
//             .HasPrincipalKey<PlayerData>(p => p.Id)  // PK in PlayerData
//             .OnDelete(DeleteBehavior.Cascade);
//             
//     }
// }