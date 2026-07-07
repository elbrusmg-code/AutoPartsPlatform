using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AutoParts.Data.Migrations
{
    /// <inheritdoc />
    public partial class Stage20C_PromotionFoundationSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "FuturePrice",
                table: "PromotionPackages",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsFreeCurrently",
                table: "PromotionPackages",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PromotionTypeCode",
                table: "PromotionPackages",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Featured");

            migrationBuilder.AlterColumn<DateTime>(
                name: "StartsAt",
                table: "ListingPromotions",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndsAt",
                table: "ListingPromotions",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedAt",
                table: "ListingPromotions",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovedByAdminId",
                table: "ListingPromotions",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsFree",
                table: "ListingPromotions",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PaymentStatus",
                table: "ListingPromotions",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PromotionStatus",
                table: "ListingPromotions",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Pending");

            migrationBuilder.AddColumn<string>(
                name: "RejectionReason",
                table: "ListingPromotions",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RequestedByUserId",
                table: "ListingPromotions",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PromotionPackages_IsFreeCurrently",
                table: "PromotionPackages",
                column: "IsFreeCurrently");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionPackages_PromotionTypeCode",
                table: "PromotionPackages",
                column: "PromotionTypeCode");

            migrationBuilder.CreateIndex(
                name: "IX_ListingPromotions_ApprovedByAdminId",
                table: "ListingPromotions",
                column: "ApprovedByAdminId");

            migrationBuilder.CreateIndex(
                name: "IX_ListingPromotions_IsFree",
                table: "ListingPromotions",
                column: "IsFree");

            migrationBuilder.CreateIndex(
                name: "IX_ListingPromotions_PromotionStatus",
                table: "ListingPromotions",
                column: "PromotionStatus");

            migrationBuilder.CreateIndex(
                name: "IX_ListingPromotions_RequestedByUserId",
                table: "ListingPromotions",
                column: "RequestedByUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PromotionPackages_IsFreeCurrently",
                table: "PromotionPackages");

            migrationBuilder.DropIndex(
                name: "IX_PromotionPackages_PromotionTypeCode",
                table: "PromotionPackages");

            migrationBuilder.DropIndex(
                name: "IX_ListingPromotions_ApprovedByAdminId",
                table: "ListingPromotions");

            migrationBuilder.DropIndex(
                name: "IX_ListingPromotions_IsFree",
                table: "ListingPromotions");

            migrationBuilder.DropIndex(
                name: "IX_ListingPromotions_PromotionStatus",
                table: "ListingPromotions");

            migrationBuilder.DropIndex(
                name: "IX_ListingPromotions_RequestedByUserId",
                table: "ListingPromotions");

            migrationBuilder.DropColumn(
                name: "FuturePrice",
                table: "PromotionPackages");

            migrationBuilder.DropColumn(
                name: "IsFreeCurrently",
                table: "PromotionPackages");

            migrationBuilder.DropColumn(
                name: "PromotionTypeCode",
                table: "PromotionPackages");

            migrationBuilder.DropColumn(
                name: "ApprovedAt",
                table: "ListingPromotions");

            migrationBuilder.DropColumn(
                name: "ApprovedByAdminId",
                table: "ListingPromotions");

            migrationBuilder.DropColumn(
                name: "IsFree",
                table: "ListingPromotions");

            migrationBuilder.DropColumn(
                name: "PaymentStatus",
                table: "ListingPromotions");

            migrationBuilder.DropColumn(
                name: "PromotionStatus",
                table: "ListingPromotions");

            migrationBuilder.DropColumn(
                name: "RejectionReason",
                table: "ListingPromotions");

            migrationBuilder.DropColumn(
                name: "RequestedByUserId",
                table: "ListingPromotions");

            migrationBuilder.AlterColumn<DateTime>(
                name: "StartsAt",
                table: "ListingPromotions",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndsAt",
                table: "ListingPromotions",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);
        }
    }
}
