using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookWormWeb.Migrations
{
    /// <inheritdoc />
    public partial class RemoveAvatarUrlLengthLimit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "AvatarUrl",
                table: "AspNetUsers",
                type: "text",
                nullable: true);

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
