using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomixOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSpaModuleAndUserGender : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "spa");

            migrationBuilder.AddColumn<int>(
                name: "Gender",
                schema: "auth",
                table: "Users",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SpaTreatments",
                schema: "spa",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    HotelId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    DurationMinutes = table.Column<int>(type: "integer", nullable: false),
                    BasePrice = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    CurrencyCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    TreatmentType = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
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
                    table.PrimaryKey("PK_SpaTreatments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Therapists",
                schema: "spa",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    HotelId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Bio = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Specializations = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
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
                    table.PrimaryKey("PK_Therapists", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TreatmentRooms",
                schema: "spa",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    HotelId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Location = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Capacity = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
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
                    table.PrimaryKey("PK_TreatmentRooms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TherapistSchedules",
                schema: "spa",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    HotelId = table.Column<Guid>(type: "uuid", nullable: false),
                    TherapistId = table.Column<Guid>(type: "uuid", nullable: false),
                    DayOfWeek = table.Column<int>(type: "integer", nullable: false),
                    StartTimeUtc = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    EndTimeUtc = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    Breaks = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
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
                    table.PrimaryKey("PK_TherapistSchedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TherapistSchedules_Therapists_TherapistId",
                        column: x => x.TherapistId,
                        principalSchema: "spa",
                        principalTable: "Therapists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SpaAppointments",
                schema: "spa",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    HotelId = table.Column<Guid>(type: "uuid", nullable: false),
                    GuestSessionId = table.Column<Guid>(type: "uuid", nullable: true),
                    TreatmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    TherapistId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoomId = table.Column<Guid>(type: "uuid", nullable: true),
                    StartUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    SessionDurationMinutes = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    GenderPreference = table.Column<int>(type: "integer", nullable: false),
                    CustomizationNotes = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    CreatedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("PK_SpaAppointments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SpaAppointments_SpaTreatments_TreatmentId",
                        column: x => x.TreatmentId,
                        principalSchema: "spa",
                        principalTable: "SpaTreatments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SpaAppointments_Therapists_TherapistId",
                        column: x => x.TherapistId,
                        principalSchema: "spa",
                        principalTable: "Therapists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SpaAppointments_TreatmentRooms_RoomId",
                        column: x => x.RoomId,
                        principalSchema: "spa",
                        principalTable: "TreatmentRooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SpaAppointments_RoomId",
                schema: "spa",
                table: "SpaAppointments",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_SpaAppointments_TenantId",
                schema: "spa",
                table: "SpaAppointments",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_SpaAppointments_TenantId_GuestSessionId_StartUtc",
                schema: "spa",
                table: "SpaAppointments",
                columns: new[] { "TenantId", "GuestSessionId", "StartUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_SpaAppointments_TenantId_RoomId_StartUtc",
                schema: "spa",
                table: "SpaAppointments",
                columns: new[] { "TenantId", "RoomId", "StartUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_SpaAppointments_TenantId_TherapistId_StartUtc",
                schema: "spa",
                table: "SpaAppointments",
                columns: new[] { "TenantId", "TherapistId", "StartUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_SpaAppointments_TherapistId",
                schema: "spa",
                table: "SpaAppointments",
                column: "TherapistId");

            migrationBuilder.CreateIndex(
                name: "IX_SpaAppointments_TreatmentId",
                schema: "spa",
                table: "SpaAppointments",
                column: "TreatmentId");

            migrationBuilder.CreateIndex(
                name: "IX_SpaTreatments_TenantId",
                schema: "spa",
                table: "SpaTreatments",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_SpaTreatments_TenantId_HotelId_Name",
                schema: "spa",
                table: "SpaTreatments",
                columns: new[] { "TenantId", "HotelId", "Name" });

            migrationBuilder.CreateIndex(
                name: "IX_Therapists_TenantId",
                schema: "spa",
                table: "Therapists",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Therapists_TenantId_HotelId",
                schema: "spa",
                table: "Therapists",
                columns: new[] { "TenantId", "HotelId" });

            migrationBuilder.CreateIndex(
                name: "IX_Therapists_TenantId_UserId",
                schema: "spa",
                table: "Therapists",
                columns: new[] { "TenantId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TherapistSchedules_TenantId",
                schema: "spa",
                table: "TherapistSchedules",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_TherapistSchedules_TenantId_TherapistId_DayOfWeek",
                schema: "spa",
                table: "TherapistSchedules",
                columns: new[] { "TenantId", "TherapistId", "DayOfWeek" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TherapistSchedules_TherapistId",
                schema: "spa",
                table: "TherapistSchedules",
                column: "TherapistId");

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SpaAppointments",
                schema: "spa");

            migrationBuilder.DropTable(
                name: "TherapistSchedules",
                schema: "spa");

            migrationBuilder.DropTable(
                name: "SpaTreatments",
                schema: "spa");

            migrationBuilder.DropTable(
                name: "TreatmentRooms",
                schema: "spa");

            migrationBuilder.DropTable(
                name: "Therapists",
                schema: "spa");

            migrationBuilder.DropColumn(
                name: "Gender",
                schema: "auth",
                table: "Users");
        }
    }
}
