using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SP2026.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddednewcolumnstoPlantTableandTipsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BestTiming",
                table: "Tips",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CommonMistakes",
                table: "Tips",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Instructions",
                table: "Tips",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Season",
                table: "Tips",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Tools",
                table: "Tips",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Difficulty",
                table: "Plants",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PlantType",
                table: "Plants",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Tips",
                keyColumn: "Id",
                keyValue: new Guid("a1b2c3d4-e5f6-4789-a123-456789abcdef"),
                columns: new[] { "BestTiming", "CommonMistakes", "Instructions", "Season", "Tools" },
                values: new object[] { "Morning", "Overwatering", "Water daily", 1, "Watering can" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BestTiming",
                table: "Tips");

            migrationBuilder.DropColumn(
                name: "CommonMistakes",
                table: "Tips");

            migrationBuilder.DropColumn(
                name: "Instructions",
                table: "Tips");

            migrationBuilder.DropColumn(
                name: "Season",
                table: "Tips");

            migrationBuilder.DropColumn(
                name: "Tools",
                table: "Tips");

            migrationBuilder.DropColumn(
                name: "Difficulty",
                table: "Plants");

            migrationBuilder.DropColumn(
                name: "PlantType",
                table: "Plants");
        }
    }
}
