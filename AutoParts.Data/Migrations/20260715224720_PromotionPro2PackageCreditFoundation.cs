using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AutoParts.Data.Migrations
{
    /// <inheritdoc />
    public partial class PromotionPro2PackageCreditFoundation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "DurationDays",
                table: "PromotionPackages",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<string>(
                name: "AllowedSellerType",
                table: "PromotionPackages",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AutoBumpIntervalMinutes",
                table: "PromotionPackages",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AutoBumpMaxCount",
                table: "PromotionPackages",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DisplayPriority",
                table: "PromotionPackages",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "EnablesPremium",
                table: "PromotionPackages",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EnablesSearchBoost",
                table: "PromotionPackages",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EnablesVip",
                table: "PromotionPackages",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ManualBumpCreditAmount",
                table: "PromotionPackages",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "PromotionPackages",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PackageType",
                table: "PromotionPackages",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("""
                UPDATE "PromotionPackages"
                SET "PackageType" = CASE
                        WHEN lower("PromotionTypeCode") = 'premium' AND lower("TargetType") IN ('seller_profile', 'store') THEN 'StorePremium'
                        WHEN lower("PromotionTypeCode") = 'premium' THEN 'Premium'
                        WHEN lower("PromotionTypeCode") = 'vip' THEN 'Vip'
                        WHEN lower("PromotionTypeCode") = 'bump' THEN 'SearchBoost'
                        WHEN lower("PromotionTypeCode") = 'featured' THEN 'Featured'
                        ELSE 'Featured'
                    END,
                    "EnablesVip" = "MakesVip",
                    "EnablesPremium" = lower("PromotionTypeCode") = 'premium',
                    "EnablesSearchBoost" = "MovesToTop",
                    "DisplayPriority" = "DisplayOrder";
                """);

            migrationBuilder.CreateTable(
                name: "PromotionCreditAccounts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OwnerUserId = table.Column<int>(type: "integer", nullable: true),
                    SellerProfileId = table.Column<int>(type: "integer", nullable: true),
                    CreditType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Balance = table.Column<int>(type: "integer", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedByUserId = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedByUserId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PromotionCreditAccounts", x => x.Id);
                    table.CheckConstraint("CK_PromotionCreditAccounts_Balance", "\"Balance\" >= 0");
                });

            migrationBuilder.CreateTable(
                name: "PromotionPurchases",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PurchaserUserId = table.Column<int>(type: "integer", nullable: false),
                    SellerProfileId = table.Column<int>(type: "integer", nullable: true),
                    TargetType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    TargetListingId = table.Column<int>(type: "integer", nullable: true),
                    TargetSellerProfileId = table.Column<int>(type: "integer", nullable: true),
                    TargetStoreSellerProfileId = table.Column<int>(type: "integer", nullable: true),
                    PromotionPackageId = table.Column<int>(type: "integer", nullable: false),
                    PackageCodeSnapshot = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    PackageNameSnapshot = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    PackageTypeSnapshot = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    TargetTypeSnapshot = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    PriceSnapshot = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    CurrencySnapshot = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    DurationDaysSnapshot = table.Column<int>(type: "integer", nullable: true),
                    ManualBumpCreditAmountSnapshot = table.Column<int>(type: "integer", nullable: true),
                    AutoBumpIntervalMinutesSnapshot = table.Column<int>(type: "integer", nullable: true),
                    AutoBumpMaxCountSnapshot = table.Column<int>(type: "integer", nullable: true),
                    EnablesVipSnapshot = table.Column<bool>(type: "boolean", nullable: false),
                    EnablesPremiumSnapshot = table.Column<bool>(type: "boolean", nullable: false),
                    EnablesSearchBoostSnapshot = table.Column<bool>(type: "boolean", nullable: false),
                    MakesFeaturedSnapshot = table.Column<bool>(type: "boolean", nullable: false),
                    HighlightsListingSnapshot = table.Column<bool>(type: "boolean", nullable: false),
                    MovesToTopSnapshot = table.Column<bool>(type: "boolean", nullable: false),
                    PaymentTransactionId = table.Column<int>(type: "integer", nullable: true),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    IdempotencyKey = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    PaidAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FulfilledAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CancelledAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RefundedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AdminNote = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedByUserId = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedByUserId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PromotionPurchases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PromotionPurchases_PromotionPackages_PromotionPackageId",
                        column: x => x.PromotionPackageId,
                        principalTable: "PromotionPackages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PromotionCreditLedgerEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PromotionCreditAccountId = table.Column<int>(type: "integer", nullable: false),
                    PromotionPurchaseId = table.Column<int>(type: "integer", nullable: true),
                    ListingId = table.Column<int>(type: "integer", nullable: true),
                    EntryType = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    QuantitySigned = table.Column<int>(type: "integer", nullable: false),
                    BalanceAfter = table.Column<int>(type: "integer", nullable: false),
                    IdempotencyKey = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    ActorUserId = table.Column<int>(type: "integer", nullable: true),
                    AdminUserId = table.Column<int>(type: "integer", nullable: true),
                    Reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ReversalOfEntryId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PromotionCreditLedgerEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PromotionCreditLedgerEntries_PromotionCreditAccounts_Promot~",
                        column: x => x.PromotionCreditAccountId,
                        principalTable: "PromotionCreditAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PromotionCreditLedgerEntries_PromotionCreditLedgerEntries_R~",
                        column: x => x.ReversalOfEntryId,
                        principalTable: "PromotionCreditLedgerEntries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PromotionCreditLedgerEntries_PromotionPurchases_PromotionPu~",
                        column: x => x.PromotionPurchaseId,
                        principalTable: "PromotionPurchases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PromotionPackages_PackageType",
                table: "PromotionPackages",
                column: "PackageType");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionCreditAccounts_OwnerUserId_CreditType",
                table: "PromotionCreditAccounts",
                columns: new[] { "OwnerUserId", "CreditType" },
                unique: true,
                filter: "\"OwnerUserId\" IS NOT NULL AND \"SellerProfileId\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionCreditAccounts_SellerProfileId_CreditType",
                table: "PromotionCreditAccounts",
                columns: new[] { "SellerProfileId", "CreditType" },
                unique: true,
                filter: "\"SellerProfileId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionCreditLedgerEntries_IdempotencyKey",
                table: "PromotionCreditLedgerEntries",
                column: "IdempotencyKey",
                unique: true,
                filter: "\"IdempotencyKey\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionCreditLedgerEntries_ListingId",
                table: "PromotionCreditLedgerEntries",
                column: "ListingId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionCreditLedgerEntries_PromotionCreditAccountId_Creat~",
                table: "PromotionCreditLedgerEntries",
                columns: new[] { "PromotionCreditAccountId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_PromotionCreditLedgerEntries_PromotionPurchaseId",
                table: "PromotionCreditLedgerEntries",
                column: "PromotionPurchaseId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionCreditLedgerEntries_ReversalOfEntryId",
                table: "PromotionCreditLedgerEntries",
                column: "ReversalOfEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionPurchases_CreatedAt",
                table: "PromotionPurchases",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionPurchases_IdempotencyKey",
                table: "PromotionPurchases",
                column: "IdempotencyKey",
                unique: true,
                filter: "\"IdempotencyKey\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionPurchases_PaymentTransactionId",
                table: "PromotionPurchases",
                column: "PaymentTransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionPurchases_PromotionPackageId",
                table: "PromotionPurchases",
                column: "PromotionPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionPurchases_PurchaserUserId",
                table: "PromotionPurchases",
                column: "PurchaserUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionPurchases_SellerProfileId",
                table: "PromotionPurchases",
                column: "SellerProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionPurchases_Status",
                table: "PromotionPurchases",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PromotionCreditLedgerEntries");

            migrationBuilder.DropTable(
                name: "PromotionCreditAccounts");

            migrationBuilder.DropTable(
                name: "PromotionPurchases");

            migrationBuilder.DropIndex(
                name: "IX_PromotionPackages_PackageType",
                table: "PromotionPackages");

            migrationBuilder.DropColumn(
                name: "AllowedSellerType",
                table: "PromotionPackages");

            migrationBuilder.DropColumn(
                name: "AutoBumpIntervalMinutes",
                table: "PromotionPackages");

            migrationBuilder.DropColumn(
                name: "AutoBumpMaxCount",
                table: "PromotionPackages");

            migrationBuilder.DropColumn(
                name: "DisplayPriority",
                table: "PromotionPackages");

            migrationBuilder.DropColumn(
                name: "EnablesPremium",
                table: "PromotionPackages");

            migrationBuilder.DropColumn(
                name: "EnablesSearchBoost",
                table: "PromotionPackages");

            migrationBuilder.DropColumn(
                name: "EnablesVip",
                table: "PromotionPackages");

            migrationBuilder.DropColumn(
                name: "ManualBumpCreditAmount",
                table: "PromotionPackages");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "PromotionPackages");

            migrationBuilder.DropColumn(
                name: "PackageType",
                table: "PromotionPackages");

            migrationBuilder.Sql("UPDATE \"PromotionPackages\" SET \"DurationDays\" = 0 WHERE \"DurationDays\" IS NULL;");

            migrationBuilder.AlterColumn<int>(
                name: "DurationDays",
                table: "PromotionPackages",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);
        }
    }
}
