using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RealEstateApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Properties_CategoriesDataTable_CategoryId",
                table: "Properties");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CategoriesDataTable",
                table: "CategoriesDataTable");

            migrationBuilder.RenameTable(
                name: "CategoriesDataTable",
                newName: "Categories");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Categories",
                table: "Categories",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Properties_Categories_CategoryId",
                table: "Properties",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Properties_Categories_CategoryId",
                table: "Properties");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Categories",
                table: "Categories");

            migrationBuilder.RenameTable(
                name: "Categories",
                newName: "CategoriesDataTable");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CategoriesDataTable",
                table: "CategoriesDataTable",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Properties_CategoriesDataTable_CategoryId",
                table: "Properties",
                column: "CategoryId",
                principalTable: "CategoriesDataTable",
                principalColumn: "Id");
        }
    }
}
