using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KICremoso.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class CorrectPotFlavorName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 40,
                column: "Name",
                value: "Napolitado");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 40,
                column: "Name",
                value: "Napolitano");
        }
    }
}
