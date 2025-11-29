using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomixOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSpaInstantBookingFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GuestEmail",
                schema: "spa",
                table: "SpaAppointments",
                type: "character varying(320)",
                maxLength: 320,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GuestName",
                schema: "spa",
                table: "SpaAppointments",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GuestPhone",
                schema: "spa",
                table: "SpaAppointments",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsWalkIn",
                schema: "spa",
                table: "SpaAppointments",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "RoomId",
                schema: "spa",
                table: "SpaAppointments",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RoomNumber",
                schema: "spa",
                table: "SpaAppointments",
                type: "character varying(25)",
                maxLength: 25,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "HotelId",
                schema: "notifications",
                table: "Notifications",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MetadataJson",
                schema: "notifications",
                table: "Notifications",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RecipientRole",
                schema: "notifications",
                table: "Notifications",
                type: "character varying(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RecipientUserId",
                schema: "notifications",
                table: "Notifications",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SpaAppointments_TenantId_RoomId_StartUtc",
                schema: "spa",
                table: "SpaAppointments",
                columns: new[] { "TenantId", "RoomId", "StartUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_TenantId_HotelId_IsRead",
                schema: "notifications",
                table: "Notifications",
                columns: new[] { "TenantId", "HotelId", "IsRead" });

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_TenantId_RecipientUserId_IsRead",
                schema: "notifications",
                table: "Notifications",
                columns: new[] { "TenantId", "RecipientUserId", "IsRead" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SpaAppointments_TenantId_RoomId_StartUtc",
                schema: "spa",
                table: "SpaAppointments");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_TenantId_HotelId_IsRead",
                schema: "notifications",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_TenantId_RecipientUserId_IsRead",
                schema: "notifications",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "GuestEmail",
                schema: "spa",
                table: "SpaAppointments");

            migrationBuilder.DropColumn(
                name: "GuestName",
                schema: "spa",
                table: "SpaAppointments");

            migrationBuilder.DropColumn(
                name: "GuestPhone",
                schema: "spa",
                table: "SpaAppointments");

            migrationBuilder.DropColumn(
                name: "IsWalkIn",
                schema: "spa",
                table: "SpaAppointments");

            migrationBuilder.DropColumn(
                name: "RoomId",
                schema: "spa",
                table: "SpaAppointments");

            migrationBuilder.DropColumn(
                name: "RoomNumber",
                schema: "spa",
                table: "SpaAppointments");

            migrationBuilder.DropColumn(
                name: "HotelId",
                schema: "notifications",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "MetadataJson",
                schema: "notifications",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "RecipientRole",
                schema: "notifications",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "RecipientUserId",
                schema: "notifications",
                table: "Notifications");
        }
    }
}
