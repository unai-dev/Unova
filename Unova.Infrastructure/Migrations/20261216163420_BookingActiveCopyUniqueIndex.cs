using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Unova.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class BookingActiveCopyUniqueIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AspNetBookings_CopyID",
                table: "AspNetBookings");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetBookings_CopyID",
                table: "AspNetBookings",
                column: "CopyID",
                unique: true,
                filter: "[Status] = 2");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AspNetBookings_CopyID",
                table: "AspNetBookings");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetBookings_CopyID",
                table: "AspNetBookings",
                column: "CopyID");
        }
    }
}
