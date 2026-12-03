using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KICremoso.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateUnitHoursAndFilledWholesale : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "WholesaleMinimumQuantity", "WholesalePrice" },
                values: new object[] { 10, 1.80m });

            migrationBuilder.UpdateData(
                table: "StoreUnits",
                keyColumn: "Id",
                keyValue: 1,
                column: "BusinessHours",
                value: "Das 8h às 17h, segunda a sábado");

            migrationBuilder.UpdateData(
                table: "StoreUnits",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Address", "BusinessHours" },
                values: new object[] { "Vila Rita, Itatiba - SP, 13253-140 - Sorveteria KI Cremoso", "Das 8h às 17h, segunda a domingo" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "WholesaleMinimumQuantity", "WholesalePrice" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "StoreUnits",
                keyColumn: "Id",
                keyValue: 1,
                column: "BusinessHours",
                value: null);

            migrationBuilder.UpdateData(
                table: "StoreUnits",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Address", "BusinessHours" },
                values: new object[] { "Vila Rita, Itatiba - SP, 13253-140", null });
        }
    }
}
