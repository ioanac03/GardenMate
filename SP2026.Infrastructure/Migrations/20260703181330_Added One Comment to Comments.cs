using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SP2026.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedOneCommenttoComments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Comments",
                columns: new[] { "Id", "Date", "Description" },
                values: new object[] { new Guid("cd99c6f3-e16f-47ae-a8b1-8756568b2d68"), new DateOnly(2026, 7, 3), "This is a test comment." });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: new Guid("cd99c6f3-e16f-47ae-a8b1-8756568b2d68"));
        }
    }
}
