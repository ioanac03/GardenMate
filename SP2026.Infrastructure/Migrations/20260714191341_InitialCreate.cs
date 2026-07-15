using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SP2026.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Plants",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdUser = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SoilType = table.Column<int>(type: "int", nullable: false),
                    PlantingDate = table.Column<DateOnly>(type: "date", nullable: false),
                    TempMax = table.Column<double>(type: "float", nullable: false),
                    WaterFrequency = table.Column<int>(type: "int", nullable: false),
                    Location = table.Column<int>(type: "int", nullable: false),
                    PlantType = table.Column<int>(type: "int", nullable: false),
                    Difficulty = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Plants_Users_IdUser",
                        column: x => x.IdUser,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RefreshHashTokenEntity",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HashToken = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Expires = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IdUser = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshHashTokenEntity", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshHashTokenEntity_Users_IdUser",
                        column: x => x.IdUser,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Images",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdUser = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdPlant = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UploadedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Images", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Images_Plants_IdPlant",
                        column: x => x.IdPlant,
                        principalTable: "Plants",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Images_Users_IdUser",
                        column: x => x.IdUser,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tips",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdUser = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdImage = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IdPlant = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Season = table.Column<int>(type: "int", nullable: false),
                    Instructions = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tools = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BestTiming = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CommonMistakes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tips", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tips_Images_IdImage",
                        column: x => x.IdImage,
                        principalTable: "Images",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Tips_Plants_IdPlant",
                        column: x => x.IdPlant,
                        principalTable: "Plants",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Tips_Users_IdUser",
                        column: x => x.IdUser,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdTip = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdUser = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comments_Tips_IdTip",
                        column: x => x.IdTip,
                        principalTable: "Tips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Comments_Users_IdUser",
                        column: x => x.IdUser,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "FirstName", "LastName", "PasswordHash" },
                values: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), "test@test.com", "Ion", "Popescu", "hash123" });

            migrationBuilder.InsertData(
                table: "Plants",
                columns: new[] { "Id", "Difficulty", "IdUser", "Location", "Name", "PlantType", "PlantingDate", "SoilType", "TempMax", "WaterFrequency" },
                values: new object[] { new Guid("a1b2c3d4-e5f6-47ae-a8b1-1234567890ab"), 0, new Guid("11111111-1111-1111-1111-111111111111"), 0, "Test Planta", 0, new DateOnly(2026, 7, 4), 0, 20.0, 0 });

            migrationBuilder.InsertData(
                table: "Images",
                columns: new[] { "Id", "ContentType", "FileName", "FilePath", "IdPlant", "IdUser", "UploadedAt" },
                values: new object[] { new Guid("33333333-3333-3333-3333-333333333333"), "image/jpeg", "cactus1.jpg", "/uploads/images/cactus1.jpg", new Guid("a1b2c3d4-e5f6-47ae-a8b1-1234567890ab"), new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 7, 4, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.InsertData(
                table: "Tips",
                columns: new[] { "Id", "BestTiming", "Category", "CommonMistakes", "Date", "IdImage", "IdPlant", "IdUser", "Instructions", "Season", "Title", "Tools" },
                values: new object[] { new Guid("a1b2c3d4-e5f6-4789-a123-456789abcdef"), "Morning", 0, "Overwatering", new DateOnly(2026, 7, 4), null, new Guid("a1b2c3d4-e5f6-47ae-a8b1-1234567890ab"), new Guid("11111111-1111-1111-1111-111111111111"), "Water daily", 1, "How to water your tomatoes", "Watering can" });

            migrationBuilder.InsertData(
                table: "Comments",
                columns: new[] { "Id", "Date", "Description", "IdTip", "IdUser" },
                values: new object[] { new Guid("cd99c6f3-e16f-47ae-a8b1-8756568b2d68"), new DateOnly(2026, 7, 3), "This is a test comment.", new Guid("a1b2c3d4-e5f6-4789-a123-456789abcdef"), new Guid("11111111-1111-1111-1111-111111111111") });

            migrationBuilder.CreateIndex(
                name: "IX_Comments_IdTip",
                table: "Comments",
                column: "IdTip");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_IdUser",
                table: "Comments",
                column: "IdUser");

            migrationBuilder.CreateIndex(
                name: "IX_Images_IdPlant",
                table: "Images",
                column: "IdPlant");

            migrationBuilder.CreateIndex(
                name: "IX_Images_IdUser",
                table: "Images",
                column: "IdUser");

            migrationBuilder.CreateIndex(
                name: "IX_Plants_IdUser",
                table: "Plants",
                column: "IdUser");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshHashTokenEntity_IdUser",
                table: "RefreshHashTokenEntity",
                column: "IdUser");

            migrationBuilder.CreateIndex(
                name: "IX_Tips_IdImage",
                table: "Tips",
                column: "IdImage");

            migrationBuilder.CreateIndex(
                name: "IX_Tips_IdPlant",
                table: "Tips",
                column: "IdPlant");

            migrationBuilder.CreateIndex(
                name: "IX_Tips_IdUser",
                table: "Tips",
                column: "IdUser");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "RefreshHashTokenEntity");

            migrationBuilder.DropTable(
                name: "Tips");

            migrationBuilder.DropTable(
                name: "Images");

            migrationBuilder.DropTable(
                name: "Plants");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
