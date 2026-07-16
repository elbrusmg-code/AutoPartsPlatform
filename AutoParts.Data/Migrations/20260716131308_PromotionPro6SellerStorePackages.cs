using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AutoParts.Data.Migrations
{
    /// <inheritdoc />
    public partial class PromotionPro6SellerStorePackages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AdminNote",
                table: "SellerSubscriptions",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CancelReason",
                table: "SellerSubscriptions",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CancelledAt",
                table: "SellerSubscriptions",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DisplayPrioritySnapshot",
                table: "SellerSubscriptions",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DurationDaysSnapshot",
                table: "SellerSubscriptions",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GrantedManualBumpCreditsTotal",
                table: "SellerSubscriptions",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastCreditGrantAt",
                table: "SellerSubscriptions",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ListingPromotionDiscountPercentSnapshot",
                table: "SellerSubscriptions",
                type: "numeric(5,2)",
                precision: 5,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MonthlyManualBumpCreditsSnapshot",
                table: "SellerSubscriptions",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NextCreditGrantAt",
                table: "SellerSubscriptions",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PackageCodeSnapshot",
                table: "SellerSubscriptions",
                type: "character varying(120)",
                maxLength: 120,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PackageNameSnapshot",
                table: "SellerSubscriptions",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PackageTypeSnapshot",
                table: "SellerSubscriptions",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "PromotionPurchaseId",
                table: "SellerSubscriptions",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "SellerSubscriptions",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "StoreBadgeEnabled",
                table: "SellerSubscriptions",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "StoreFeaturedEnabled",
                table: "SellerSubscriptions",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "StorePriorityBoostEnabled",
                table: "SellerSubscriptions",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.Sql("""
                UPDATE "SellerSubscriptions" AS s
                SET "Status" = CASE WHEN s."IsActive" AND s."EndsAt" > NOW() THEN 'Active' WHEN s."EndsAt" <= NOW() THEN 'Expired' ELSE 'Inactive' END,
                    "PackageCodeSnapshot" = p."Code",
                    "PackageNameSnapshot" = p."Name",
                    "PackageTypeSnapshot" = p."PackageType",
                    "DurationDaysSnapshot" = p."DurationDays",
                    "StoreBadgeEnabled" = p."EnablesPremium",
                    "StoreFeaturedEnabled" = p."MakesFeatured",
                    "StorePriorityBoostEnabled" = p."EnablesPremium",
                    "MonthlyManualBumpCreditsSnapshot" = p."ManualBumpCreditAmount",
                    "DisplayPrioritySnapshot" = p."DisplayPriority"
                FROM "PromotionPackages" AS p
                WHERE p."Id" = s."PromotionPackageId";
                """);

            migrationBuilder.CreateIndex(
                name: "IX_SellerSubscriptions_PromotionPurchaseId",
                table: "SellerSubscriptions",
                column: "PromotionPurchaseId");

            migrationBuilder.CreateIndex(
                name: "IX_SellerSubscriptions_SellerProfileId_PackageTypeSnapshot",
                table: "SellerSubscriptions",
                columns: new[] { "SellerProfileId", "PackageTypeSnapshot" },
                unique: true,
                filter: "\"Status\" = 'Active' AND NOT \"IsDeleted\"");

            migrationBuilder.CreateIndex(
                name: "IX_SellerSubscriptions_Status_EndsAt",
                table: "SellerSubscriptions",
                columns: new[] { "Status", "EndsAt" });

            migrationBuilder.AddForeignKey(
                name: "FK_SellerSubscriptions_PromotionPurchases_PromotionPurchaseId",
                table: "SellerSubscriptions",
                column: "PromotionPurchaseId",
                principalTable: "PromotionPurchases",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SellerSubscriptions_PromotionPurchases_PromotionPurchaseId",
                table: "SellerSubscriptions");

            migrationBuilder.DropIndex(
                name: "IX_SellerSubscriptions_PromotionPurchaseId",
                table: "SellerSubscriptions");

            migrationBuilder.DropIndex(
                name: "IX_SellerSubscriptions_SellerProfileId_PackageTypeSnapshot",
                table: "SellerSubscriptions");

            migrationBuilder.DropIndex(
                name: "IX_SellerSubscriptions_Status_EndsAt",
                table: "SellerSubscriptions");

            migrationBuilder.DropColumn(
                name: "AdminNote",
                table: "SellerSubscriptions");

            migrationBuilder.DropColumn(
                name: "CancelReason",
                table: "SellerSubscriptions");

            migrationBuilder.DropColumn(
                name: "CancelledAt",
                table: "SellerSubscriptions");

            migrationBuilder.DropColumn(
                name: "DisplayPrioritySnapshot",
                table: "SellerSubscriptions");

            migrationBuilder.DropColumn(
                name: "DurationDaysSnapshot",
                table: "SellerSubscriptions");

            migrationBuilder.DropColumn(
                name: "GrantedManualBumpCreditsTotal",
                table: "SellerSubscriptions");

            migrationBuilder.DropColumn(
                name: "LastCreditGrantAt",
                table: "SellerSubscriptions");

            migrationBuilder.DropColumn(
                name: "ListingPromotionDiscountPercentSnapshot",
                table: "SellerSubscriptions");

            migrationBuilder.DropColumn(
                name: "MonthlyManualBumpCreditsSnapshot",
                table: "SellerSubscriptions");

            migrationBuilder.DropColumn(
                name: "NextCreditGrantAt",
                table: "SellerSubscriptions");

            migrationBuilder.DropColumn(
                name: "PackageCodeSnapshot",
                table: "SellerSubscriptions");

            migrationBuilder.DropColumn(
                name: "PackageNameSnapshot",
                table: "SellerSubscriptions");

            migrationBuilder.DropColumn(
                name: "PackageTypeSnapshot",
                table: "SellerSubscriptions");

            migrationBuilder.DropColumn(
                name: "PromotionPurchaseId",
                table: "SellerSubscriptions");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "SellerSubscriptions");

            migrationBuilder.DropColumn(
                name: "StoreBadgeEnabled",
                table: "SellerSubscriptions");

            migrationBuilder.DropColumn(
                name: "StoreFeaturedEnabled",
                table: "SellerSubscriptions");

            migrationBuilder.DropColumn(
                name: "StorePriorityBoostEnabled",
                table: "SellerSubscriptions");
        }
    }
}
