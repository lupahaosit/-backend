using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookmasterServer.Migrations
{
    /// <inheritdoc />
    public partial class MigrationNewRequirements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "User",
                keyColumn: "UserId",
                keyValue: new Guid("2fd2736b-6d26-4924-acf6-77bbeece7500"));

            migrationBuilder.CreateTable(
                name: "Exhibition",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Exhibition", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BookExhibition",
                columns: table => new
                {
                    BooksId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ExhibitionsId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookExhibition", x => new { x.BooksId, x.ExhibitionsId });
                    table.ForeignKey(
                        name: "FK_BookExhibition_Book_BooksId",
                        column: x => x.BooksId,
                        principalTable: "Book",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BookExhibition_Exhibition_ExhibitionsId",
                        column: x => x.ExhibitionsId,
                        principalTable: "Exhibition",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "User",
                columns: new[] { "UserId", "Email", "PasswordHash", "Username" },
                values: new object[] { new Guid("674b6f8e-9ac2-46af-9d40-c785088bf687"), "admin@bk.ru", "JAvlGPq9JyTdtvBO6x2llnRI1+gxwIyPqCKAn3THIKk=", "admin" });

            migrationBuilder.CreateIndex(
                name: "IX_BookExhibition_ExhibitionsId",
                table: "BookExhibition",
                column: "ExhibitionsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BookExhibition");

            migrationBuilder.DropTable(
                name: "Exhibition");

            migrationBuilder.DeleteData(
                table: "User",
                keyColumn: "UserId",
                keyValue: new Guid("674b6f8e-9ac2-46af-9d40-c785088bf687"));

            migrationBuilder.InsertData(
                table: "User",
                columns: new[] { "UserId", "Email", "PasswordHash", "Username" },
                values: new object[] { new Guid("2fd2736b-6d26-4924-acf6-77bbeece7500"), "admin@bk.ru", "JAvlGPq9JyTdtvBO6x2llnRI1+gxwIyPqCKAn3THIKk=", "admin" });
        }
    }
}
