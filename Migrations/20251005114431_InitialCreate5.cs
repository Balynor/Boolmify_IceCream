using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Boolmify.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CartItemAddOns_ProductAddOns_ProductAddOnId",
                table: "CartItemAddOns");

            migrationBuilder.DropForeignKey(
                name: "FK_Carts_AspNetUsers_USerId",
                table: "Carts");

            migrationBuilder.RenameColumn(
                name: "USerId",
                table: "Carts",
                newName: "UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Carts_USerId",
                table: "Carts",
                newName: "IX_Carts_UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_CartItemAddOns_ProductAddOns_ProductAddOnId",
                table: "CartItemAddOns",
                column: "ProductAddOnId",
                principalTable: "ProductAddOns",
                principalColumn: "ProductAddOnId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Carts_AspNetUsers_UserId",
                table: "Carts",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CartItemAddOns_ProductAddOns_ProductAddOnId",
                table: "CartItemAddOns");

            migrationBuilder.DropForeignKey(
                name: "FK_Carts_AspNetUsers_UserId",
                table: "Carts");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Carts",
                newName: "USerId");

            migrationBuilder.RenameIndex(
                name: "IX_Carts_UserId",
                table: "Carts",
                newName: "IX_Carts_USerId");

            migrationBuilder.AddForeignKey(
                name: "FK_CartItemAddOns_ProductAddOns_ProductAddOnId",
                table: "CartItemAddOns",
                column: "ProductAddOnId",
                principalTable: "ProductAddOns",
                principalColumn: "ProductAddOnId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Carts_AspNetUsers_USerId",
                table: "Carts",
                column: "USerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
