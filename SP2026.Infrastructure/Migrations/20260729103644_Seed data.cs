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
                values: new object[,]
                {
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "tinysprout@gmail.com", "Zz0ZC3WJZ2IdokPwbDUM5ovkJ2F03IhlYCOf6pI9Slo=", 0, "TinySprout" },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "daisylover@gmail.com", "Zz0ZC3WJZ2IdokPwbDUM5ovkJ2F03IhlYCOf6pI9Slo=", 0, "DaisyLover" },
                    { new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"), "admin@gmail.com", "Zz0ZC3WJZ2IdokPwbDUM5ovkJ2F03IhlYCOf6pI9Slo=", 3, "admin" }
                });

            migrationBuilder.InsertData(
                table: "Plants",
                columns: new[] { "Id", "Difficulty", "IdUser", "Location", "Name", "PlantType", "PlantingDate", "SoilType", "TempMax", "WaterFrequency" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), 1, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), 1, "Zucchini", 3, new DateOnly(2026, 1, 1), 0, 25.0, 2 },
                    { new Guid("11111111-1111-1111-1111-111111111112"), 0, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), 1, "Lily", 2, new DateOnly(2026, 6, 16), 0, 28.0, 1 },
                    { new Guid("22222222-2222-2222-2222-222222222222"), 0, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), 1, "Cuccumber", 3, new DateOnly(2025, 5, 10), 2, 25.0, 2 },
                    { new Guid("22222222-2222-2222-2222-222222222223"), 1, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), 1, "Cuccumber", 3, new DateOnly(2026, 5, 21), 0, 25.0, 2 },
                    { new Guid("44444444-4444-4444-4444-444444444444"), 0, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), 1, "Apple Tree", 5, new DateOnly(2026, 4, 10), 2, 25.0, 2 },
                    { new Guid("a1b2c3d4-e5f6-47ae-a8b1-1234567890aa"), 0, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), 0, "Aloe Vera", 0, new DateOnly(2026, 7, 4), 4, 30.0, 2 },
                    { new Guid("a2b2c3d4-e5f6-47ae-a8b1-1234567890aa"), 0, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), 0, "Cactus", 0, new DateOnly(2026, 7, 26), 4, 20.0, 2 },
                    { new Guid("b1b2c3d4-e5f6-47ae-a8b1-1234567890bb"), 1, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), 1, "Tomato", 3, new DateOnly(2026, 6, 15), 0, 28.0, 1 },
                    { new Guid("b2b2c3d4-e5f6-47ae-a8b1-1234567890bb"), 1, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), 1, "Hydrangea", 2, new DateOnly(2026, 6, 26), 0, 28.0, 1 },
                    { new Guid("c1b2c3d4-e5f6-47ae-a8b1-1234567890cc"), 1, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), 1, "Rose", 2, new DateOnly(2026, 5, 10), 4, 25.0, 2 },
                    { new Guid("c2b2c3d4-e5f6-47ae-a8b1-1234567890cc"), 1, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), 1, "Peach Tree", 5, new DateOnly(2026, 5, 25), 0, 25.0, 2 }
                });

            migrationBuilder.InsertData(
                table: "Images",
                columns: new[] { "Id", "ContentType", "FileName", "FilePath", "IdPlant", "IdUser", "UploadedAt" },
                values: new object[,]
                {
                    { new Guid("33333333-3333-3333-3333-333333333316"), "image/jpeg", "lily.jpeg", "/uploads/images/lily.jpeg", new Guid("11111111-1111-1111-1111-111111111112"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new DateTime(2026, 7, 26, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("33333333-3333-3333-3333-333333333317"), "image/jpeg", "cuccumber2.jpeg", "/uploads/images/cuccumber2.jpeg", new Guid("22222222-2222-2222-2222-222222222223"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new DateTime(2026, 7, 25, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("33333333-3333-3333-3333-333333333331"), "image/jpeg", "aloe.jpg", "/uploads/images/aloe.jpg", new Guid("a1b2c3d4-e5f6-47ae-a8b1-1234567890aa"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new DateTime(2026, 7, 4, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("33333333-3333-3333-3333-333333333332"), "image/jpeg", "tomato.jpg", "/uploads/images/tomato.jpg", new Guid("b1b2c3d4-e5f6-47ae-a8b1-1234567890bb"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new DateTime(2026, 7, 4, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "image/jpeg", "rose.jpg", "/uploads/images/rose.jpg", new Guid("c1b2c3d4-e5f6-47ae-a8b1-1234567890cc"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new DateTime(2026, 7, 4, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("33333333-3333-3333-3333-333333333334"), "image/jpeg", "cactus.jpg", "/uploads/images/cactus.jpg", new Guid("a2b2c3d4-e5f6-47ae-a8b1-1234567890aa"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new DateTime(2026, 7, 26, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("33333333-3333-3333-3333-333333333335"), "image/jpeg", "hydrangea.jpg", "/uploads/images/hydrangea.jpg", new Guid("b2b2c3d4-e5f6-47ae-a8b1-1234567890bb"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new DateTime(2026, 7, 26, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("33333333-3333-3333-3333-333333333336"), "image/jpeg", "peachtree.jpg", "/uploads/images/peachtree.jpg", new Guid("c2b2c3d4-e5f6-47ae-a8b1-1234567890cc"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new DateTime(2026, 7, 25, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("33333333-3333-3333-3333-333333333337"), "image/jpeg", "zucchini.jpeg", "/uploads/images/zucchini.jpeg", new Guid("a1b2c3d4-e5f6-47ae-a8b1-1234567890aa"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("33333333-3333-3333-3333-333333333338"), "image/jpeg", "cuccumber.jpeg", "/uploads/images/cuccumber.jpeg", new Guid("b1b2c3d4-e5f6-47ae-a8b1-1234567890bb"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new DateTime(2025, 5, 10, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("33333333-3333-3333-3333-333333333339"), "image/jpeg", "appletree2.jpeg", "/uploads/images/appletree2.jpeg", new Guid("c1b2c3d4-e5f6-47ae-a8b1-1234567890cc"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new DateTime(2026, 7, 4, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Tips",
                columns: new[] { "Id", "BestTiming", "Category", "CommonMistakes", "Date", "IdImage", "IdPlant", "IdUser", "Instructions", "Season", "Title", "Tools" },
                values: new object[,]
                {
                    { new Guid("d1b2c3d4-e5f6-47ae-a8b1-1234567890d1"), "-", 1, "Not watering deeply enough, you risk fertilizer burn", new DateOnly(2026, 3, 22), new Guid("33333333-3333-3333-3333-333333333337"), new Guid("11111111-1111-1111-1111-111111111111"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Fertilize zucchini regularly by side-dressing with a balanced organic vegetable fertilizer or compost every 3 to 4 weeks starting when flowers begin to appear, using a hand trowel to gently work the nutrients into the soil.", 1, "Fertilizing Zucchini", "-" },
                    { new Guid("d1b2c3d4-e5f6-47ae-a8b1-1234567890dd"), "Morning", 0, "Overwatering", new DateOnly(2026, 7, 4), new Guid("33333333-3333-3333-3333-333333333331"), new Guid("a1b2c3d4-e5f6-47ae-a8b1-1234567890aa"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Water sparingly once every two weeks.", 1, "Watering Aloe", "None" },
                    { new Guid("d2b2c3d4-e5f6-47ae-a8b1-1234567890d2"), "Morning", 5, "Inconsistent Watering", new DateOnly(2026, 3, 2), new Guid("33333333-3333-3333-3333-333333333338"), new Guid("22222222-2222-2222-2222-222222222222"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Water cucumbers consistently with about one inch of water per week—ideally using a soaker hose in the early morning—and provide a sturdy trellis for vertical support. To ensure a bountiful harvest, start seeds indoors 3 to 4 weeks before the last spring frost or direct sow them outdoors once soil temperatures reliably reach 70°F (21°C).", 1, "How to love your cuccumber", "Soaker hose" },
                    { new Guid("d2b2c3d4-e5f6-47ae-a8b1-1234567890de"), "Evening", 1, "Underfeeding", new DateOnly(2026, 7, 4), new Guid("33333333-3333-3333-3333-333333333332"), new Guid("b1b2c3d4-e5f6-47ae-a8b1-1234567890bb"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Fertilize every 2 weeks.", 1, "Tomato Care", "Fertilizer" },
                    { new Guid("d3b2c3d4-e5f6-47ae-a8b1-1234567890d3"), "Early spring", 4, "-", new DateOnly(2026, 7, 14), new Guid("33333333-3333-3333-3333-333333333339"), new Guid("44444444-4444-4444-4444-444444444444"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Protect apple trees from pests by applying dormant oil in the early spring before buds break to smother overwintering insects, and hang pheromone traps in the late spring to monitor and control codling moths.", 0, "Protect apple trees from pests", "-" },
                    { new Guid("d3b2c3d4-e5f6-47ae-a8b1-1234567890df"), "Morning", 2, "Cutting too much", new DateOnly(2026, 7, 4), new Guid("33333333-3333-3333-3333-333333333333"), new Guid("c1b2c3d4-e5f6-47ae-a8b1-1234567890cc"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Prune in early spring to promote growth.", 0, "Pruning Roses", "Pruners" },
                    { new Guid("d4b2c3d4-e5f6-47ae-a8b1-1234567890dd"), "Morning", 0, "Overwatering", new DateOnly(2026, 7, 26), new Guid("33333333-3333-3333-3333-333333333334"), new Guid("a2b2c3d4-e5f6-47ae-a8b1-1234567890aa"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "I think i water it too much", 1, "Watering Cactus", "None" },
                    { new Guid("d5b2c3d4-e5f6-47ae-a8b1-1234567890de"), "Evening", 1, "Underfeeding", new DateOnly(2026, 7, 26), new Guid("33333333-3333-3333-3333-333333333335"), new Guid("b2b2c3d4-e5f6-47ae-a8b1-1234567890bb"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Fertilize every 2 weeks.", 1, "I discovered a good fertilizer for my hydrangea", "Fertilizer" },
                    { new Guid("d5b2c3d4-e5f6-47ae-a8b1-1234567891de"), "Early morning", 1, "-", new DateOnly(2026, 2, 26), new Guid("33333333-3333-3333-3333-333333333316"), new Guid("11111111-1111-1111-1111-111111111112"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Water lilies deeply once a week—allowing the top inch of soil to dry out between waterings—using a soaker hose or watering can with a long spout. To help retain moisture and suppress weeds around the root zone, apply a 2-to-3-inch layer of organic mulch using a garden towel.", 0, "The best advice for watering lillies", "-" },
                    { new Guid("d6b2c3d4-e5f6-47ae-a8b1-1234567890df"), "Morning", 2, "Forget to water it", new DateOnly(2026, 7, 25), new Guid("33333333-3333-3333-3333-333333333336"), new Guid("c2b2c3d4-e5f6-47ae-a8b1-1234567890cc"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "This tree only needs sun and watering", 0, "Peach Tree is easy to mantain", "water" },
                    { new Guid("d6b2c3d4-e5f6-47ae-a8b1-1234567891df"), "Morning", 2, "Forget to water it", new DateOnly(2026, 7, 25), new Guid("33333333-3333-3333-3333-333333333317"), new Guid("22222222-2222-2222-2222-222222222223"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "To protect your cucumbers from pests, practice crop rotation and install row covers early, removing them only when flowers appear for pollination. Additionally, handpick visible insects and apply organic neem oil in the evening to safeguard beneficial pollinators.", 0, "Advice for pest protection", "water" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Tips",
                keyColumn: "Id",
                keyValue: new Guid("d1b2c3d4-e5f6-47ae-a8b1-1234567890d1"));

            migrationBuilder.DeleteData(
                table: "Tips",
                keyColumn: "Id",
                keyValue: new Guid("d1b2c3d4-e5f6-47ae-a8b1-1234567890dd"));

            migrationBuilder.DeleteData(
                table: "Tips",
                keyColumn: "Id",
                keyValue: new Guid("d2b2c3d4-e5f6-47ae-a8b1-1234567890d2"));

            migrationBuilder.DeleteData(
                table: "Tips",
                keyColumn: "Id",
                keyValue: new Guid("d2b2c3d4-e5f6-47ae-a8b1-1234567890de"));

            migrationBuilder.DeleteData(
                table: "Tips",
                keyColumn: "Id",
                keyValue: new Guid("d3b2c3d4-e5f6-47ae-a8b1-1234567890d3"));

            migrationBuilder.DeleteData(
                table: "Tips",
                keyColumn: "Id",
                keyValue: new Guid("d3b2c3d4-e5f6-47ae-a8b1-1234567890df"));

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
                keyValue: new Guid("d5b2c3d4-e5f6-47ae-a8b1-1234567891de"));

            migrationBuilder.DeleteData(
                table: "Tips",
                keyColumn: "Id",
                keyValue: new Guid("d6b2c3d4-e5f6-47ae-a8b1-1234567890df"));

            migrationBuilder.DeleteData(
                table: "Tips",
                keyColumn: "Id",
                keyValue: new Guid("d6b2c3d4-e5f6-47ae-a8b1-1234567891df"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333316"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333317"));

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
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333337"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333338"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333339"));

            migrationBuilder.DeleteData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));

            migrationBuilder.DeleteData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"));

            migrationBuilder.DeleteData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"));

            migrationBuilder.DeleteData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111112"));

            migrationBuilder.DeleteData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222223"));

            migrationBuilder.DeleteData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: new Guid("a1b2c3d4-e5f6-47ae-a8b1-1234567890aa"));

            migrationBuilder.DeleteData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: new Guid("a2b2c3d4-e5f6-47ae-a8b1-1234567890aa"));

            migrationBuilder.DeleteData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: new Guid("b1b2c3d4-e5f6-47ae-a8b1-1234567890bb"));

            migrationBuilder.DeleteData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: new Guid("b2b2c3d4-e5f6-47ae-a8b1-1234567890bb"));

            migrationBuilder.DeleteData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: new Guid("c1b2c3d4-e5f6-47ae-a8b1-1234567890cc"));

            migrationBuilder.DeleteData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: new Guid("c2b2c3d4-e5f6-47ae-a8b1-1234567890cc"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"));
        }
    }
}
