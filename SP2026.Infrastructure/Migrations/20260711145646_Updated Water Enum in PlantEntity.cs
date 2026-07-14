using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SP2026.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedWaterEnuminPlantEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WaterQuantity",
                table: "Plants");

            migrationBuilder.AddColumn<int>(
                name: "WaterFrequency",
                table: "Plants",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WaterFrequency",
                table: "Plants");

            migrationBuilder.AddColumn<double>(
                name: "WaterQuantity",
                table: "Plants",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }
    }
}
