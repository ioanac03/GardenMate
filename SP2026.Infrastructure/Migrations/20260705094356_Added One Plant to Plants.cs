using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SP2026.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedOnePlanttoPlants : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                 table: "Plants",
                 columns: new[] { "Id", "IdUser", "Name", "SoilType", "PlantingDate", "TempMax", "WaterQuantity", "Location" },
                 values: new object[] { new Guid("a1b2c3d4-e5f6-47ae-a8b1-1234567890ab"), new Guid("3fa85f64-5717-4562-b3fc-2c963f66afa6"), "Test Planta", 0, new DateOnly(2026, 7, 4), 20.0, 5.0, 0 });

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                 table: "Plants",
                 keyColumn: "Id",
                 keyValue: new Guid("a1b2c3d4-e5f6-47ae-a8b1-1234567890ab"));
        }
    }
}
