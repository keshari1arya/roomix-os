using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomixOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class _20251111000002_AddTransportAdminFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ConfirmedAtUtc",
                schema: "transport",
                table: "TransportRequests",
                newName: "StartedAtUtc");

            migrationBuilder.RenameColumn(
                name: "AssignedToUserId",
                schema: "transport",
                table: "TransportRequests",
                newName: "AssignedToDriverId");

            migrationBuilder.RenameIndex(
                name: "IX_TransportRequests_AssignedToUserId",
                schema: "transport",
                table: "TransportRequests",
                newName: "IX_TransportRequests_AssignedToDriverId");

            migrationBuilder.AddColumn<int>(
                name: "ActualDurationMinutes",
                schema: "transport",
                table: "TransportRequests",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ActualPrice",
                schema: "transport",
                table: "TransportRequests",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AssignedAtUtc",
                schema: "transport",
                table: "TransportRequests",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DriverNotes",
                schema: "transport",
                table: "TransportRequests",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EstimatedDurationMinutes",
                schema: "transport",
                table: "TransportRequests",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "VehicleNumber",
                schema: "transport",
                table: "TransportRequests",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VehicleType",
                schema: "transport",
                table: "TransportRequests",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActualDurationMinutes",
                schema: "transport",
                table: "TransportRequests");

            migrationBuilder.DropColumn(
                name: "ActualPrice",
                schema: "transport",
                table: "TransportRequests");

            migrationBuilder.DropColumn(
                name: "AssignedAtUtc",
                schema: "transport",
                table: "TransportRequests");

            migrationBuilder.DropColumn(
                name: "DriverNotes",
                schema: "transport",
                table: "TransportRequests");

            migrationBuilder.DropColumn(
                name: "EstimatedDurationMinutes",
                schema: "transport",
                table: "TransportRequests");

            migrationBuilder.DropColumn(
                name: "VehicleNumber",
                schema: "transport",
                table: "TransportRequests");

            migrationBuilder.DropColumn(
                name: "VehicleType",
                schema: "transport",
                table: "TransportRequests");

            migrationBuilder.RenameColumn(
                name: "StartedAtUtc",
                schema: "transport",
                table: "TransportRequests",
                newName: "ConfirmedAtUtc");

            migrationBuilder.RenameColumn(
                name: "AssignedToDriverId",
                schema: "transport",
                table: "TransportRequests",
                newName: "AssignedToUserId");

            migrationBuilder.RenameIndex(
                name: "IX_TransportRequests_AssignedToDriverId",
                schema: "transport",
                table: "TransportRequests",
                newName: "IX_TransportRequests_AssignedToUserId");
        }
    }
}
