using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Unova.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameBookInventoryToInventory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetBookInventories_AspNetBooks_BookID",
                table: "AspNetBookInventories");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetBookInventories_AspNetUsers_UserID",
                table: "AspNetBookInventories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetBookInventories",
                table: "AspNetBookInventories");

            migrationBuilder.RenameTable(
                name: "AspNetBookInventories",
                newName: "AspNetInventories");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetBookInventories_BookID",
                table: "AspNetInventories",
                newName: "IX_AspNetInventories_BookID");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetBookInventories_UserID",
                table: "AspNetInventories",
                newName: "IX_AspNetInventories_UserID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetInventories",
                table: "AspNetInventories",
                column: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetInventories_AspNetBooks_BookID",
                table: "AspNetInventories",
                column: "BookID",
                principalTable: "AspNetBooks",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetInventories_AspNetUsers_UserID",
                table: "AspNetInventories",
                column: "UserID",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetInventories_AspNetBooks_BookID",
                table: "AspNetInventories");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetInventories_AspNetUsers_UserID",
                table: "AspNetInventories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetInventories",
                table: "AspNetInventories");

            migrationBuilder.RenameTable(
                name: "AspNetInventories",
                newName: "AspNetBookInventories");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetInventories_BookID",
                table: "AspNetBookInventories",
                newName: "IX_AspNetBookInventories_BookID");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetInventories_UserID",
                table: "AspNetBookInventories",
                newName: "IX_AspNetBookInventories_UserID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetBookInventories",
                table: "AspNetBookInventories",
                column: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetBookInventories_AspNetBooks_BookID",
                table: "AspNetBookInventories",
                column: "BookID",
                principalTable: "AspNetBooks",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetBookInventories_AspNetUsers_UserID",
                table: "AspNetBookInventories",
                column: "UserID",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
