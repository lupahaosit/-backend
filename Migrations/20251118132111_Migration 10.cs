using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookmasterServer.Migrations
{
    /// <inheritdoc />
    public partial class Migration10 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookSubject_Book_BookKey",
                table: "BookSubject");

            migrationBuilder.DropIndex(
                name: "IX_BookSubject_BookKey",
                table: "BookSubject");

            migrationBuilder.DropColumn(
                name: "BookKey",
                table: "BookSubject");

            migrationBuilder.CreateTable(
                name: "BookBookSubject",
                columns: table => new
                {
                    BookSubjectsId = table.Column<long>(type: "bigint", nullable: false),
                    BooksKey = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookBookSubject", x => new { x.BookSubjectsId, x.BooksKey });
                    table.ForeignKey(
                        name: "FK_BookBookSubject_BookSubject_BookSubjectsId",
                        column: x => x.BookSubjectsId,
                        principalTable: "BookSubject",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BookBookSubject_Book_BooksKey",
                        column: x => x.BooksKey,
                        principalTable: "Book",
                        principalColumn: "Key",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BookBookSubject_BooksKey",
                table: "BookBookSubject",
                column: "BooksKey");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BookBookSubject");

            migrationBuilder.AddColumn<string>(
                name: "BookKey",
                table: "BookSubject",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BookSubject_BookKey",
                table: "BookSubject",
                column: "BookKey");

            migrationBuilder.AddForeignKey(
                name: "FK_BookSubject_Book_BookKey",
                table: "BookSubject",
                column: "BookKey",
                principalTable: "Book",
                principalColumn: "Key");
        }
    }
}
