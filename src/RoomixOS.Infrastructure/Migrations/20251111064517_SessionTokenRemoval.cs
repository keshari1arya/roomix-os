using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomixOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SessionTokenRemoval : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_GuestSessions_SessionToken",
                schema: "guestexperience",
                table: "GuestSessions");

            migrationBuilder.DropColumn(
                name: "SessionToken",
                schema: "guestexperience",
                table: "PinResetLogs");

            migrationBuilder.DropColumn(
                name: "SessionToken",
                schema: "guestexperience",
                table: "GuestSessions");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SessionToken",
                schema: "guestexperience",
                table: "PinResetLogs",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SessionToken",
                schema: "guestexperience",
                table: "GuestSessions",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_GuestSessions_SessionToken",
                schema: "guestexperience",
                table: "GuestSessions",
                column: "SessionToken",
                unique: true);
        }
    }
}
