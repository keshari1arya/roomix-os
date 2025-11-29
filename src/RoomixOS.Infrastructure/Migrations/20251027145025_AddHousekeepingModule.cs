using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomixOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddHousekeepingModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "housekeeping");

            migrationBuilder.CreateTable(
                name: "HousekeepingRequests",
                schema: "housekeeping",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    HotelId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoomId = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    RequestType = table.Column<int>(type: "integer", nullable: false),
                    Priority = table.Column<int>(type: "integer", nullable: false, defaultValue: 2),
                    UrgencyLevel = table.Column<int>(type: "integer", nullable: false, defaultValue: 3),
                    Status = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    RequestedUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ScheduledForUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CompletedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AssignedToUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsRecurring = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    RecurrencePattern = table.Column<string>(type: "text", nullable: true),
                    EstimatedDurationMinutes = table.Column<int>(type: "integer", nullable: false),
                    ActualDurationMinutes = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("PK_HousekeepingRequests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AmenityRequests",
                schema: "housekeeping",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    HousekeepingRequestId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoomId = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestedItems = table.Column<List<string>>(type: "jsonb", nullable: false),
                    DeliveredItems = table.Column<List<string>>(type: "jsonb", nullable: false),
                    Notes = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("PK_AmenityRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AmenityRequests_HousekeepingRequests_HousekeepingRequestId",
                        column: x => x.HousekeepingRequestId,
                        principalSchema: "housekeeping",
                        principalTable: "HousekeepingRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CleaningTasks",
                schema: "housekeeping",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    HousekeepingRequestId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoomId = table.Column<Guid>(type: "uuid", nullable: false),
                    CleaningType = table.Column<int>(type: "integer", nullable: false),
                    SpecialRequests = table.Column<List<string>>(type: "jsonb", nullable: false),
                    CleaningSuppliesUsed = table.Column<List<string>>(type: "jsonb", nullable: false),
                    QualityCheck = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    QualityCheckedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    QualityCheckedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IssuesFound = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("PK_CleaningTasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CleaningTasks_HousekeepingRequests_HousekeepingRequestId",
                        column: x => x.HousekeepingRequestId,
                        principalSchema: "housekeeping",
                        principalTable: "HousekeepingRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AmenityRequests_HousekeepingRequestId",
                schema: "housekeeping",
                table: "AmenityRequests",
                column: "HousekeepingRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_AmenityRequests_RoomId",
                schema: "housekeeping",
                table: "AmenityRequests",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_CleaningTasks_HousekeepingRequestId",
                schema: "housekeeping",
                table: "CleaningTasks",
                column: "HousekeepingRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_CleaningTasks_RoomId",
                schema: "housekeeping",
                table: "CleaningTasks",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_HousekeepingRequests_AssignedToUserId",
                schema: "housekeeping",
                table: "HousekeepingRequests",
                column: "AssignedToUserId");

            migrationBuilder.CreateIndex(
                name: "IX_HousekeepingRequests_HotelId",
                schema: "housekeeping",
                table: "HousekeepingRequests",
                column: "HotelId");

            migrationBuilder.CreateIndex(
                name: "IX_HousekeepingRequests_HotelId_Status",
                schema: "housekeeping",
                table: "HousekeepingRequests",
                columns: new[] { "HotelId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_HousekeepingRequests_RoomId",
                schema: "housekeeping",
                table: "HousekeepingRequests",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_HousekeepingRequests_Status",
                schema: "housekeeping",
                table: "HousekeepingRequests",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AmenityRequests",
                schema: "housekeeping");

            migrationBuilder.DropTable(
                name: "CleaningTasks",
                schema: "housekeeping");

            migrationBuilder.DropTable(
                name: "HousekeepingRequests",
                schema: "housekeeping");
        }
    }
}
