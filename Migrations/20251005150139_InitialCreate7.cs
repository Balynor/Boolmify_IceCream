using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Boolmify.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeviceId",
                table: "OtpTokens");

            migrationBuilder.DropColumn(
                name: "Purpose",
                table: "OtpTokens");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DeviceId",
                table: "OtpTokens",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Purpose",
                table: "OtpTokens",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
