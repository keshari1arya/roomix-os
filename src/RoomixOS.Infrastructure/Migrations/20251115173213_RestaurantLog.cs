using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomixOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RestaurantLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "AssignedDeliveryStaffId",
                schema: "restaurant",
                table: "RestaurantOrders",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AssignedKitchenStaffId",
                schema: "restaurant",
                table: "RestaurantOrders",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CancelledAt",
                schema: "restaurant",
                table: "RestaurantOrders",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeliveryTimeSeconds",
                schema: "restaurant",
                table: "RestaurantOrders",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "GuestId",
                schema: "restaurant",
                table: "RestaurantOrders",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "KitchenReceivedAt",
                schema: "restaurant",
                table: "RestaurantOrders",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "KitchenWaitTimeSeconds",
                schema: "restaurant",
                table: "RestaurantOrders",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "OutForDeliveryAt",
                schema: "restaurant",
                table: "RestaurantOrders",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PickedUpAt",
                schema: "restaurant",
                table: "RestaurantOrders",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PreparationCompletedAt",
                schema: "restaurant",
                table: "RestaurantOrders",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PreparationStartedAt",
                schema: "restaurant",
                table: "RestaurantOrders",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PreparationTimeSeconds",
                schema: "restaurant",
                table: "RestaurantOrders",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RejectedAt",
                schema: "restaurant",
                table: "RestaurantOrders",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TotalFulfillmentTimeSeconds",
                schema: "restaurant",
                table: "RestaurantOrders",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "InventoryEventLog",
                schema: "restaurant",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MenuItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    HotelId = table.Column<Guid>(type: "uuid", nullable: false),
                    RestaurantId = table.Column<Guid>(type: "uuid", nullable: false),
                    EventType = table.Column<int>(type: "integer", nullable: false),
                    PreviousQuantity = table.Column<int>(type: "integer", nullable: false),
                    NewQuantity = table.Column<int>(type: "integer", nullable: false),
                    QuantityChange = table.Column<int>(type: "integer", nullable: false),
                    OrderId = table.Column<Guid>(type: "uuid", nullable: true),
                    StaffId = table.Column<Guid>(type: "uuid", nullable: true),
                    Reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    EventTimestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsWaste = table.Column<bool>(type: "boolean", nullable: false),
                    WasteReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    WasteCost = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    SupplierName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    BatchNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ExpiryDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Metadata = table.Column<string>(type: "jsonb", nullable: true),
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
                    table.PrimaryKey("PK_InventoryEventLog", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryEventLog_MenuItems_MenuItemId",
                        column: x => x.MenuItemId,
                        principalSchema: "restaurant",
                        principalTable: "MenuItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InventoryEventLog_RestaurantOrders_OrderId",
                        column: x => x.OrderId,
                        principalSchema: "restaurant",
                        principalTable: "RestaurantOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "MenuChangeLog",
                schema: "restaurant",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    HotelId = table.Column<Guid>(type: "uuid", nullable: false),
                    MenuId = table.Column<Guid>(type: "uuid", nullable: true),
                    MenuItemId = table.Column<Guid>(type: "uuid", nullable: true),
                    RestaurantId = table.Column<Guid>(type: "uuid", nullable: true),
                    ChangeType = table.Column<int>(type: "integer", nullable: false),
                    EntityType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FieldName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    OldValue = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    NewValue = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ChangedByStaffId = table.Column<Guid>(type: "uuid", nullable: false),
                    ChangedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ChangeReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Metadata = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("PK_MenuChangeLog", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MenuChangeLog_MenuItems_MenuItemId",
                        column: x => x.MenuItemId,
                        principalSchema: "restaurant",
                        principalTable: "MenuItems",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MenuChangeLog_Menus_MenuId",
                        column: x => x.MenuId,
                        principalSchema: "restaurant",
                        principalTable: "Menus",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MenuChangeLog_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalSchema: "restaurant",
                        principalTable: "Restaurants",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "RestaurantDataRetentionPolicy",
                schema: "restaurant",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    HotelId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrderRetentionDays = table.Column<int>(type: "integer", nullable: true),
                    EventLogRetentionDays = table.Column<int>(type: "integer", nullable: true),
                    FeedbackRetentionDays = table.Column<int>(type: "integer", nullable: true),
                    InventoryLogRetentionDays = table.Column<int>(type: "integer", nullable: true),
                    MenuChangeLogRetentionDays = table.Column<int>(type: "integer", nullable: true),
                    StatusHistoryRetentionDays = table.Column<int>(type: "integer", nullable: true),
                    EnableArchiving = table.Column<bool>(type: "boolean", nullable: false),
                    ArchiveAfterDays = table.Column<int>(type: "integer", nullable: true),
                    ArchiveStorageLocation = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    RequiresGDPRCompliance = table.Column<bool>(type: "boolean", nullable: false),
                    RequiresDataAnonymization = table.Column<bool>(type: "boolean", nullable: false),
                    AnonymizeAfterDays = table.Column<int>(type: "integer", nullable: true),
                    EnableAutoCleanup = table.Column<bool>(type: "boolean", nullable: false),
                    CleanupScheduleTime = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    LastCleanupAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Metadata = table.Column<string>(type: "jsonb", nullable: true),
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
                    table.PrimaryKey("PK_RestaurantDataRetentionPolicy", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RestaurantEvent",
                schema: "restaurant",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    HotelId = table.Column<Guid>(type: "uuid", nullable: false),
                    RestaurantId = table.Column<Guid>(type: "uuid", nullable: true),
                    OrderId = table.Column<Guid>(type: "uuid", nullable: true),
                    MenuId = table.Column<Guid>(type: "uuid", nullable: true),
                    MenuItemId = table.Column<Guid>(type: "uuid", nullable: true),
                    EventType = table.Column<int>(type: "integer", nullable: false),
                    EventCategory = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    EventAction = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    EventTimestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    StaffId = table.Column<Guid>(type: "uuid", nullable: true),
                    GuestId = table.Column<Guid>(type: "uuid", nullable: true),
                    ActorRole = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    EventData = table.Column<string>(type: "jsonb", nullable: true),
                    PreviousValue = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    NewValue = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    DurationSeconds = table.Column<int>(type: "integer", nullable: true),
                    Metadata = table.Column<string>(type: "jsonb", nullable: true),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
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
                    table.PrimaryKey("PK_RestaurantEvent", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RestaurantEvent_MenuItems_MenuItemId",
                        column: x => x.MenuItemId,
                        principalSchema: "restaurant",
                        principalTable: "MenuItems",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RestaurantEvent_Menus_MenuId",
                        column: x => x.MenuId,
                        principalSchema: "restaurant",
                        principalTable: "Menus",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RestaurantEvent_RestaurantOrders_OrderId",
                        column: x => x.OrderId,
                        principalSchema: "restaurant",
                        principalTable: "RestaurantOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RestaurantEvent_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalSchema: "restaurant",
                        principalTable: "Restaurants",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "RestaurantOrderFeedback",
                schema: "restaurant",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrderId = table.Column<Guid>(type: "uuid", nullable: false),
                    HotelId = table.Column<Guid>(type: "uuid", nullable: false),
                    RestaurantId = table.Column<Guid>(type: "uuid", nullable: false),
                    GuestId = table.Column<Guid>(type: "uuid", nullable: false),
                    FoodQualityRating = table.Column<int>(type: "integer", nullable: true),
                    ServiceSpeedRating = table.Column<int>(type: "integer", nullable: true),
                    DeliveryExperienceRating = table.Column<int>(type: "integer", nullable: true),
                    PresentationRating = table.Column<int>(type: "integer", nullable: true),
                    ValueForMoneyRating = table.Column<int>(type: "integer", nullable: true),
                    OverallRating = table.Column<int>(type: "integer", nullable: true),
                    Review = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    ComplaintDetails = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    PhotoUrls = table.Column<string>(type: "jsonb", nullable: true),
                    ChefRating = table.Column<int>(type: "integer", nullable: true),
                    DeliveryStaffRating = table.Column<int>(type: "integer", nullable: true),
                    SubmittedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ManagementResponse = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    RespondedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RespondedByStaffId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsAcknowledged = table.Column<bool>(type: "boolean", nullable: false),
                    IsComplaint = table.Column<bool>(type: "boolean", nullable: false),
                    IsResolved = table.Column<bool>(type: "boolean", nullable: false),
                    ResolvedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("PK_RestaurantOrderFeedback", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RestaurantOrderFeedback_RestaurantOrders_OrderId",
                        column: x => x.OrderId,
                        principalSchema: "restaurant",
                        principalTable: "RestaurantOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantOrders_TenantId_GuestId",
                schema: "restaurant",
                table: "RestaurantOrders",
                columns: new[] { "TenantId", "GuestId" });

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantOrders_TenantId_PlacedAt",
                schema: "restaurant",
                table: "RestaurantOrders",
                columns: new[] { "TenantId", "PlacedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryEventLog_MenuItemId",
                schema: "restaurant",
                table: "InventoryEventLog",
                column: "MenuItemId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryEventLog_OrderId",
                schema: "restaurant",
                table: "InventoryEventLog",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryEventLog_TenantId",
                schema: "restaurant",
                table: "InventoryEventLog",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryEventLog_TenantId_EventType",
                schema: "restaurant",
                table: "InventoryEventLog",
                columns: new[] { "TenantId", "EventType" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryEventLog_TenantId_HotelId_EventTimestamp",
                schema: "restaurant",
                table: "InventoryEventLog",
                columns: new[] { "TenantId", "HotelId", "EventTimestamp" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryEventLog_TenantId_IsWaste_EventTimestamp",
                schema: "restaurant",
                table: "InventoryEventLog",
                columns: new[] { "TenantId", "IsWaste", "EventTimestamp" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryEventLog_TenantId_MenuItemId_EventTimestamp",
                schema: "restaurant",
                table: "InventoryEventLog",
                columns: new[] { "TenantId", "MenuItemId", "EventTimestamp" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryEventLog_TenantId_OrderId",
                schema: "restaurant",
                table: "InventoryEventLog",
                columns: new[] { "TenantId", "OrderId" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryEventLog_TenantId_RestaurantId_EventTimestamp",
                schema: "restaurant",
                table: "InventoryEventLog",
                columns: new[] { "TenantId", "RestaurantId", "EventTimestamp" });

            migrationBuilder.CreateIndex(
                name: "IX_MenuChangeLog_MenuId",
                schema: "restaurant",
                table: "MenuChangeLog",
                column: "MenuId");

            migrationBuilder.CreateIndex(
                name: "IX_MenuChangeLog_MenuItemId",
                schema: "restaurant",
                table: "MenuChangeLog",
                column: "MenuItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MenuChangeLog_RestaurantId",
                schema: "restaurant",
                table: "MenuChangeLog",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_MenuChangeLog_TenantId",
                schema: "restaurant",
                table: "MenuChangeLog",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_MenuChangeLog_TenantId_ChangedByStaffId_ChangedAt",
                schema: "restaurant",
                table: "MenuChangeLog",
                columns: new[] { "TenantId", "ChangedByStaffId", "ChangedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_MenuChangeLog_TenantId_ChangeType",
                schema: "restaurant",
                table: "MenuChangeLog",
                columns: new[] { "TenantId", "ChangeType" });

            migrationBuilder.CreateIndex(
                name: "IX_MenuChangeLog_TenantId_HotelId_ChangedAt",
                schema: "restaurant",
                table: "MenuChangeLog",
                columns: new[] { "TenantId", "HotelId", "ChangedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_MenuChangeLog_TenantId_MenuId_ChangedAt",
                schema: "restaurant",
                table: "MenuChangeLog",
                columns: new[] { "TenantId", "MenuId", "ChangedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_MenuChangeLog_TenantId_MenuItemId_ChangedAt",
                schema: "restaurant",
                table: "MenuChangeLog",
                columns: new[] { "TenantId", "MenuItemId", "ChangedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_MenuChangeLog_TenantId_RestaurantId_ChangedAt",
                schema: "restaurant",
                table: "MenuChangeLog",
                columns: new[] { "TenantId", "RestaurantId", "ChangedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantDataRetentionPolicy_TenantId",
                schema: "restaurant",
                table: "RestaurantDataRetentionPolicy",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantDataRetentionPolicy_TenantId_EnableAutoCleanup_La~",
                schema: "restaurant",
                table: "RestaurantDataRetentionPolicy",
                columns: new[] { "TenantId", "EnableAutoCleanup", "LastCleanupAt" });

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantDataRetentionPolicy_TenantId_HotelId",
                schema: "restaurant",
                table: "RestaurantDataRetentionPolicy",
                columns: new[] { "TenantId", "HotelId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantEvent_MenuId",
                schema: "restaurant",
                table: "RestaurantEvent",
                column: "MenuId");

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantEvent_MenuItemId",
                schema: "restaurant",
                table: "RestaurantEvent",
                column: "MenuItemId");

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantEvent_OrderId",
                schema: "restaurant",
                table: "RestaurantEvent",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantEvent_RestaurantId",
                schema: "restaurant",
                table: "RestaurantEvent",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantEvent_TenantId",
                schema: "restaurant",
                table: "RestaurantEvent",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantEvent_TenantId_EventCategory",
                schema: "restaurant",
                table: "RestaurantEvent",
                columns: new[] { "TenantId", "EventCategory" });

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantEvent_TenantId_EventType",
                schema: "restaurant",
                table: "RestaurantEvent",
                columns: new[] { "TenantId", "EventType" });

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantEvent_TenantId_HotelId_EventTimestamp",
                schema: "restaurant",
                table: "RestaurantEvent",
                columns: new[] { "TenantId", "HotelId", "EventTimestamp" });

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantEvent_TenantId_OrderId",
                schema: "restaurant",
                table: "RestaurantEvent",
                columns: new[] { "TenantId", "OrderId" });

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantEvent_TenantId_RestaurantId_EventTimestamp",
                schema: "restaurant",
                table: "RestaurantEvent",
                columns: new[] { "TenantId", "RestaurantId", "EventTimestamp" });

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantEvent_TenantId_StaffId_EventTimestamp",
                schema: "restaurant",
                table: "RestaurantEvent",
                columns: new[] { "TenantId", "StaffId", "EventTimestamp" });

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantOrderFeedback_OrderId",
                schema: "restaurant",
                table: "RestaurantOrderFeedback",
                column: "OrderId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantOrderFeedback_TenantId",
                schema: "restaurant",
                table: "RestaurantOrderFeedback",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantOrderFeedback_TenantId_GuestId_SubmittedAt",
                schema: "restaurant",
                table: "RestaurantOrderFeedback",
                columns: new[] { "TenantId", "GuestId", "SubmittedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantOrderFeedback_TenantId_HotelId_SubmittedAt",
                schema: "restaurant",
                table: "RestaurantOrderFeedback",
                columns: new[] { "TenantId", "HotelId", "SubmittedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantOrderFeedback_TenantId_IsComplaint_IsResolved",
                schema: "restaurant",
                table: "RestaurantOrderFeedback",
                columns: new[] { "TenantId", "IsComplaint", "IsResolved" });

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantOrderFeedback_TenantId_OrderId",
                schema: "restaurant",
                table: "RestaurantOrderFeedback",
                columns: new[] { "TenantId", "OrderId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantOrderFeedback_TenantId_OverallRating",
                schema: "restaurant",
                table: "RestaurantOrderFeedback",
                columns: new[] { "TenantId", "OverallRating" });

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantOrderFeedback_TenantId_RestaurantId_SubmittedAt",
                schema: "restaurant",
                table: "RestaurantOrderFeedback",
                columns: new[] { "TenantId", "RestaurantId", "SubmittedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InventoryEventLog",
                schema: "restaurant");

            migrationBuilder.DropTable(
                name: "MenuChangeLog",
                schema: "restaurant");

            migrationBuilder.DropTable(
                name: "RestaurantDataRetentionPolicy",
                schema: "restaurant");

            migrationBuilder.DropTable(
                name: "RestaurantEvent",
                schema: "restaurant");

            migrationBuilder.DropTable(
                name: "RestaurantOrderFeedback",
                schema: "restaurant");

            migrationBuilder.DropIndex(
                name: "IX_RestaurantOrders_TenantId_GuestId",
                schema: "restaurant",
                table: "RestaurantOrders");

            migrationBuilder.DropIndex(
                name: "IX_RestaurantOrders_TenantId_PlacedAt",
                schema: "restaurant",
                table: "RestaurantOrders");

            migrationBuilder.DropColumn(
                name: "AssignedDeliveryStaffId",
                schema: "restaurant",
                table: "RestaurantOrders");

            migrationBuilder.DropColumn(
                name: "AssignedKitchenStaffId",
                schema: "restaurant",
                table: "RestaurantOrders");

            migrationBuilder.DropColumn(
                name: "CancelledAt",
                schema: "restaurant",
                table: "RestaurantOrders");

            migrationBuilder.DropColumn(
                name: "DeliveryTimeSeconds",
                schema: "restaurant",
                table: "RestaurantOrders");

            migrationBuilder.DropColumn(
                name: "GuestId",
                schema: "restaurant",
                table: "RestaurantOrders");

            migrationBuilder.DropColumn(
                name: "KitchenReceivedAt",
                schema: "restaurant",
                table: "RestaurantOrders");

            migrationBuilder.DropColumn(
                name: "KitchenWaitTimeSeconds",
                schema: "restaurant",
                table: "RestaurantOrders");

            migrationBuilder.DropColumn(
                name: "OutForDeliveryAt",
                schema: "restaurant",
                table: "RestaurantOrders");

            migrationBuilder.DropColumn(
                name: "PickedUpAt",
                schema: "restaurant",
                table: "RestaurantOrders");

            migrationBuilder.DropColumn(
                name: "PreparationCompletedAt",
                schema: "restaurant",
                table: "RestaurantOrders");

            migrationBuilder.DropColumn(
                name: "PreparationStartedAt",
                schema: "restaurant",
                table: "RestaurantOrders");

            migrationBuilder.DropColumn(
                name: "PreparationTimeSeconds",
                schema: "restaurant",
                table: "RestaurantOrders");

            migrationBuilder.DropColumn(
                name: "RejectedAt",
                schema: "restaurant",
                table: "RestaurantOrders");

            migrationBuilder.DropColumn(
                name: "TotalFulfillmentTimeSeconds",
                schema: "restaurant",
                table: "RestaurantOrders");
        }
    }
}
