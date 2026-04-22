using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SupermarketManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddProductUnitConversion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ConversionRatio",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsVisibleOnline",
                table: "Products",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "LargeUnit",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SmallUnit",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ConversionRatio",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "IsVisibleOnline",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "LargeUnit",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "SmallUnit",
                table: "Products");
        }
    }
}
