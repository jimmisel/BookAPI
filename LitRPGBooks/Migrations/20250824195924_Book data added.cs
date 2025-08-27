using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LitRPGBooks.Migrations
{
    /// <inheritdoc />
    public partial class Bookdataadded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Description", "Title" },
                values: new object[,]
                {
                    { 1, "Cosimo Yap", "A thrilling LitRPG adventure where the protagonist is trapped in a virtual reality game.", "The Gam3" },
                    { 2, "Ernest Cline", "A dystopian future where people escape their harsh realities by entering a virtual world called the OASIS.", "Ready Player One" },
                    { 3, "Reki Kawahara", "Players of a virtual reality MMORPG find themselves trapped in the game, where dying in the game means dying in real life.", "Sword Art Online" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
