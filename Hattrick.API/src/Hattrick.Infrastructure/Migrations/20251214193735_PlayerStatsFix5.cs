using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hattrick.Infrastructure.Migrations
{
    /// <inheritdoc />
<<<<<<<< HEAD:Hattrick.API/src/Hattrick.Infrastructure/Migrations/20251214193735_PlayerStatsFix5.cs
    public partial class PlayerStatsFix5 : Migration
========
    public partial class PlayerStatsFix : Migration
>>>>>>>> origin/main:Hattrick.API/src/Hattrick.Infrastructure/Migrations/20251214162833_PlayerStatsFix.cs
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Countries",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    IsoCode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    FlagUrl = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.Id);
                });

            migrationBuilder.CreateTable(
<<<<<<<< HEAD:Hattrick.API/src/Hattrick.Infrastructure/Migrations/20251214193735_PlayerStatsFix5.cs
                name: "Players",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    FullName = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    FaceUrl = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: false),
                    TrainingLevel = table.Column<int>(type: "integer", nullable: false),
                    NationalityId = table.Column<string>(type: "text", nullable: false),
                    HeightCm = table.Column<int>(type: "integer", nullable: true),
                    WeightKg = table.Column<int>(type: "integer", nullable: true),
                    PreferredFoot = table.Column<string>(type: "text", nullable: false),
                    NaturalPosition = table.Column<string>(type: "text", nullable: false),
                    SecondaryPosition = table.Column<string>(type: "text", nullable: true),
                    CurrentClubId = table.Column<string>(type: "text", nullable: false),
                    OverallRating = table.Column<int>(type: "integer", nullable: false),
                    ContractDurationSeasons = table.Column<int>(type: "integer", nullable: false),
                    IsOnTransferList = table.Column<bool>(type: "boolean", nullable: false),
                    MarketValue = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    ShirtNumber = table.Column<int>(type: "integer", nullable: false),
                    ContractStart = table.Column<DateOnly>(type: "date", nullable: false),
                    ContractEnd = table.Column<DateOnly>(type: "date", nullable: false),
                    Titles = table.Column<int>(type: "integer", nullable: false),
                    PlayerStatsId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Players", x => x.Id);
                });

            migrationBuilder.CreateTable(
========
>>>>>>>> origin/main:Hattrick.API/src/Hattrick.Infrastructure/Migrations/20251214162833_PlayerStatsFix.cs
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Username = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Leagues",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ShortName = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    CountryId = table.Column<string>(type: "text", nullable: false),
                    DifficultyLevel = table.Column<int>(type: "integer", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    MaxTeams = table.Column<int>(type: "integer", nullable: false),
                    PromotionSlots = table.Column<int>(type: "integer", nullable: false),
                    RelegationSlots = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Leagues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Leagues_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PlayerStats",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    PlayerId = table.Column<string>(type: "text", nullable: false),
                    Attacking = table.Column<int>(type: "integer", nullable: false),
                    Defending = table.Column<int>(type: "integer", nullable: false),
                    Passing = table.Column<int>(type: "integer", nullable: false),
                    Dribbling = table.Column<int>(type: "integer", nullable: false),
                    Pace = table.Column<int>(type: "integer", nullable: false),
                    Stamina = table.Column<int>(type: "integer", nullable: false),
                    Goalkeeping = table.Column<int>(type: "integer", nullable: false),
                    Mental = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerStats", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlayerStats_Players_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "Players",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Managers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    DisplayName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Titles = table.Column<List<string>>(type: "text[]", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    currentClubId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Managers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Managers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    Token = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsRevoked = table.Column<bool>(type: "boolean", nullable: false),
                    IsUsed = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Clubs",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ShieldUrl = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    CountryId = table.Column<string>(type: "text", nullable: false),
                    LeagueId = table.Column<string>(type: "text", nullable: false),
                    Tier = table.Column<int>(type: "integer", nullable: false),
                    tShirtColor = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    PlayerCount = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    StadiumName = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    IsBackgroundClub = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clubs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Clubs_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Clubs_Leagues_LeagueId",
                        column: x => x.LeagueId,
                        principalTable: "Leagues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

<<<<<<<< HEAD:Hattrick.API/src/Hattrick.Infrastructure/Migrations/20251214193735_PlayerStatsFix5.cs
========
            migrationBuilder.CreateTable(
                name: "Players",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    FullName = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    FaceUrl = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: false),
                    TrainingLevel = table.Column<int>(type: "integer", nullable: false),
                    NationalityId = table.Column<string>(type: "text", nullable: false),
                    HeightCm = table.Column<int>(type: "integer", nullable: true),
                    WeightKg = table.Column<int>(type: "integer", nullable: true),
                    PreferredFoot = table.Column<string>(type: "text", nullable: false),
                    NaturalPosition = table.Column<string>(type: "text", nullable: false),
                    SecondaryPosition = table.Column<string>(type: "text", nullable: true),
                    CurrentClubId = table.Column<string>(type: "text", nullable: false),
                    OverallRating = table.Column<int>(type: "integer", nullable: false),
                    ContractDurationSeasons = table.Column<int>(type: "integer", nullable: false),
                    IsOnTransferList = table.Column<bool>(type: "boolean", nullable: false),
                    MarketValue = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    ShirtNumber = table.Column<int>(type: "integer", nullable: false),
                    ContractStart = table.Column<DateOnly>(type: "date", nullable: false),
                    ContractEnd = table.Column<DateOnly>(type: "date", nullable: false),
                    Titles = table.Column<int>(type: "integer", nullable: false),
                    PlayerData_FullName = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    PlayerData_FaceUrl = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    PlayerData_DateOfBirth = table.Column<DateOnly>(type: "date", nullable: true),
                    PlayerData_TrainingLevel = table.Column<int>(type: "integer", nullable: true),
                    PlayerData_NationalityId = table.Column<string>(type: "text", nullable: true),
                    PlayerData_CurrentClubId = table.Column<string>(type: "text", nullable: true),
                    PlayerData_HeightCm = table.Column<int>(type: "integer", nullable: true),
                    PlayerData_WeightKg = table.Column<int>(type: "integer", nullable: true),
                    PlayerData_PreferredFoot = table.Column<string>(type: "text", nullable: true),
                    PlayerData_NaturalPosition = table.Column<string>(type: "text", nullable: true),
                    PlayerData_SecondaryPosition = table.Column<string>(type: "text", nullable: true),
                    PlayerData_OverallRating = table.Column<int>(type: "integer", nullable: true),
                    PlayerData_ContractDurationSeasons = table.Column<int>(type: "integer", nullable: true),
                    PlayerData_ContractStart = table.Column<DateOnly>(type: "date", nullable: true),
                    PlayerData_ContractEnd = table.Column<DateOnly>(type: "date", nullable: true),
                    PlayerData_IsOnTransferList = table.Column<bool>(type: "boolean", nullable: true),
                    PlayerData_MarketValue = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    PlayerData_ShirtNumber = table.Column<int>(type: "integer", nullable: true),
                    PlayerData_Titles = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Players", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Players_Clubs_PlayerData_CurrentClubId",
                        column: x => x.PlayerData_CurrentClubId,
                        principalTable: "Clubs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PlayerStats",
                columns: table => new
                {
                    PlayerId = table.Column<string>(type: "text", nullable: false),
                    Attacking = table.Column<int>(type: "integer", nullable: false),
                    Defending = table.Column<int>(type: "integer", nullable: false),
                    Passing = table.Column<int>(type: "integer", nullable: false),
                    Dribbling = table.Column<int>(type: "integer", nullable: false),
                    Pace = table.Column<int>(type: "integer", nullable: false),
                    Stamina = table.Column<int>(type: "integer", nullable: false),
                    Goalkeeping = table.Column<int>(type: "integer", nullable: false),
                    Mental = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerStats", x => x.PlayerId);
                    table.ForeignKey(
                        name: "FK_PlayerStats_Players_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "Players",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

>>>>>>>> origin/main:Hattrick.API/src/Hattrick.Infrastructure/Migrations/20251214162833_PlayerStatsFix.cs
            migrationBuilder.CreateIndex(
                name: "IX_Clubs_CountryId",
                table: "Clubs",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Clubs_LeagueId",
                table: "Clubs",
                column: "LeagueId");

            migrationBuilder.CreateIndex(
                name: "IX_Leagues_CountryId",
                table: "Leagues",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Managers_UserId",
                table: "Managers",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
<<<<<<<< HEAD:Hattrick.API/src/Hattrick.Infrastructure/Migrations/20251214193735_PlayerStatsFix5.cs
                name: "IX_PlayerStats_PlayerId",
                table: "PlayerStats",
                column: "PlayerId",
                unique: true);
========
                name: "IX_Players_PlayerData_CurrentClubId",
                table: "Players",
                column: "PlayerData_CurrentClubId");
>>>>>>>> origin/main:Hattrick.API/src/Hattrick.Infrastructure/Migrations/20251214162833_PlayerStatsFix.cs

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_Token",
                table: "RefreshTokens",
                column: "Token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Clubs");

            migrationBuilder.DropTable(
<<<<<<<< HEAD:Hattrick.API/src/Hattrick.Infrastructure/Migrations/20251214193735_PlayerStatsFix5.cs
                name: "Managers");

            migrationBuilder.DropTable(
========
>>>>>>>> origin/main:Hattrick.API/src/Hattrick.Infrastructure/Migrations/20251214162833_PlayerStatsFix.cs
                name: "PlayerStats");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
<<<<<<<< HEAD:Hattrick.API/src/Hattrick.Infrastructure/Migrations/20251214193735_PlayerStatsFix5.cs
                name: "Leagues");

            migrationBuilder.DropTable(
========
>>>>>>>> origin/main:Hattrick.API/src/Hattrick.Infrastructure/Migrations/20251214162833_PlayerStatsFix.cs
                name: "Players");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
<<<<<<<< HEAD:Hattrick.API/src/Hattrick.Infrastructure/Migrations/20251214193735_PlayerStatsFix5.cs
========
                name: "Clubs");

            migrationBuilder.DropTable(
                name: "Leagues");

            migrationBuilder.DropTable(
>>>>>>>> origin/main:Hattrick.API/src/Hattrick.Infrastructure/Migrations/20251214162833_PlayerStatsFix.cs
                name: "Countries");
        }
    }
}
