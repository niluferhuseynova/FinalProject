using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Feane.Migrations
{
    /// <inheritdoc />
    public partial class updateddish : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Dishes");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Dishes",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
