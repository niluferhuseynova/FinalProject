using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Feane.Migrations
{
    /// <inheritdoc />
    public partial class updatedcustomer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Customers");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Customers",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
