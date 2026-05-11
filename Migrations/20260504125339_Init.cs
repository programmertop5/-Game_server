using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Server.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Games",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Price = table.Column<double>(type: "float", nullable: false),
                    YearOfRelease = table.Column<int>(type: "int", nullable: false),
                    PictureFilePath = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Games", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Games",
                columns: new[] { "Id", "Description", "Name", "PictureFilePath", "Price", "YearOfRelease" },
                values: new object[,]
                {
                    { 1, "RPG від CD Projekt", "Witcher 3", "witcher3.jpg", 299.0, 2015 },
                    { 2, "Sci-Fi RPG", "Cyberpunk 2077", "cyberpunk.jpg", 499.0, 2020 },
                    { 3, "Sandbox гра", "Minecraft", "minecraft.jpg", 199.0, 2011 },
                    { 4, "Open world екшн", "GTA V", "gtav.jpg", 349.0, 2013 },
                    { 5, "Вестерн екшн", "Red Dead Redemption 2", "rdr2.jpg", 399.0, 2018 },
                    { 6, "Екшн про вікінгів", "Assassin's Creed Valhalla", "ac_valhalla.jpg", 459.0, 2020 },
                    { 7, "Шутер від першої особи", "Far Cry 5", "farcry5.jpg", 299.0, 2018 },
                    { 8, "Battle Royale шутер", "Call of Duty: Warzone", "warzone.jpg", 0.0, 2020 },
                    { 9, "MOBA гра", "Dota 2", "dota2.jpg", 0.0, 2013 },
                    { 10, "Онлайн шутер", "CS:GO", "csgo.jpg", 0.0, 2012 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Games");
        }
    }
}
