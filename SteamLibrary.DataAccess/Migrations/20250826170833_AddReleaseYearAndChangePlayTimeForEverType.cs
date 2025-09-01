using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SteamLibrary.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddReleaseYearAndChangePlayTimeForEverType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<double>(
                name: "PlaytimeForever",
                table: "Games",
                type: "float",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "ReleaseYear",
                table: "GameDetails",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReleaseYear",
                table: "GameDetails");

            migrationBuilder.AlterColumn<int>(
                name: "PlaytimeForever",
                table: "Games",
                type: "int",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "float");
        }
    }
}
