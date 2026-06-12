using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CLDV7111_POE_PART_1_EventEase.Migrations
{
    /// <inheritdoc />
    public partial class FixBookingIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Bookings_VenueId_EventId",
                table: "Bookings");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_VenueId_BookingDate",
                table: "Bookings",
                columns: new[] { "VenueId", "BookingDate" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Bookings_VenueId_BookingDate",
                table: "Bookings");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_VenueId_EventId",
                table: "Bookings",
                columns: new[] { "VenueId", "EventId" },
                unique: true);
        }
    }
}
