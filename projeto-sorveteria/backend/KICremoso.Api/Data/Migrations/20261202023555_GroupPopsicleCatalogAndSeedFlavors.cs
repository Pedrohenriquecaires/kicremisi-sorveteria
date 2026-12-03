using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace KICremoso.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class GroupPopsicleCatalogAndSeedFlavors : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.AddColumn<bool>(
                name: "IsFilled",
                table: "Flavors",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.InsertData(
                table: "Flavors",
                columns: new[] { "Id", "CategoryId", "IsAvailable", "IsFilled", "Name", "PriceOverride" },
                values: new object[,]
                {
                    { 1, 1, true, false, "Chocolate", null },
                    { 2, 1, true, false, "Morango", null },
                    { 3, 1, true, false, "Nata", null },
                    { 4, 1, true, false, "Leite condensado", null },
                    { 5, 1, true, false, "Coco branco", null },
                    { 6, 1, true, false, "Coco queimado", null },
                    { 7, 1, true, true, "Limão suíço", null },
                    { 8, 1, true, true, "Abacaxi ao vinho", null },
                    { 9, 1, true, true, "Chiclete", null },
                    { 10, 1, true, true, "Iogurte com amora", null },
                    { 11, 1, true, true, "Mamão com cassis", null },
                    { 12, 1, true, true, "Mousse de maracujá", null },
                    { 13, 1, true, true, "Ninho trufado", null },
                    { 14, 1, true, true, "Açaí com leite condensado", null },
                    { 15, 1, true, false, "Blue ice", null },
                    { 16, 1, true, false, "Chocolate branco", null },
                    { 17, 1, true, false, "Milho verde", null },
                    { 18, 1, true, false, "Groselha", null },
                    { 19, 1, true, false, "Maracujá", null },
                    { 20, 1, true, false, "Abacaxi", null },
                    { 21, 1, true, false, "Limão", null },
                    { 22, 1, true, false, "Uva", null },
                    { 23, 1, true, false, "Tangerina", null },
                    { 24, 1, true, false, "Amendoim", null },
                    { 25, 1, true, false, "Doce de leite", null },
                    { 26, 2, true, false, "Skimo tradicional", null },
                    { 27, 2, true, false, "Skimo branco", null },
                    { 28, 2, true, false, "Skimo tentação", null },
                    { 29, 3, true, false, "Chocolate", null },
                    { 30, 3, true, false, "Morango", null },
                    { 31, 3, true, false, "Flocos", null },
                    { 32, 3, true, false, "Napolitano", null },
                    { 33, 3, true, false, "Milho", null },
                    { 34, 3, true, false, "Leite condensado", null },
                    { 35, 3, true, false, "Limão", null },
                    { 36, 3, true, false, "Laka", null },
                    { 37, 4, true, false, "Chocolate", null },
                    { 38, 4, true, false, "Morango", null },
                    { 39, 4, true, false, "Ninho trufado", null },
                    { 40, 4, true, false, "Napolitano", null },
                    { 41, 4, true, false, "Bosque Nevada", null },
                    { 42, 4, true, false, "Flocos", null },
                    { 43, 4, true, false, "Coco", null },
                    { 44, 4, true, false, "Laka", null },
                    { 45, 4, true, false, "Torta de limão", null },
                    { 46, 4, true, false, "Iogurte com amora", null },
                    { 47, 4, true, false, "Abacaxi ao vinho", null },
                    { 48, 4, true, false, "Milho verde", null }
                });

            migrationBuilder.UpdateData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Name", "Slug" },
                values: new object[] { "Picolé", "picole" });

            migrationBuilder.UpdateData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Name", "Slug", "SortOrder" },
                values: new object[] { "Skimo", "skimo", 2 });

            migrationBuilder.UpdateData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Name", "Slug", "SortOrder" },
                values: new object[] { "Copão", "copao", 3 });

            migrationBuilder.UpdateData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Name", "Slug", "SortOrder" },
                values: new object[] { "Pote 1,5L", "pote-1-5l", 4 });

            migrationBuilder.UpdateData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Name", "Slug", "SortOrder" },
                values: new object[] { "Caixa de sorvete 5L", "caixa-5l", 5 });

            migrationBuilder.UpdateData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Name", "Slug", "SortOrder" },
                values: new object[] { "Caixa de sorvete 10L", "caixa-10l", 6 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Picolé");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Skimo");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "Name",
                value: "Pote 1,5L");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Flavors",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DropColumn(
                name: "IsFilled",
                table: "Flavors");

            migrationBuilder.UpdateData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Name", "Slug" },
                values: new object[] { "Picolés tradicionais", "picoles-tradicionais" });

            migrationBuilder.UpdateData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Name", "Slug", "SortOrder" },
                values: new object[] { "Picolé Skimo", "picole-skimo", 3 });

            migrationBuilder.UpdateData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Name", "Slug", "SortOrder" },
                values: new object[] { "Copões", "copoes", 4 });

            migrationBuilder.UpdateData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Name", "Slug", "SortOrder" },
                values: new object[] { "Potes de sorvete de 1,5L", "potes-1-5l", 5 });

            migrationBuilder.UpdateData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Name", "Slug", "SortOrder" },
                values: new object[] { "Caixas de sorvete de 5L", "caixas-5l", 6 });

            migrationBuilder.UpdateData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Name", "Slug", "SortOrder" },
                values: new object[] { "Caixas de sorvete de 10L", "caixas-10l", 7 });

            migrationBuilder.InsertData(
                table: "ProductCategories",
                columns: new[] { "Id", "Name", "Slug", "SortOrder" },
                values: new object[] { 7, "Picolé recheado", "picole-recheado", 2 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Picolé tradicional");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Picolé Skimo");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "Name",
                value: "Pote de sorvete 1,5L");

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "Description", "ImageUrl", "IsAvailable", "IsPublished", "Name", "Price", "WholesaleMinimumQuantity", "WholesalePrice" },
                values: new object[] { 7, 7, null, null, true, true, "Picolé recheado", 2.50m, 10, 1.80m });
        }
    }
}
