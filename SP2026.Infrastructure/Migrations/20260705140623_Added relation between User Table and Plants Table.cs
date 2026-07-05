using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SP2026.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedrelationbetweenUserTableandPlantsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Plants_IdUser",
                table: "Plants",
                column: "IdUser");

            migrationBuilder.AddForeignKey(
                name: "FK_Plants_Users_IdUser",
                table: "Plants",
                column: "IdUser",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Plants_Users_IdUser",
                table: "Plants");

            migrationBuilder.DropIndex(
                name: "IX_Plants_IdUser",
                table: "Plants");
        }
    }
}
