using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hattrick.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class fixedClubs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Players_Clubs_ClubId",
                table: "Players");

            migrationBuilder.DropIndex(
                name: "IX_Players_ClubId",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "ClubId",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "Catergory",
                table: "Clubs");

            migrationBuilder.DropColumn(
                name: "ManagerId",
                table: "Clubs");

            migrationBuilder.RenameColumn(
                name: "TrainingSessionsLeft",
                table: "Clubs",
                newName: "PlayerCount");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PlayerCount",
                table: "Clubs",
                newName: "TrainingSessionsLeft");

            migrationBuilder.AddColumn<string>(
                name: "ClubId",
                table: "Players",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Catergory",
                table: "Clubs",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ManagerId",
                table: "Clubs",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Players_ClubId",
                table: "Players",
                column: "ClubId");

            migrationBuilder.AddForeignKey(
                name: "FK_Players_Clubs_ClubId",
                table: "Players",
                column: "ClubId",
                principalTable: "Clubs",
                principalColumn: "Id");
        }
    }
}
