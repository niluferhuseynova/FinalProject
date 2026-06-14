using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Feane.Migrations
{
    /// <inheritdoc />
    public partial class mig2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageName",
                table: "DiscountedProducts");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "DiscountedProducts");

            migrationBuilder.AddColumn<int>(
                name: "DishId",
                table: "DiscountedProducts",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_DiscountedProducts_DishId",
                table: "DiscountedProducts",
                column: "DishId");

            migrationBuilder.AddForeignKey(
                name: "FK_DiscountedProducts_Dishes_DishId",
                table: "DiscountedProducts",
                column: "DishId",
                principalTable: "Dishes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DiscountedProducts_Dishes_DishId",
                table: "DiscountedProducts");

            migrationBuilder.DropIndex(
                name: "IX_DiscountedProducts_DishId",
                table: "DiscountedProducts");

            migrationBuilder.DropColumn(
                name: "DishId",
                table: "DiscountedProducts");

            migrationBuilder.AddColumn<string>(
                name: "ImageName",
                table: "DiscountedProducts",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "DiscountedProducts",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
