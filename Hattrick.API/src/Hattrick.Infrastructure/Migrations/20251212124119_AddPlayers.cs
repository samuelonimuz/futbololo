using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hattrick.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPlayers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                    PreferredFoot = table.Column<int>(type: "integer", nullable: false),
                    NaturalPosition = table.Column<int>(type: "integer", nullable: false),
                    SecondaryPosition = table.Column<int>(type: "integer", nullable: true),
                    CurrentClubId = table.Column<string>(type: "text", nullable: false),
                    OverallRating = table.Column<int>(type: "integer", nullable: false),
                    ContractDurationSeasons = table.Column<int>(type: "integer", nullable: false),
                    IsOnTransferList = table.Column<bool>(type: "boolean", nullable: false),
                    MarketValue = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    ShirtNumber = table.Column<int>(type: "integer", nullable: false),
                    ContractStart = table.Column<DateOnly>(type: "date", nullable: false),
                    ContractEnd = table.Column<DateOnly>(type: "date", nullable: false),
                    Titles = table.Column<int>(type: "integer", nullable: false),
                    ClubId = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Players", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Players_Clubs_ClubId",
                        column: x => x.ClubId,
                        principalTable: "Clubs",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Players_ClubId",
                table: "Players",
                column: "ClubId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Players");
        }
    }
}
