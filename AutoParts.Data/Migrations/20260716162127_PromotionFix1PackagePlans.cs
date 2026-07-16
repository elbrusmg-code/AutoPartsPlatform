using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AutoParts.Data.Migrations
{
    /// <inheritdoc />
    public partial class PromotionFix1PackagePlans : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE \"ListingAutoBumpSubscriptions\" DROP CONSTRAINT IF EXISTS \"CK_AutoBump_Interval\"; ALTER TABLE \"ListingAutoBumpSubscriptions\" ADD CONSTRAINT \"CK_AutoBump_Interval\" CHECK (\"IntervalMinutes\" IN (30,60,120,180,240,360,480,1440));");
            migrationBuilder.AddColumn<string>(
                name: "PlanCodeSnapshot",
                table: "PromotionPurchases",
                type: "character varying(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PlanLabelSnapshot",
                table: "PromotionPurchases",
                type: "character varying(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PromotionPackagePlanId",
                table: "PromotionPurchases",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PromotionPackagePlans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PromotionPackageId = table.Column<int>(type: "integer", nullable: false),
                    Label = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Code = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    CurrencyId = table.Column<int>(type: "integer", nullable: false),
                    DurationDays = table.Column<int>(type: "integer", nullable: true),
                    ManualBumpCreditAmount = table.Column<int>(type: "integer", nullable: true),
                    AutoBumpIntervalMinutes = table.Column<int>(type: "integer", nullable: true),
                    AutoBumpMaxCount = table.Column<int>(type: "integer", nullable: true),
                    EnablesVip = table.Column<bool>(type: "boolean", nullable: false),
                    EnablesPremium = table.Column<bool>(type: "boolean", nullable: false),
                    EnablesSearchBoost = table.Column<bool>(type: "boolean", nullable: false),
                    MakesFeatured = table.Column<bool>(type: "boolean", nullable: false),
                    HighlightsListing = table.Column<bool>(type: "boolean", nullable: false),
                    IsPopular = table.Column<bool>(type: "boolean", nullable: false),
                    IsRecommended = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    Notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedByUserId = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedByUserId = table.Column<int>(type: "integer", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedByUserId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PromotionPackagePlans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PromotionPackagePlans_PromotionPackages_PromotionPackageId",
                        column: x => x.PromotionPackageId,
                        principalTable: "PromotionPackages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            // Preserve every pre-Fix-1 flat package as a legacy plan. The
            // Development seed later archives its old flat products, while
            // non-development databases retain a lossless, referenceable plan.
            migrationBuilder.Sql("""
                INSERT INTO "PromotionPackagePlans"
                    ("PromotionPackageId", "Label", "Code", "Price", "CurrencyId", "DurationDays",
                     "ManualBumpCreditAmount", "AutoBumpIntervalMinutes", "AutoBumpMaxCount",
                     "EnablesVip", "EnablesPremium", "EnablesSearchBoost", "MakesFeatured",
                     "HighlightsListing", "IsPopular", "IsRecommended", "DisplayOrder", "IsActive",
                     "Notes", "CreatedAt", "IsDeleted")
                SELECT p."Id", p."Name", 'legacy_plan_' || p."Id", p."Price", p."CurrencyId", p."DurationDays",
                       p."ManualBumpCreditAmount", p."AutoBumpIntervalMinutes", p."AutoBumpMaxCount",
                       (p."EnablesVip" OR p."MakesVip"), p."EnablesPremium", p."EnablesSearchBoost",
                       p."MakesFeatured", p."HighlightsListing", FALSE, FALSE, 1, p."IsActive",
                       'Migrated from legacy flat PromotionPackage', NOW(), p."IsDeleted"
                FROM "PromotionPackages" p;

                UPDATE "PromotionPurchases" purchase
                SET "PromotionPackagePlanId" = plan."Id",
                    "PlanCodeSnapshot" = plan."Code",
                    "PlanLabelSnapshot" = plan."Label"
                FROM "PromotionPackagePlans" plan
                WHERE plan."PromotionPackageId" = purchase."PromotionPackageId";
                """);

            migrationBuilder.CreateIndex(
                name: "IX_PromotionPurchases_PromotionPackagePlanId",
                table: "PromotionPurchases",
                column: "PromotionPackagePlanId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionPackagePlans_Code",
                table: "PromotionPackagePlans",
                column: "Code",
                unique: true,
                filter: "\"IsDeleted\" = FALSE");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionPackagePlans_PromotionPackageId_DisplayOrder",
                table: "PromotionPackagePlans",
                columns: new[] { "PromotionPackageId", "DisplayOrder" });

            migrationBuilder.AddForeignKey(
                name: "FK_PromotionPurchases_PromotionPackagePlans_PromotionPackagePl~",
                table: "PromotionPurchases",
                column: "PromotionPackagePlanId",
                principalTable: "PromotionPackagePlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE \"ListingAutoBumpSubscriptions\" DROP CONSTRAINT IF EXISTS \"CK_AutoBump_Interval\"; ALTER TABLE \"ListingAutoBumpSubscriptions\" ADD CONSTRAINT \"CK_AutoBump_Interval\" CHECK (\"IntervalMinutes\" IN (30,60,120,240,480,1440));");
            migrationBuilder.DropForeignKey(
                name: "FK_PromotionPurchases_PromotionPackagePlans_PromotionPackagePl~",
                table: "PromotionPurchases");

            migrationBuilder.DropTable(
                name: "PromotionPackagePlans");

            migrationBuilder.DropIndex(
                name: "IX_PromotionPurchases_PromotionPackagePlanId",
                table: "PromotionPurchases");

            migrationBuilder.DropColumn(
                name: "PlanCodeSnapshot",
                table: "PromotionPurchases");

            migrationBuilder.DropColumn(
                name: "PlanLabelSnapshot",
                table: "PromotionPurchases");

            migrationBuilder.DropColumn(
                name: "PromotionPackagePlanId",
                table: "PromotionPurchases");
        }
    }
}
