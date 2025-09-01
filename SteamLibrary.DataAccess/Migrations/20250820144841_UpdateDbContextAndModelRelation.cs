using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SteamLibrary.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDbContextAndModelRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Games_GameDetails_DetailsAppId",
                table: "Games");

            migrationBuilder.DropIndex(
                name: "IX_Games_DetailsAppId",
                table: "Games");

            migrationBuilder.DropColumn(
                name: "DetailsAppId",
                table: "Games");

            migrationBuilder.AddForeignKey(
                name: "FK_GameDetails_Games_AppId",
                table: "GameDetails",
                column: "AppId",
                principalTable: "Games",
                principalColumn: "AppId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GameDetails_Games_AppId",
                table: "GameDetails");

            migrationBuilder.AddColumn<int>(
                name: "DetailsAppId",
                table: "Games",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Games_DetailsAppId",
                table: "Games",
                column: "DetailsAppId");

            migrationBuilder.AddForeignKey(
                name: "FK_Games_GameDetails_DetailsAppId",
                table: "Games",
                column: "DetailsAppId",
                principalTable: "GameDetails",
                principalColumn: "AppId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
