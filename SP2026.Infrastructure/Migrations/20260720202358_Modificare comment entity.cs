using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SP2026.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Modificarecommententity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tips_Users_UserId",
                table: "Tips");

            migrationBuilder.DropIndex(
                name: "IX_Tips_UserId",
                table: "Tips");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Tips");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "Tips",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Tips",
                keyColumn: "Id",
                keyValue: new Guid("a1b2c3d4-e5f6-4789-a123-456789abcdef"),
                column: "UserId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_Tips_UserId",
                table: "Tips",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tips_Users_UserId",
                table: "Tips",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
