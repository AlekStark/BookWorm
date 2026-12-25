using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookWormWeb.Migrations
{
    /// <inheritdoc />
    public partial class AddBookDetailsFormat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SelectedFormats",
                table: "Books");

            migrationBuilder.AddColumn<int>(
                name: "Format",
                table: "Books",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Format",
                table: "Books");

            migrationBuilder.AddColumn<int[]>(
                name: "SelectedFormats",
                table: "Books",
                type: "integer[]",
                nullable: false,
                defaultValue: new int[0]);
        }
    }
}
