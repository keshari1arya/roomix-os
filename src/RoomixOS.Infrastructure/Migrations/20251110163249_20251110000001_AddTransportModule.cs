using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomixOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class _20251110000001_AddTransportModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "transport");

            migrationBuilder.CreateTable(
                name: "TransportRequests",
                schema: "transport",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    HotelId = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    TransportType = table.Column<int>(type: "integer", nullable: false),
                    PickupLocation = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    PickupDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DropoffLocation = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    PassengerCount = table.Column<int>(type: "integer", nullable: false),
                    SpecialRequests = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    EstimatedPrice = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    AssignedToUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    RequestedUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ConfirmedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CompletedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransportRequests", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TransportRequests_AssignedToUserId",
                schema: "transport",
                table: "TransportRequests",
                column: "AssignedToUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TransportRequests_HotelId",
                schema: "transport",
                table: "TransportRequests",
                column: "HotelId");

            migrationBuilder.CreateIndex(
                name: "IX_TransportRequests_HotelId_Status",
                schema: "transport",
                table: "TransportRequests",
                columns: new[] { "HotelId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_TransportRequests_PickupDateTime",
                schema: "transport",
                table: "TransportRequests",
                column: "PickupDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_TransportRequests_RequestedBy",
                schema: "transport",
                table: "TransportRequests",
                column: "RequestedBy");

            migrationBuilder.CreateIndex(
                name: "IX_TransportRequests_Status",
                schema: "transport",
                table: "TransportRequests",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TransportRequests",
                schema: "transport");
        }
    }
}
