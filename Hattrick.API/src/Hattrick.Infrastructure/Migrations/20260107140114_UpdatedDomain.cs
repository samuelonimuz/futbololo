using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hattrick.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedDomain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Leagues",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ShortName = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    CountryName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CountryCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    FlagUrl = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    DifficultyLevel = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    MaxTeams = table.Column<int>(type: "integer", nullable: false),
                    PromotionSlots = table.Column<int>(type: "integer", nullable: false),
                    RelegationSlots = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Leagues", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Managers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    DisplayName = table.Column<string>(type: "text", nullable: false),
                    CountryName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CountryCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: false),
                    FlagUrl = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Titles = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'[]'::jsonb"),
                    Status = table.Column<string>(type: "text", nullable: false),
                    ProfilePictureUrl = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    CurrentLeagueId = table.Column<string>(type: "text", nullable: true),
                    CurrentClubId = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Managers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Players",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Information_FullName = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Information_FaceUrl = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Information_DateOfBirth = table.Column<DateOnly>(type: "date", nullable: false),
                    CountryName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CountryCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: false),
                    FlagUrl = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Information_HeightCm = table.Column<int>(type: "integer", nullable: true),
                    Information_WeightKg = table.Column<int>(type: "integer", nullable: true),
                    Information_PreferredFoot = table.Column<string>(type: "text", nullable: false),
                    Information_NaturalPosition = table.Column<string>(type: "text", nullable: false),
                    Information_SecondaryPosition = table.Column<string>(type: "text", nullable: true),
                    TrainingLevel = table.Column<int>(type: "integer", nullable: false),
                    CurrentClubId = table.Column<string>(type: "text", nullable: false),
                    OverallRating = table.Column<int>(type: "integer", nullable: false),
                    ContractDurationSeasons = table.Column<int>(type: "integer", nullable: false),
                    IsOnTransferList = table.Column<bool>(type: "boolean", nullable: false),
                    MarketValueAmount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    MarketValueCurrency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    ShirtNumber = table.Column<int>(type: "integer", nullable: false),
                    ContractStart = table.Column<DateOnly>(type: "date", nullable: false),
                    ContractEnd = table.Column<DateOnly>(type: "date", nullable: false),
                    Titles = table.Column<string>(type: "jsonb", nullable: false),
                    Stats_Attacking = table.Column<int>(type: "integer", nullable: false),
                    Stats_Defending = table.Column<int>(type: "integer", nullable: false),
                    Stats_Passing = table.Column<int>(type: "integer", nullable: false),
                    Stats_Dribbling = table.Column<int>(type: "integer", nullable: false),
                    Stats_Pace = table.Column<int>(type: "integer", nullable: false),
                    Stats_Stamina = table.Column<int>(type: "integer", nullable: false),
                    Stats_Goalkeeping = table.Column<int>(type: "integer", nullable: false),
                    Stats_Mental = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Players", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Season",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    LeagueId = table.Column<string>(type: "text", nullable: false),
                    StartYear = table.Column<int>(type: "integer", nullable: false),
                    Fixtures = table.Column<string>(type: "jsonb", nullable: false),
                    TableEntriesJson = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Season", x => x.Id);
                });

            migrationBuilder.CreateTable(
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
                name: "Clubs",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ShieldUrl = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    LeagueId = table.Column<string>(type: "text", nullable: false),
                    Tier = table.Column<string>(type: "text", nullable: false),
                    tShirtColor = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    PlayerCount = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    StadiumName = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    IsBackgroundClub = table.Column<bool>(type: "boolean", nullable: false),
                    BalanceAmount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    BalanceCurrency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    TransferBudgetAmount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    TransferBudgetCurrency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    WageBudgetAmount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    WageBudgetCurrency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    SeasonGoal = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clubs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Clubs_Leagues_LeagueId",
                        column: x => x.LeagueId,
                        principalTable: "Leagues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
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
                name: "Matches",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    HomeClubId = table.Column<string>(type: "text", nullable: false),
                    AwayClubId = table.Column<string>(type: "text", nullable: false),
                    IsPlayed = table.Column<bool>(type: "boolean", nullable: false),
                    HomeGoals = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    AwayGoals = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    RoundNumber = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Matches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Matches_Clubs_AwayClubId",
                        column: x => x.AwayClubId,
                        principalTable: "Clubs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Matches_Clubs_HomeClubId",
                        column: x => x.HomeClubId,
                        principalTable: "Clubs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Clubs_LeagueId",
                table: "Clubs",
                column: "LeagueId");

            migrationBuilder.CreateIndex(
                name: "IX_Managers_UserId",
                table: "Managers",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Matches_AwayClubId",
                table: "Matches",
                column: "AwayClubId");

            migrationBuilder.CreateIndex(
                name: "IX_Matches_HomeClubId",
                table: "Matches",
                column: "HomeClubId");

            migrationBuilder.CreateIndex(
                name: "IX_Matches_IsPlayed",
                table: "Matches",
                column: "IsPlayed");

            migrationBuilder.CreateIndex(
                name: "IX_Matches_RoundNumber",
                table: "Matches",
                column: "RoundNumber");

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
                name: "Managers");

            migrationBuilder.DropTable(
                name: "Matches");

            migrationBuilder.DropTable(
                name: "Players");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "Season");

            migrationBuilder.DropTable(
                name: "Clubs");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Leagues");
        }
    }
}
