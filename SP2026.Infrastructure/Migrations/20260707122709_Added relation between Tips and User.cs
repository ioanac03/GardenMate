using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SP2026.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedrelationbetweenTipsandUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Tips_IdUser",
                table: "Tips",
                column: "IdUser");

            migrationBuilder.AddForeignKey(
                name: "FK_Tips_Users_IdUser",
                table: "Tips",
                column: "IdUser",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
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
        }
    }
}
