using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookmasterServer.Migrations
{
    /// <inheritdoc />
    public partial class Migration7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BookAuthor",
                columns: table => new
                {
                    BookKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AuthorKey = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookAuthor", x => new { x.BookKey, x.AuthorKey });
                    table.ForeignKey(
                        name: "FK_BookAuthor_Author_AuthorKey",
                        column: x => x.AuthorKey,
                        principalTable: "Author",
                        principalColumn: "Key",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BookAuthor_Book_BookKey",
                        column: x => x.BookKey,
                        principalTable: "Book",
                        principalColumn: "Key",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BookAuthor_AuthorKey",
                table: "BookAuthor",
                column: "AuthorKey");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BookAuthor");
        }
    }
}
