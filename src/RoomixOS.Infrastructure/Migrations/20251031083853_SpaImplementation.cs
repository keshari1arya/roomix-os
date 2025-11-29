using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomixOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SpaImplementation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SpaAppointments_TreatmentRooms_RoomId",
                schema: "spa",
                table: "SpaAppointments");

            migrationBuilder.DropTable(
                name: "TreatmentRooms",
                schema: "spa");

            migrationBuilder.DropIndex(
                name: "IX_SpaAppointments_RoomId",
                schema: "spa",
                table: "SpaAppointments");

            migrationBuilder.DropIndex(
                name: "IX_SpaAppointments_TenantId_RoomId_StartUtc",
                schema: "spa",
                table: "SpaAppointments");

            migrationBuilder.RenameColumn(
                name: "RoomId",
                schema: "spa",
                table: "SpaAppointments",
                newName: "AssignedBy");

            migrationBuilder.AddColumn<bool>(
                name: "IsRemote",
                schema: "spa",
                table: "Therapists",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ImageAssetIds",
                schema: "spa",
                table: "SpaTreatments",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PrimaryImageAssetId",
                schema: "spa",
                table: "SpaTreatments",
                type: "uuid",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "TherapistId",
                schema: "spa",
                table: "SpaAppointments",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<DateTime>(
                name: "AssignedAt",
                schema: "spa",
                table: "SpaAppointments",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RatedAt",
                schema: "spa",
                table: "SpaAppointments",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Rating",
                schema: "spa",
                table: "SpaAppointments",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Review",
                schema: "spa",
                table: "SpaAppointments",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SpaAppointmentAssignments",
                schema: "spa",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AppointmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    TherapistId = table.Column<Guid>(type: "uuid", nullable: false),
                    AssignedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UnassignedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "Active"),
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
                    table.PrimaryKey("PK_SpaAppointmentAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SpaAppointmentAssignments_SpaAppointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalSchema: "spa",
                        principalTable: "SpaAppointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SpaAppointmentAssignments_Therapists_TherapistId",
                        column: x => x.TherapistId,
                        principalSchema: "spa",
                        principalTable: "Therapists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SpaDayCapacities",
                schema: "spa",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    HotelId = table.Column<Guid>(type: "uuid", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    MaxTherapists = table.Column<int>(type: "integer", nullable: false),
                    IsClosed = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_SpaDayCapacities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SpaSettings",
                schema: "spa",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    HotelId = table.Column<Guid>(type: "uuid", nullable: false),
                    DefaultMaxTherapists = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_SpaSettings", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Therapists_TenantId_UserId_IsActive",
                schema: "spa",
                table: "Therapists",
                columns: new[] { "TenantId", "UserId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_SpaTreatments_TenantId_HotelId_IsActive",
                schema: "spa",
                table: "SpaTreatments",
                columns: new[] { "TenantId", "HotelId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_SpaAppointments_TenantId_HotelId_StartUtc_Status",
                schema: "spa",
                table: "SpaAppointments",
                columns: new[] { "TenantId", "HotelId", "StartUtc", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_SpaAppointments_TenantId_Status_StartUtc",
                schema: "spa",
                table: "SpaAppointments",
                columns: new[] { "TenantId", "Status", "StartUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_SpaAppointmentAssignments_AppointmentId",
                schema: "spa",
                table: "SpaAppointmentAssignments",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_SpaAppointmentAssignments_TenantId",
                schema: "spa",
                table: "SpaAppointmentAssignments",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_SpaAppointmentAssignments_TenantId_AppointmentId",
                schema: "spa",
                table: "SpaAppointmentAssignments",
                columns: new[] { "TenantId", "AppointmentId" });

            migrationBuilder.CreateIndex(
                name: "IX_SpaAppointmentAssignments_TenantId_AppointmentId_TherapistId",
                schema: "spa",
                table: "SpaAppointmentAssignments",
                columns: new[] { "TenantId", "AppointmentId", "TherapistId" });

            migrationBuilder.CreateIndex(
                name: "IX_SpaAppointmentAssignments_TenantId_TherapistId",
                schema: "spa",
                table: "SpaAppointmentAssignments",
                columns: new[] { "TenantId", "TherapistId" });

            migrationBuilder.CreateIndex(
                name: "IX_SpaAppointmentAssignments_TherapistId",
                schema: "spa",
                table: "SpaAppointmentAssignments",
                column: "TherapistId");

            migrationBuilder.CreateIndex(
                name: "IX_SpaDayCapacities_TenantId_HotelId_Date",
                schema: "spa",
                table: "SpaDayCapacities",
                columns: new[] { "TenantId", "HotelId", "Date" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SpaSettings_TenantId_HotelId",
                schema: "spa",
                table: "SpaSettings",
                columns: new[] { "TenantId", "HotelId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SpaAppointmentAssignments",
                schema: "spa");

            migrationBuilder.DropTable(
                name: "SpaDayCapacities",
                schema: "spa");

            migrationBuilder.DropTable(
                name: "SpaSettings",
                schema: "spa");

            migrationBuilder.DropIndex(
                name: "IX_Therapists_TenantId_UserId_IsActive",
                schema: "spa",
                table: "Therapists");

            migrationBuilder.DropIndex(
                name: "IX_SpaTreatments_TenantId_HotelId_IsActive",
                schema: "spa",
                table: "SpaTreatments");

            migrationBuilder.DropIndex(
                name: "IX_SpaAppointments_TenantId_HotelId_StartUtc_Status",
                schema: "spa",
                table: "SpaAppointments");

            migrationBuilder.DropIndex(
                name: "IX_SpaAppointments_TenantId_Status_StartUtc",
                schema: "spa",
                table: "SpaAppointments");

            migrationBuilder.DropColumn(
                name: "IsRemote",
                schema: "spa",
                table: "Therapists");

            migrationBuilder.DropColumn(
                name: "ImageAssetIds",
                schema: "spa",
                table: "SpaTreatments");

            migrationBuilder.DropColumn(
                name: "PrimaryImageAssetId",
                schema: "spa",
                table: "SpaTreatments");

            migrationBuilder.DropColumn(
                name: "AssignedAt",
                schema: "spa",
                table: "SpaAppointments");

            migrationBuilder.DropColumn(
                name: "RatedAt",
                schema: "spa",
                table: "SpaAppointments");

            migrationBuilder.DropColumn(
                name: "Rating",
                schema: "spa",
                table: "SpaAppointments");

            migrationBuilder.DropColumn(
                name: "Review",
                schema: "spa",
                table: "SpaAppointments");

            migrationBuilder.RenameColumn(
                name: "AssignedBy",
                schema: "spa",
                table: "SpaAppointments",
                newName: "RoomId");

            migrationBuilder.AlterColumn<Guid>(
                name: "TherapistId",
                schema: "spa",
                table: "SpaAppointments",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "TreatmentRooms",
                schema: "spa",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Capacity = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    HotelId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Location = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TreatmentRooms", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SpaAppointments_RoomId",
                schema: "spa",
                table: "SpaAppointments",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_SpaAppointments_TenantId_RoomId_StartUtc",
                schema: "spa",
                table: "SpaAppointments",
                columns: new[] { "TenantId", "RoomId", "StartUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_TreatmentRooms_TenantId",
                schema: "spa",
                table: "TreatmentRooms",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_TreatmentRooms_TenantId_HotelId_Name",
                schema: "spa",
                table: "TreatmentRooms",
                columns: new[] { "TenantId", "HotelId", "Name" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SpaAppointments_TreatmentRooms_RoomId",
                schema: "spa",
                table: "SpaAppointments",
                column: "RoomId",
                principalSchema: "spa",
                principalTable: "TreatmentRooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
