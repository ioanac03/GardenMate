using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SP2026.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixedFKforPlantEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tips_Users_UserEntityId",
                table: "Tips");

            migrationBuilder.DropIndex(
                name: "IX_Tips_UserEntityId",
                table: "Tips");

            migrationBuilder.DropColumn(
                name: "UserEntityId",
                table: "Tips");

            migrationBuilder.UpdateData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: new Guid("a1b2c3d4-e5f6-47ae-a8b1-1234567890ab"),
                columns: new[] { "Location", "PlantType", "WaterFrequency" },
                values: new object[] { 1, 2, 2 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "UserEntityId",
                table: "Tips",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: new Guid("a1b2c3d4-e5f6-47ae-a8b1-1234567890ab"),
                columns: new[] { "Location", "PlantType", "WaterFrequency" },
                values: new object[] { 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Tips",
                keyColumn: "Id",
                keyValue: new Guid("a1b2c3d4-e5f6-4789-a123-456789abcdef"),
                column: "UserEntityId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_Tips_UserEntityId",
                table: "Tips",
                column: "UserEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tips_Users_UserEntityId",
                table: "Tips",
                column: "UserEntityId",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
