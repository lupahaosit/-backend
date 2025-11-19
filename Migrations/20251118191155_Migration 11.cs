using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookmasterServer.Migrations
{
    /// <inheritdoc />
    public partial class Migration11 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CoverFile",
                table: "BookCover");

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "BookCover",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileName",
                table: "BookCover");

            migrationBuilder.AddColumn<int>(
                name: "CoverFile",
                table: "BookCover",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
