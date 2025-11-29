using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomixOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RestaurantImage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                schema: "restaurant",
                table: "Restaurants");

            migrationBuilder.DropColumn(
                name: "LogoUrl",
                schema: "restaurant",
                table: "Restaurants");

            migrationBuilder.AddColumn<Guid>(
                name: "ImageAssetId",
                schema: "restaurant",
                table: "Restaurants",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LogoAssetId",
                schema: "restaurant",
                table: "Restaurants",
                type: "uuid",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageAssetId",
                schema: "restaurant",
                table: "Restaurants");

            migrationBuilder.DropColumn(
                name: "LogoAssetId",
                schema: "restaurant",
                table: "Restaurants");

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                schema: "restaurant",
                table: "Restaurants",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LogoUrl",
                schema: "restaurant",
                table: "Restaurants",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);
        }
    }
}
