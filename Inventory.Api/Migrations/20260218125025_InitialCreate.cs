using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Inventory.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    SKU = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Price = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Stock = table.Column<int>(type: "integer", nullable: false),
                    CategoryId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Electronics" },
                    { 2, "Books" },
                    { 3, "Clothing" },
                    { 4, "Groceries" },
                    { 5, "Accessories" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "Description", "Name", "Price", "SKU", "Stock", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 2, new DateTime(2026, 2, 18, 12, 50, 25, 356, DateTimeKind.Utc).AddTicks(7886), null, "Product 1", 101m, "SKU-001", 11, null },
                    { 2, 3, new DateTime(2026, 2, 18, 12, 50, 25, 356, DateTimeKind.Utc).AddTicks(7892), null, "Product 2", 102m, "SKU-002", 12, null },
                    { 3, 4, new DateTime(2026, 2, 18, 12, 50, 25, 356, DateTimeKind.Utc).AddTicks(7943), null, "Product 3", 103m, "SKU-003", 13, null },
                    { 4, 5, new DateTime(2026, 2, 18, 12, 50, 25, 356, DateTimeKind.Utc).AddTicks(7948), null, "Product 4", 104m, "SKU-004", 14, null },
                    { 5, 1, new DateTime(2026, 2, 18, 12, 50, 25, 356, DateTimeKind.Utc).AddTicks(7951), null, "Product 5", 105m, "SKU-005", 15, null },
                    { 6, 2, new DateTime(2026, 2, 18, 12, 50, 25, 356, DateTimeKind.Utc).AddTicks(7956), null, "Product 6", 106m, "SKU-006", 16, null },
                    { 7, 3, new DateTime(2026, 2, 18, 12, 50, 25, 356, DateTimeKind.Utc).AddTicks(7960), null, "Product 7", 107m, "SKU-007", 17, null },
                    { 8, 4, new DateTime(2026, 2, 18, 12, 50, 25, 356, DateTimeKind.Utc).AddTicks(7964), null, "Product 8", 108m, "SKU-008", 18, null },
                    { 9, 5, new DateTime(2026, 2, 18, 12, 50, 25, 356, DateTimeKind.Utc).AddTicks(7967), null, "Product 9", 109m, "SKU-009", 19, null },
                    { 10, 1, new DateTime(2026, 2, 18, 12, 50, 25, 356, DateTimeKind.Utc).AddTicks(7975), null, "Product 10", 110m, "SKU-010", 20, null },
                    { 11, 2, new DateTime(2026, 2, 18, 12, 50, 25, 356, DateTimeKind.Utc).AddTicks(7979), null, "Product 11", 111m, "SKU-011", 21, null },
                    { 12, 3, new DateTime(2026, 2, 18, 12, 50, 25, 356, DateTimeKind.Utc).AddTicks(7982), null, "Product 12", 112m, "SKU-012", 22, null },
                    { 13, 4, new DateTime(2026, 2, 18, 12, 50, 25, 356, DateTimeKind.Utc).AddTicks(7986), null, "Product 13", 113m, "SKU-013", 23, null },
                    { 14, 5, new DateTime(2026, 2, 18, 12, 50, 25, 356, DateTimeKind.Utc).AddTicks(7990), null, "Product 14", 114m, "SKU-014", 24, null },
                    { 15, 1, new DateTime(2026, 2, 18, 12, 50, 25, 356, DateTimeKind.Utc).AddTicks(7994), null, "Product 15", 115m, "SKU-015", 25, null },
                    { 16, 2, new DateTime(2026, 2, 18, 12, 50, 25, 356, DateTimeKind.Utc).AddTicks(7997), null, "Product 16", 116m, "SKU-016", 26, null },
                    { 17, 3, new DateTime(2026, 2, 18, 12, 50, 25, 356, DateTimeKind.Utc).AddTicks(8001), null, "Product 17", 117m, "SKU-017", 27, null },
                    { 18, 4, new DateTime(2026, 2, 18, 12, 50, 25, 356, DateTimeKind.Utc).AddTicks(8006), null, "Product 18", 118m, "SKU-018", 28, null },
                    { 19, 5, new DateTime(2026, 2, 18, 12, 50, 25, 356, DateTimeKind.Utc).AddTicks(8009), null, "Product 19", 119m, "SKU-019", 29, null },
                    { 20, 1, new DateTime(2026, 2, 18, 12, 50, 25, 356, DateTimeKind.Utc).AddTicks(8013), null, "Product 20", 120m, "SKU-020", 30, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_SKU",
                table: "Products",
                column: "SKU",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
