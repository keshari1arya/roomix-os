using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomixOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSpaBookingSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "DefaultMaxTherapists",
                schema: "spa",
                table: "SpaSettings",
                type: "integer",
                nullable: false,
                defaultValue: 4,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<int>(
                name: "BookingLeadTimeHours",
                schema: "spa",
                table: "SpaSettings",
                type: "integer",
                nullable: false,
                defaultValue: 2);

            migrationBuilder.AddColumn<int>(
                name: "CancellationWindowHours",
                schema: "spa",
                table: "SpaSettings",
                type: "integer",
                nullable: false,
                defaultValue: 24);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BookingLeadTimeHours",
                schema: "spa",
                table: "SpaSettings");

            migrationBuilder.DropColumn(
                name: "CancellationWindowHours",
                schema: "spa",
                table: "SpaSettings");

            migrationBuilder.AlterColumn<int>(
                name: "DefaultMaxTherapists",
                schema: "spa",
                table: "SpaSettings",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValue: 4);
        }
    }
}
