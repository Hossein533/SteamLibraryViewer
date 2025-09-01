using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SteamLibrary.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GameDetails",
                columns: table => new
                {
                    AppId = table.Column<int>(type: "int", nullable: false),
                    ShortDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MetacriticScore = table.Column<int>(type: "int", nullable: true),
                    MetacriticUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Genres = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Developers = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Publishers = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameDetails", x => x.AppId);
                });

            migrationBuilder.CreateTable(
                name: "Games",
                columns: table => new
                {
                    AppId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PlaytimeForever = table.Column<int>(type: "int", nullable: false),
                    ImgIconUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImgLogoUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HasCommunityVisibleStats = table.Column<bool>(type: "bit", nullable: false),
                    DetailsAppId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Games", x => x.AppId);
                    table.ForeignKey(
                        name: "FK_Games_GameDetails_DetailsAppId",
                        column: x => x.DetailsAppId,
                        principalTable: "GameDetails",
                        principalColumn: "AppId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Games_DetailsAppId",
                table: "Games",
                column: "DetailsAppId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Games");

            migrationBuilder.DropTable(
                name: "GameDetails");
        }
    }
}
