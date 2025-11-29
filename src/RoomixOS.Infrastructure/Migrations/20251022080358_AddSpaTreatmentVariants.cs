using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomixOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSpaTreatmentVariants : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SpaTreatmentVariants",
                schema: "spa",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TreatmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    DurationMinutes = table.Column<int>(type: "integer", nullable: false),
                    VariantPrice = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    IsDefault = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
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
                    table.PrimaryKey("PK_SpaTreatmentVariants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SpaTreatmentVariants_SpaTreatments_TreatmentId",
                        column: x => x.TreatmentId,
                        principalSchema: "spa",
                        principalTable: "SpaTreatments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SpaTreatmentVariants_TenantId",
                schema: "spa",
                table: "SpaTreatmentVariants",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_SpaTreatmentVariants_TenantId_TreatmentId_DurationMinutes",
                schema: "spa",
                table: "SpaTreatmentVariants",
                columns: new[] { "TenantId", "TreatmentId", "DurationMinutes" });

            migrationBuilder.CreateIndex(
                name: "IX_SpaTreatmentVariants_TreatmentId",
                schema: "spa",
                table: "SpaTreatmentVariants",
                column: "TreatmentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SpaTreatmentVariants",
                schema: "spa");
        }
    }
}
