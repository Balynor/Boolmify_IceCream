using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Boolmify.Migrations
{
    /// <inheritdoc />
    public partial class AddStockToProductAddOn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Stock",
                table: "ProductAddOns",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Stock",
                table: "ProductAddOns");
        }
    }
}
