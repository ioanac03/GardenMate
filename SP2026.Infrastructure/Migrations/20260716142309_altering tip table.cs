using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SP2026.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class alteringtiptable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "IdUser",
                table: "Tips",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Tips",
                keyColumn: "Id",
                keyValue: new Guid("a1b2c3d4-e5f6-4789-a123-456789abcdef"),
                column: "IdUser",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_Tips_IdUser",
                table: "Tips",
                column: "IdUser");

            migrationBuilder.AddForeignKey(
                name: "FK_Tips_Users_IdUser",
                table: "Tips",
                column: "IdUser",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tips_Users_IdUser",
                table: "Tips");

            migrationBuilder.DropIndex(
                name: "IX_Tips_IdUser",
                table: "Tips");

            migrationBuilder.DropColumn(
                name: "IdUser",
                table: "Tips");
        }
    }
}
