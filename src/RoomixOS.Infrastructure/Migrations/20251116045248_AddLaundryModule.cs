using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomixOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddLaundryModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "laundry");

            migrationBuilder.CreateTable(
                name: "LaundryRequests",
                schema: "laundry",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    HotelId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoomId = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ServiceType = table.Column<int>(type: "integer", nullable: false),
                    ExpressOption = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    PickupScheduledFor = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeliveryScheduledFor = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PickupCompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeliveryCompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AssignedToUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    SpecialCareInstructions = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    TotalItems = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    DeclaredValue = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0m),
                    GuestSignature = table.Column<string>(type: "character varying(10000)", maxLength: 10000, nullable: true),
                    GuestSignatureAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("PK_LaundryRequests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LaundryItems",
                schema: "laundry",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LaundryRequestId = table.Column<Guid>(type: "uuid", nullable: false),
                    ItemName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ItemType = table.Column<int>(type: "integer", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    RequiresSpecialCare = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    DeclaredValue = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0m),
                    PhotoUrl = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_LaundryItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LaundryItems_LaundryRequests_LaundryRequestId",
                        column: x => x.LaundryRequestId,
                        principalSchema: "laundry",
                        principalTable: "LaundryRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LaundryProcessingLogs",
                schema: "laundry",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LaundryRequestId = table.Column<Guid>(type: "uuid", nullable: false),
                    Stage = table.Column<int>(type: "integer", nullable: false),
                    ProcessedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ProcessedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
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
                    table.PrimaryKey("PK_LaundryProcessingLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LaundryProcessingLogs_LaundryRequests_LaundryRequestId",
                        column: x => x.LaundryRequestId,
                        principalSchema: "laundry",
                        principalTable: "LaundryRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LaundryItems_LaundryRequestId",
                schema: "laundry",
                table: "LaundryItems",
                column: "LaundryRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_LaundryItems_Status",
                schema: "laundry",
                table: "LaundryItems",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_LaundryProcessingLogs_LaundryRequestId",
                schema: "laundry",
                table: "LaundryProcessingLogs",
                column: "LaundryRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_LaundryProcessingLogs_ProcessedAt",
                schema: "laundry",
                table: "LaundryProcessingLogs",
                column: "ProcessedAt");

            migrationBuilder.CreateIndex(
                name: "IX_LaundryProcessingLogs_Stage",
                schema: "laundry",
                table: "LaundryProcessingLogs",
                column: "Stage");

            migrationBuilder.CreateIndex(
                name: "IX_LaundryRequests_AssignedToUserId",
                schema: "laundry",
                table: "LaundryRequests",
                column: "AssignedToUserId");

            migrationBuilder.CreateIndex(
                name: "IX_LaundryRequests_HotelId",
                schema: "laundry",
                table: "LaundryRequests",
                column: "HotelId");

            migrationBuilder.CreateIndex(
                name: "IX_LaundryRequests_HotelId_Status",
                schema: "laundry",
                table: "LaundryRequests",
                columns: new[] { "HotelId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_LaundryRequests_PickupScheduledFor",
                schema: "laundry",
                table: "LaundryRequests",
                column: "PickupScheduledFor");

            migrationBuilder.CreateIndex(
                name: "IX_LaundryRequests_RoomId",
                schema: "laundry",
                table: "LaundryRequests",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_LaundryRequests_Status",
                schema: "laundry",
                table: "LaundryRequests",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LaundryItems",
                schema: "laundry");

            migrationBuilder.DropTable(
                name: "LaundryProcessingLogs",
                schema: "laundry");

            migrationBuilder.DropTable(
                name: "LaundryRequests",
                schema: "laundry");
        }
    }
}
