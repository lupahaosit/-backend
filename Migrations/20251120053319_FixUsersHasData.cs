using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookmasterServer.Migrations
{
    /// <inheritdoc />
    public partial class FixUsersHasData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "User",
                keyColumn: "UserId",
                keyValue: new Guid("647fbf61-2f02-40f9-8552-a60b57b6ec48"));

            migrationBuilder.InsertData(
                table: "User",
                columns: new[] { "UserId", "Email", "PasswordHash", "Username" },
                values: new object[] { new Guid("a1b2c3d4-e5f6-7890-1234-567890abcdef"), "admin@bk.ru", "Ilv+ynQO4AC+yU5Jo046Wz7QbhPdRGLnWfTXnH0voMg=", "admin" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "User",
                keyColumn: "UserId",
                keyValue: new Guid("a1b2c3d4-e5f6-7890-1234-567890abcdef"));

            migrationBuilder.InsertData(
                table: "User",
                columns: new[] { "UserId", "Email", "PasswordHash", "Username" },
                values: new object[] { new Guid("647fbf61-2f02-40f9-8552-a60b57b6ec48"), "admin@bk.ru", "Ilv+ynQO4AC+yU5Jo046Wz7QbhPdRGLnWfTXnH0voMg=", "admin" });
        }
    }
}
