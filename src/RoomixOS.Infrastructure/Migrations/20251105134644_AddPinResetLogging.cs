using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomixOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPinResetLogging : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PinResetLogs",
                schema: "guestexperience",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    HotelId = table.Column<Guid>(type: "uuid", nullable: false),
                    GuestId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoomNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ResetType = table.Column<int>(type: "integer", nullable: false),
                    ResetBy = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ResetByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    SessionToken = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsTemporaryPin = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    ResetAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    IpAddress = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    UserAgent = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    DeviceType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Success = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    ErrorMessage = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Metadata = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PinResetLogs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PinResetLogs_ResetAt",
                schema: "guestexperience",
                table: "PinResetLogs",
                column: "ResetAt");

            migrationBuilder.CreateIndex(
                name: "IX_PinResetLogs_ResetByUserId",
                schema: "guestexperience",
                table: "PinResetLogs",
                column: "ResetByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PinResetLogs_ResetType",
                schema: "guestexperience",
                table: "PinResetLogs",
                column: "ResetType");

            migrationBuilder.CreateIndex(
                name: "IX_PinResetLogs_Tenant_Hotel_Guest_ResetAt",
                schema: "guestexperience",
                table: "PinResetLogs",
                columns: new[] { "TenantId", "HotelId", "GuestId", "ResetAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PinResetLogs",
                schema: "guestexperience");
        }
    }
}
