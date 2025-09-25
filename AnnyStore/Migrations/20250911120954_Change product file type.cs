using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AnnyStore.Migrations
{
    /// <inheritdoc />
    public partial class Changeproductfiletype : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            // Remove a coluna antiga (string)
            migrationBuilder.DropColumn(
                name: "File",
                table: "Products");

            // Cria de novo como varbinary(max)
            migrationBuilder.AddColumn<byte[]>(
                name: "File",
                table: "Products",
                type: "varbinary(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "File",
                table: "Products");

            migrationBuilder.AddColumn<string>(
                name: "File",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
