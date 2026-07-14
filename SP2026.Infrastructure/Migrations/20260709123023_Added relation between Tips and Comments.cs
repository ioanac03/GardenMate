using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SP2026.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedrelationbetweenTipsandComments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Images_IdPlant",
                table: "Images");

            migrationBuilder.AddColumn<Guid>(
                name: "IdTip",
                table: "Comments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.UpdateData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: new Guid("cd99c6f3-e16f-47ae-a8b1-8756568b2d68"),
                column: "IdTip",
                value: new Guid("a1b2c3d4-e5f6-4789-a123-456789abcdef"));

            migrationBuilder.CreateIndex(
                name: "IX_Tips_IdImage",
                table: "Tips",
                column: "IdImage");

            migrationBuilder.CreateIndex(
                name: "IX_Tips_IdPlant",
                table: "Tips",
                column: "IdPlant");

            migrationBuilder.CreateIndex(
                name: "IX_Images_IdPlant",
                table: "Images",
                column: "IdPlant");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_IdTip",
                table: "Comments",
                column: "IdTip");

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Tips_IdTip",
                table: "Comments",
                column: "IdTip",
                principalTable: "Tips",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tips_Images_IdImage",
                table: "Tips",
                column: "IdImage",
                principalTable: "Images",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Tips_Plants_IdPlant",
                table: "Tips",
                column: "IdPlant",
                principalTable: "Plants",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Tips_IdTip",
                table: "Comments");

            migrationBuilder.DropForeignKey(
                name: "FK_Tips_Images_IdImage",
                table: "Tips");

            migrationBuilder.DropForeignKey(
                name: "FK_Tips_Plants_IdPlant",
                table: "Tips");

            migrationBuilder.DropIndex(
                name: "IX_Tips_IdImage",
                table: "Tips");

            migrationBuilder.DropIndex(
                name: "IX_Tips_IdPlant",
                table: "Tips");

            migrationBuilder.DropIndex(
                name: "IX_Images_IdPlant",
                table: "Images");

            migrationBuilder.DropIndex(
                name: "IX_Comments_IdTip",
                table: "Comments");

            migrationBuilder.DropColumn(
                name: "IdTip",
                table: "Comments");

            migrationBuilder.CreateIndex(
                name: "IX_Images_IdPlant",
                table: "Images",
                column: "IdPlant",
                unique: true);
        }
    }
}
