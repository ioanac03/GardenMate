using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SP2026.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Seeddata2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "PasswordHash", "ProfilePicture", "Username" },
                values: new object[] { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "gardenMateManager@gmail.com", "Zz0ZC3WJZ2IdokPwbDUM5ovkJ2F03IhlYCOf6pI9Slo=", 0, "Manager" });

            migrationBuilder.InsertData(
                table: "Plants",
                columns: new[] { "Id", "Difficulty", "IdUser", "Location", "Name", "PlantType", "PlantingDate", "SoilType", "TempMax", "WaterFrequency" },
                values: new object[,]
                {
                    { new Guid("a2b2c3d4-e5f6-47ae-a8b1-1234567890aa"), 0, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), 0, "Cactus", 0, new DateOnly(2026, 7, 27), 4, 20.0, 2 },
                    { new Guid("b2b2c3d4-e5f6-47ae-a8b1-1234567890bb"), 1, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), 1, "Hydrangea", 2, new DateOnly(2026, 6, 26), 0, 28.0, 1 },
                    { new Guid("c2b2c3d4-e5f6-47ae-a8b1-1234567890cc"), 1, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), 1, "Peach Tree", 5, new DateOnly(2026, 5, 25), 0, 25.0, 2 }
                });

            migrationBuilder.InsertData(
                table: "Images",
                columns: new[] { "Id", "ContentType", "FileName", "FilePath", "IdPlant", "IdUser", "UploadedAt" },
                values: new object[,]
                {
                    { new Guid("33333333-3333-3333-3333-333333333334"), "image/jpeg", "cactus.jpg", "/uploads/images/cactus.jpg", new Guid("a2b2c3d4-e5f6-47ae-a8b1-1234567890aa"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new DateTime(2026, 7, 27, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("33333333-3333-3333-3333-333333333335"), "image/jpeg", "hydrangea.jpg", "/uploads/images/hydrangea.jpg", new Guid("b2b2c3d4-e5f6-47ae-a8b1-1234567890bb"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new DateTime(2026, 7, 26, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("33333333-3333-3333-3333-333333333336"), "image/jpeg", "peachtree.jpg", "/uploads/images/peachtree.jpg", new Guid("c2b2c3d4-e5f6-47ae-a8b1-1234567890cc"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new DateTime(2026, 7, 25, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Tips",
                columns: new[] { "Id", "BestTiming", "Category", "CommonMistakes", "Date", "IdImage", "IdPlant", "IdUser", "Instructions", "Season", "Title", "Tools" },
                values: new object[,]
                {
                    { new Guid("d4b2c3d4-e5f6-47ae-a8b1-1234567890dd"), "Morning", 0, "Overwatering", new DateOnly(2026, 7, 27), new Guid("33333333-3333-3333-3333-333333333334"), new Guid("a2b2c3d4-e5f6-47ae-a8b1-1234567890aa"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "I think i water it too much", 1, "Watering Cactus", "None" },
                    { new Guid("d5b2c3d4-e5f6-47ae-a8b1-1234567890de"), "Evening", 1, "Underfeeding", new DateOnly(2026, 7, 26), new Guid("33333333-3333-3333-3333-333333333335"), new Guid("b2b2c3d4-e5f6-47ae-a8b1-1234567890bb"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Fertilize every 2 weeks.", 1, "I discovered a good fertilizer for my hydrangea", "Fertilizer" },
                    { new Guid("d6b2c3d4-e5f6-47ae-a8b1-1234567890df"), "Morning", 2, "Forget to water it", new DateOnly(2026, 7, 25), new Guid("33333333-3333-3333-3333-333333333336"), new Guid("c2b2c3d4-e5f6-47ae-a8b1-1234567890cc"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "This tree only needs sun and watering", 0, "Peach Tree is easy to mantain", "water" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Tips",
                keyColumn: "Id",
                keyValue: new Guid("d4b2c3d4-e5f6-47ae-a8b1-1234567890dd"));

            migrationBuilder.DeleteData(
                table: "Tips",
                keyColumn: "Id",
                keyValue: new Guid("d5b2c3d4-e5f6-47ae-a8b1-1234567890de"));

            migrationBuilder.DeleteData(
                table: "Tips",
                keyColumn: "Id",
                keyValue: new Guid("d6b2c3d4-e5f6-47ae-a8b1-1234567890df"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333334"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333335"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333336"));

            migrationBuilder.DeleteData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: new Guid("a2b2c3d4-e5f6-47ae-a8b1-1234567890aa"));

            migrationBuilder.DeleteData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: new Guid("b2b2c3d4-e5f6-47ae-a8b1-1234567890bb"));

            migrationBuilder.DeleteData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: new Guid("c2b2c3d4-e5f6-47ae-a8b1-1234567890cc"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"));
        }
    }
}
