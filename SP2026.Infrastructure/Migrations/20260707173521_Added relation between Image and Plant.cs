using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SP2026.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedrelationbetweenImageandPlant : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Tips");

            migrationBuilder.AlterColumn<string>(
                name: "Tools",
                table: "Tips",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "CommonMistakes",
                table: "Tips",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "BestTiming",
                table: "Tips",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<Guid>(
                name: "IdPlant",
                table: "Images",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "IdPlant",
                value: new Guid("a1b2c3d4-e5f6-47ae-a8b1-1234567890ab"));

            migrationBuilder.UpdateData(
                table: "Tips",
                keyColumn: "Id",
                keyValue: new Guid("a1b2c3d4-e5f6-4789-a123-456789abcdef"),
                column: "IdPlant",
                value: new Guid("a1b2c3d4-e5f6-47ae-a8b1-1234567890ab"));

            migrationBuilder.CreateIndex(
                name: "IX_Images_IdPlant",
                table: "Images",
                column: "IdPlant",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Images_Plants_IdPlant",
                table: "Images",
                column: "IdPlant",
                principalTable: "Plants",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Images_Plants_IdPlant",
                table: "Images");

            migrationBuilder.DropIndex(
                name: "IX_Images_IdPlant",
                table: "Images");

            migrationBuilder.DropColumn(
                name: "IdPlant",
                table: "Images");

            migrationBuilder.AlterColumn<string>(
                name: "Tools",
                table: "Tips",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CommonMistakes",
                table: "Tips",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BestTiming",
                table: "Tips",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Tips",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Tips",
                keyColumn: "Id",
                keyValue: new Guid("a1b2c3d4-e5f6-4789-a123-456789abcdef"),
                columns: new[] { "Description", "IdPlant" },
                values: new object[] { "This is a test tip about watering.", new Guid("22222222-2222-2222-2222-222222222222") });
        }
    }
}
