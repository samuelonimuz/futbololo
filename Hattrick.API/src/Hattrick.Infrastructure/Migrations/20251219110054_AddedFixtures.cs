using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hattrick.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedFixtures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Matches");
        }
    }
}
