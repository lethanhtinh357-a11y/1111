using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SupermarketManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerAuth : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Username",
                table: "Customers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PasswordHash",
                table: "Customers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "Username",     table: "Customers");
            migrationBuilder.DropColumn(name: "PasswordHash", table: "Customers");
        }
    }
}
