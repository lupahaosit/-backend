using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookmasterServer.Migrations
{
    /// <inheritdoc />
    public partial class Migration9 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookSubject_Book_BookKey",
                table: "BookSubject");

            migrationBuilder.AlterColumn<string>(
                name: "BookKey",
                table: "BookSubject",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddForeignKey(
                name: "FK_BookSubject_Book_BookKey",
                table: "BookSubject",
                column: "BookKey",
                principalTable: "Book",
                principalColumn: "Key");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookSubject_Book_BookKey",
                table: "BookSubject");

            migrationBuilder.AlterColumn<string>(
                name: "BookKey",
                table: "BookSubject",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_BookSubject_Book_BookKey",
                table: "BookSubject",
                column: "BookKey",
                principalTable: "Book",
                principalColumn: "Key",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
