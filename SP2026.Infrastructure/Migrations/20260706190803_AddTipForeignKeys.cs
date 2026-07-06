using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SP2026.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTipForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.AddForeignKey(
                name: "FK_Tips_Images_IdImage",
                table: "Tips",
                column: "IdImage",
                principalTable: "Images",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Tips_Plants_IdPlant",
                table: "Tips",
                column: "IdPlant",
                principalTable: "Plants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Tips_Users_IdUser",
                table: "Tips",
                column: "IdUser",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tips_Images_IdImage",
                table: "Tips");

            migrationBuilder.DropForeignKey(
                name: "FK_Tips_Plants_IdPlant",
                table: "Tips");

            migrationBuilder.DropForeignKey(
                name: "FK_Tips_Users_IdUser",
                table: "Tips");

            migrationBuilder.DropIndex(
                name: "IX_Tips_IdImage",
                table: "Tips");

            migrationBuilder.DropIndex(
                name: "IX_Tips_IdPlant",
                table: "Tips");

            migrationBuilder.DropIndex(
                name: "IX_Tips_IdUser",
                table: "Tips");
        }
    }
}
