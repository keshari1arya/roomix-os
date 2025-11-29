using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomixOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMenuItemAsset : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                schema: "restaurant",
                table: "MenuItems");

            migrationBuilder.DropColumn(
                name: "ThumbnailUrl",
                schema: "restaurant",
                table: "MenuItems");

            migrationBuilder.AddColumn<Guid>(
                name: "ImageAssetId",
                schema: "restaurant",
                table: "MenuItems",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ThumbnailAssetId",
                schema: "restaurant",
                table: "MenuItems",
                type: "uuid",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageAssetId",
                schema: "restaurant",
                table: "MenuItems");

            migrationBuilder.DropColumn(
                name: "ThumbnailAssetId",
                schema: "restaurant",
                table: "MenuItems");

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                schema: "restaurant",
                table: "MenuItems",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ThumbnailUrl",
                schema: "restaurant",
                table: "MenuItems",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);
        }
    }
}
