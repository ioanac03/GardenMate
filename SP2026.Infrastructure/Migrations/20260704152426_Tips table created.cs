using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SP2026.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Tipstablecreated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tips",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdUser = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdImage = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IdPlant = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tips", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Tips",
                columns: new[] { "Id", "Category", "Date", "Description", "IdImage", "IdPlant", "IdUser", "Title" },
                values: new object[] { new Guid("a1b2c3d4-e5f6-4789-a123-456789abcdef"), 0, new DateOnly(2026, 7, 4), "This is a test tip about watering.", null, new Guid("22222222-2222-2222-2222-222222222222"), new Guid("11111111-1111-1111-1111-111111111111"), "How to water your tomatoes" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tips");
        }
    }
}
