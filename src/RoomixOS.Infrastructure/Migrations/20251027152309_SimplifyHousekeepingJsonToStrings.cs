using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomixOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SimplifyHousekeepingJsonToStrings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CleaningSuppliesUsed",
                schema: "housekeeping",
                table: "CleaningTasks");

            migrationBuilder.AlterColumn<string>(
                name: "SpecialRequests",
                schema: "housekeeping",
                table: "CleaningTasks",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(List<string>),
                oldType: "jsonb");

            migrationBuilder.AlterColumn<string>(
                name: "RequestedItems",
                schema: "housekeeping",
                table: "AmenityRequests",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(List<string>),
                oldType: "jsonb");

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                schema: "housekeeping",
                table: "AmenityRequests",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DeliveredItems",
                schema: "housekeeping",
                table: "AmenityRequests",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(List<string>),
                oldType: "jsonb");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<List<string>>(
                name: "SpecialRequests",
                schema: "housekeeping",
                table: "CleaningTasks",
                type: "jsonb",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AddColumn<List<string>>(
                name: "CleaningSuppliesUsed",
                schema: "housekeeping",
                table: "CleaningTasks",
                type: "jsonb",
                nullable: false);

            migrationBuilder.AlterColumn<List<string>>(
                name: "RequestedItems",
                schema: "housekeeping",
                table: "AmenityRequests",
                type: "jsonb",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                schema: "housekeeping",
                table: "AmenityRequests",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<List<string>>(
                name: "DeliveredItems",
                schema: "housekeeping",
                table: "AmenityRequests",
                type: "jsonb",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(2000)",
                oldMaxLength: 2000,
                oldNullable: true);
        }
    }
}
