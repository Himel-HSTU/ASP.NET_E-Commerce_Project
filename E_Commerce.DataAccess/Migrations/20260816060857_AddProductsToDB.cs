using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace E_Commerce.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddProductsToDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ISBN = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Author = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ListPrice = table.Column<double>(type: "float", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false),
                    Price50 = table.Column<double>(type: "float", nullable: false),
                    Price100 = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Author", "Description", "ISBN", "ListPrice", "Price", "Price100", "Price50", "Title" },
                values: new object[,]
                {
                    { 1, "Robert C. Martin", "A handbook of agile software craftsmanship, focused on writing readable and maintainable code.", "9780132350884", 45.0, 40.0, 30.0, 35.0, "Clean Code" },
                    { 2, "David Thomas, Andrew Hunt", "Practical tips and techniques for becoming a more effective and adaptable software developer.", "9780135957059", 50.0, 45.0, 35.0, 40.0, "The Pragmatic Programmer" },
                    { 3, "Erich Gamma, Richard Helm, Ralph Johnson, John Vlissides", "Elements of reusable object-oriented software, introducing the classic Gang of Four design patterns.", "9780201633610", 55.0, 50.0, 40.0, 45.0, "Design Patterns" },
                    { 4, "Kyle Simpson", "A deep dive into JavaScript's core mechanisms, covering scope, closures, and asynchronous programming.", "9781491924464", 30.0, 27.0, 20.0, 24.0, "You Don't Know JS" },
                    { 5, "Abraham Silberschatz, Henry Korth, S. Sudarshan", "A comprehensive introduction to database systems, covering design, implementation, and management.", "9780078022159", 65.0, 60.0, 48.0, 55.0, "Database System Concepts" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
