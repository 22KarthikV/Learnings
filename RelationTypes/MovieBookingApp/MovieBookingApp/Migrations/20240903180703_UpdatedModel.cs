using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovieBookingApp.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "BookingId",
                keyValue: 1L,
                column: "BookingDate",
                value: new DateTime(2024, 9, 3, 23, 37, 3, 397, DateTimeKind.Local).AddTicks(6602));

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "BookingId",
                keyValue: 2L,
                column: "BookingDate",
                value: new DateTime(2024, 9, 3, 23, 37, 3, 397, DateTimeKind.Local).AddTicks(6605));

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "BookingId",
                keyValue: 3L,
                column: "BookingDate",
                value: new DateTime(2024, 9, 3, 23, 37, 3, 397, DateTimeKind.Local).AddTicks(6606));

            migrationBuilder.UpdateData(
                table: "Shows",
                keyColumn: "ShowId",
                keyValue: 1,
                column: "ShowTime",
                value: new DateTime(2024, 9, 4, 23, 37, 3, 397, DateTimeKind.Local).AddTicks(6544));

            migrationBuilder.UpdateData(
                table: "Shows",
                keyColumn: "ShowId",
                keyValue: 2,
                column: "ShowTime",
                value: new DateTime(2024, 9, 4, 23, 37, 3, 397, DateTimeKind.Local).AddTicks(6563));

            migrationBuilder.UpdateData(
                table: "Shows",
                keyColumn: "ShowId",
                keyValue: 3,
                column: "ShowTime",
                value: new DateTime(2024, 9, 5, 23, 37, 3, 397, DateTimeKind.Local).AddTicks(6564));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "BookingId",
                keyValue: 1L,
                column: "BookingDate",
                value: new DateTime(2024, 9, 3, 23, 34, 4, 840, DateTimeKind.Local).AddTicks(3815));

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "BookingId",
                keyValue: 2L,
                column: "BookingDate",
                value: new DateTime(2024, 9, 3, 23, 34, 4, 840, DateTimeKind.Local).AddTicks(3818));

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "BookingId",
                keyValue: 3L,
                column: "BookingDate",
                value: new DateTime(2024, 9, 3, 23, 34, 4, 840, DateTimeKind.Local).AddTicks(3819));

            migrationBuilder.UpdateData(
                table: "Shows",
                keyColumn: "ShowId",
                keyValue: 1,
                column: "ShowTime",
                value: new DateTime(2024, 9, 4, 23, 34, 4, 840, DateTimeKind.Local).AddTicks(3736));

            migrationBuilder.UpdateData(
                table: "Shows",
                keyColumn: "ShowId",
                keyValue: 2,
                column: "ShowTime",
                value: new DateTime(2024, 9, 4, 23, 34, 4, 840, DateTimeKind.Local).AddTicks(3762));

            migrationBuilder.UpdateData(
                table: "Shows",
                keyColumn: "ShowId",
                keyValue: 3,
                column: "ShowTime",
                value: new DateTime(2024, 9, 5, 23, 34, 4, 840, DateTimeKind.Local).AddTicks(3764));
        }
    }
}
