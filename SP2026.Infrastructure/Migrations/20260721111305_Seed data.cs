using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SP2026.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Seeddata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "PasswordHash", "ProfilePicture", "Username" },
                values: new object[] { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "seeduser@example.com", "673d190b758967621da243f06c350ce68be4276174dc886560239fea923d4a5a", 0, "SeedUser" });

            migrationBuilder.InsertData(
                table: "Plants",
                columns: new[] { "Id", "Difficulty", "IdUser", "Location", "Name", "PlantType", "PlantingDate", "SoilType", "TempMax", "WaterFrequency" },
                values: new object[,]
                {
                    { new Guid("a1b2c3d4-e5f6-47ae-a8b1-1234567890aa"), 0, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), 0, "Aloe Vera", 0, new DateOnly(2026, 7, 4), 4, 30.0, 2 },
                    { new Guid("b1b2c3d4-e5f6-47ae-a8b1-1234567890bb"), 1, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), 1, "Tomato", 3, new DateOnly(2026, 6, 15), 0, 28.0, 1 },
                    { new Guid("c1b2c3d4-e5f6-47ae-a8b1-1234567890cc"), 1, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), 1, "Rose", 2, new DateOnly(2026, 5, 10), 4, 25.0, 2 }
                });

            migrationBuilder.InsertData(
                table: "Images",
                columns: new[] { "Id", "ContentType", "FileName", "FilePath", "IdPlant", "IdUser", "UploadedAt" },
                values: new object[,]
                {
                    { new Guid("33333333-3333-3333-3333-333333333331"), "image/jpeg", "aloe.jpg", "/uploads/images/aloe.jpg", new Guid("a1b2c3d4-e5f6-47ae-a8b1-1234567890aa"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new DateTime(2026, 7, 4, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("33333333-3333-3333-3333-333333333332"), "image/jpeg", "tomato.jpg", "/uploads/images/tomato.jpg", new Guid("b1b2c3d4-e5f6-47ae-a8b1-1234567890bb"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new DateTime(2026, 7, 4, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "image/jpeg", "rose.jpg", "/uploads/images/rose.jpg", new Guid("c1b2c3d4-e5f6-47ae-a8b1-1234567890cc"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new DateTime(2026, 7, 4, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Tips",
                columns: new[] { "Id", "BestTiming", "Category", "CommonMistakes", "Date", "IdImage", "IdPlant", "IdUser", "Instructions", "Season", "Title", "Tools" },
                values: new object[,]
                {
                    { new Guid("d1b2c3d4-e5f6-47ae-a8b1-1234567890dd"), "Morning", 0, "Overwatering", new DateOnly(2026, 7, 4), new Guid("33333333-3333-3333-3333-333333333331"), new Guid("a1b2c3d4-e5f6-47ae-a8b1-1234567890aa"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Water sparingly once every two weeks.", 1, "Watering Aloe", "None" },
                    { new Guid("d2b2c3d4-e5f6-47ae-a8b1-1234567890de"), "Evening", 1, "Underfeeding", new DateOnly(2026, 7, 4), new Guid("33333333-3333-3333-3333-333333333332"), new Guid("b1b2c3d4-e5f6-47ae-a8b1-1234567890bb"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Fertilize every 2 weeks.", 1, "Tomato Care", "Fertilizer" },
                    { new Guid("d3b2c3d4-e5f6-47ae-a8b1-1234567890df"), "Morning", 2, "Cutting too much", new DateOnly(2026, 7, 4), new Guid("33333333-3333-3333-3333-333333333333"), new Guid("c1b2c3d4-e5f6-47ae-a8b1-1234567890cc"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Prune in early spring to promote growth.", 0, "Pruning Roses", "Pruners" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Tips",
                keyColumn: "Id",
                keyValue: new Guid("d1b2c3d4-e5f6-47ae-a8b1-1234567890dd"));

            migrationBuilder.DeleteData(
                table: "Tips",
                keyColumn: "Id",
                keyValue: new Guid("d2b2c3d4-e5f6-47ae-a8b1-1234567890de"));

            migrationBuilder.DeleteData(
                table: "Tips",
                keyColumn: "Id",
                keyValue: new Guid("d3b2c3d4-e5f6-47ae-a8b1-1234567890df"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333331"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333332"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"));

            migrationBuilder.DeleteData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: new Guid("a1b2c3d4-e5f6-47ae-a8b1-1234567890aa"));

            migrationBuilder.DeleteData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: new Guid("b1b2c3d4-e5f6-47ae-a8b1-1234567890bb"));

            migrationBuilder.DeleteData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: new Guid("c1b2c3d4-e5f6-47ae-a8b1-1234567890cc"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"));
        }
    }
}
