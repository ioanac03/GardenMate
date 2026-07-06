using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SP2026.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ChangeTipPlantToManyToMany : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tips_Plants_IdPlant",
                table: "Tips");

            migrationBuilder.DropIndex(
                name: "IX_Tips_IdPlant",
                table: "Tips");

            migrationBuilder.DeleteData(
                table: "Tips",
                keyColumn: "Id",
                keyValue: new Guid("a1b2c3d4-e5f6-4789-a123-456789abcdef"));

            migrationBuilder.DropColumn(
                name: "IdPlant",
                table: "Tips");

            migrationBuilder.CreateTable(
                name: "TipPlants",
                columns: table => new
                {
                    PlantsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TipEntityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipPlants", x => new { x.PlantsId, x.TipEntityId });
                    table.ForeignKey(
                        name: "FK_TipPlants_Plants_PlantsId",
                        column: x => x.PlantsId,
                        principalTable: "Plants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TipPlants_Tips_TipEntityId",
                        column: x => x.TipEntityId,
                        principalTable: "Tips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TipPlants_TipEntityId",
                table: "TipPlants",
                column: "TipEntityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TipPlants");

            migrationBuilder.AddColumn<Guid>(
                name: "IdPlant",
                table: "Tips",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.InsertData(
                table: "Tips",
                columns: new[] { "Id", "Category", "Date", "Description", "IdImage", "IdPlant", "IdUser", "Title" },
                values: new object[] { new Guid("a1b2c3d4-e5f6-4789-a123-456789abcdef"), 0, new DateOnly(2026, 7, 4), "This is a test tip about watering.", null, new Guid("22222222-2222-2222-2222-222222222222"), new Guid("11111111-1111-1111-1111-111111111111"), "How to water your tomatoes" });

            migrationBuilder.CreateIndex(
                name: "IX_Tips_IdPlant",
                table: "Tips",
                column: "IdPlant");

            migrationBuilder.AddForeignKey(
                name: "FK_Tips_Plants_IdPlant",
                table: "Tips",
                column: "IdPlant",
                principalTable: "Plants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
