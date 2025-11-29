using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomixOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddHousekeepingAnalyticsFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AssignedAtUtc",
                schema: "housekeeping",
                table: "HousekeepingRequests",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AssignedByUserId",
                schema: "housekeeping",
                table: "HousekeepingRequests",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EscalatedAtUtc",
                schema: "housekeeping",
                table: "HousekeepingRequests",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FeedbackComments",
                schema: "housekeeping",
                table: "HousekeepingRequests",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "InProgressAtUtc",
                schema: "housekeeping",
                table: "HousekeepingRequests",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsStuckInAssigned",
                schema: "housekeeping",
                table: "HousekeepingRequests",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStuckInPending",
                schema: "housekeeping",
                table: "HousekeepingRequests",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStuckInProgress",
                schema: "housekeeping",
                table: "HousekeepingRequests",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastStatusChangeUtc",
                schema: "housekeeping",
                table: "HousekeepingRequests",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RatedAtUtc",
                schema: "housekeeping",
                table: "HousekeepingRequests",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RatedByUserId",
                schema: "housekeeping",
                table: "HousekeepingRequests",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Rating",
                schema: "housekeeping",
                table: "HousekeepingRequests",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "StatusChangedByUserId",
                schema: "housekeeping",
                table: "HousekeepingRequests",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TimeToAssignMinutes",
                schema: "housekeeping",
                table: "HousekeepingRequests",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TimeToCompleteMinutes",
                schema: "housekeeping",
                table: "HousekeepingRequests",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TimeToStartMinutes",
                schema: "housekeeping",
                table: "HousekeepingRequests",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TotalCycleTimeMinutes",
                schema: "housekeeping",
                table: "HousekeepingRequests",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "HousekeepingRequestStatusLogs",
                schema: "housekeeping",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    HousekeepingRequestId = table.Column<Guid>(type: "uuid", nullable: false),
                    PreviousStatus = table.Column<int>(type: "integer", nullable: true),
                    NewStatus = table.Column<int>(type: "integer", nullable: false),
                    ChangedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ChangedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    DurationInPreviousStatusMinutes = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("PK_HousekeepingRequestStatusLogs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HousekeepingRequests_LastStatusChange",
                schema: "housekeeping",
                table: "HousekeepingRequests",
                columns: new[] { "TenantId", "HotelId", "LastStatusChangeUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_HousekeepingRequests_Rating",
                schema: "housekeeping",
                table: "HousekeepingRequests",
                columns: new[] { "TenantId", "HotelId", "Rating" },
                filter: "\"Rating\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_HousekeepingRequests_Status_StuckAssigned",
                schema: "housekeeping",
                table: "HousekeepingRequests",
                columns: new[] { "TenantId", "Status", "IsStuckInAssigned" },
                filter: "\"IsStuckInAssigned\" = true");

            migrationBuilder.CreateIndex(
                name: "IX_HousekeepingRequests_Status_StuckPending",
                schema: "housekeeping",
                table: "HousekeepingRequests",
                columns: new[] { "TenantId", "Status", "IsStuckInPending" },
                filter: "\"IsStuckInPending\" = true");

            migrationBuilder.CreateIndex(
                name: "IX_HousekeepingRequests_Status_StuckProgress",
                schema: "housekeeping",
                table: "HousekeepingRequests",
                columns: new[] { "TenantId", "Status", "IsStuckInProgress" },
                filter: "\"IsStuckInProgress\" = true");

            migrationBuilder.CreateIndex(
                name: "IX_StatusLog_RequestId",
                schema: "housekeeping",
                table: "HousekeepingRequestStatusLogs",
                column: "HousekeepingRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_StatusLog_Status_ChangedAt",
                schema: "housekeeping",
                table: "HousekeepingRequestStatusLogs",
                columns: new[] { "NewStatus", "ChangedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_StatusLog_TenantId_ChangedAt",
                schema: "housekeeping",
                table: "HousekeepingRequestStatusLogs",
                columns: new[] { "TenantId", "ChangedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_StatusLog_TenantId_RequestId_ChangedAt",
                schema: "housekeeping",
                table: "HousekeepingRequestStatusLogs",
                columns: new[] { "TenantId", "HousekeepingRequestId", "ChangedAtUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HousekeepingRequestStatusLogs",
                schema: "housekeeping");

            migrationBuilder.DropIndex(
                name: "IX_HousekeepingRequests_LastStatusChange",
                schema: "housekeeping",
                table: "HousekeepingRequests");

            migrationBuilder.DropIndex(
                name: "IX_HousekeepingRequests_Rating",
                schema: "housekeeping",
                table: "HousekeepingRequests");

            migrationBuilder.DropIndex(
                name: "IX_HousekeepingRequests_Status_StuckAssigned",
                schema: "housekeeping",
                table: "HousekeepingRequests");

            migrationBuilder.DropIndex(
                name: "IX_HousekeepingRequests_Status_StuckPending",
                schema: "housekeeping",
                table: "HousekeepingRequests");

            migrationBuilder.DropIndex(
                name: "IX_HousekeepingRequests_Status_StuckProgress",
                schema: "housekeeping",
                table: "HousekeepingRequests");

            migrationBuilder.DropColumn(
                name: "AssignedAtUtc",
                schema: "housekeeping",
                table: "HousekeepingRequests");

            migrationBuilder.DropColumn(
                name: "AssignedByUserId",
                schema: "housekeeping",
                table: "HousekeepingRequests");

            migrationBuilder.DropColumn(
                name: "EscalatedAtUtc",
                schema: "housekeeping",
                table: "HousekeepingRequests");

            migrationBuilder.DropColumn(
                name: "FeedbackComments",
                schema: "housekeeping",
                table: "HousekeepingRequests");

            migrationBuilder.DropColumn(
                name: "InProgressAtUtc",
                schema: "housekeeping",
                table: "HousekeepingRequests");

            migrationBuilder.DropColumn(
                name: "IsStuckInAssigned",
                schema: "housekeeping",
                table: "HousekeepingRequests");

            migrationBuilder.DropColumn(
                name: "IsStuckInPending",
                schema: "housekeeping",
                table: "HousekeepingRequests");

            migrationBuilder.DropColumn(
                name: "IsStuckInProgress",
                schema: "housekeeping",
                table: "HousekeepingRequests");

            migrationBuilder.DropColumn(
                name: "LastStatusChangeUtc",
                schema: "housekeeping",
                table: "HousekeepingRequests");

            migrationBuilder.DropColumn(
                name: "RatedAtUtc",
                schema: "housekeeping",
                table: "HousekeepingRequests");

            migrationBuilder.DropColumn(
                name: "RatedByUserId",
                schema: "housekeeping",
                table: "HousekeepingRequests");

            migrationBuilder.DropColumn(
                name: "Rating",
                schema: "housekeeping",
                table: "HousekeepingRequests");

            migrationBuilder.DropColumn(
                name: "StatusChangedByUserId",
                schema: "housekeeping",
                table: "HousekeepingRequests");

            migrationBuilder.DropColumn(
                name: "TimeToAssignMinutes",
                schema: "housekeeping",
                table: "HousekeepingRequests");

            migrationBuilder.DropColumn(
                name: "TimeToCompleteMinutes",
                schema: "housekeeping",
                table: "HousekeepingRequests");

            migrationBuilder.DropColumn(
                name: "TimeToStartMinutes",
                schema: "housekeeping",
                table: "HousekeepingRequests");

            migrationBuilder.DropColumn(
                name: "TotalCycleTimeMinutes",
                schema: "housekeeping",
                table: "HousekeepingRequests");
        }
    }
}
