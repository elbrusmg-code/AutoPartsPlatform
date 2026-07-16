using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AutoParts.Data.Migrations
{
    /// <inheritdoc />
    public partial class PromotionPro4AutoBumpCronEngine : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AutoBumpSubscriptionId",
                table: "PromotionBumpEvents",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WorkerRunId",
                table: "PromotionBumpEvents",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PromotionWorkerRuns",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    WorkerType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    StartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ClaimedCount = table.Column<int>(type: "integer", nullable: false),
                    SucceededCount = table.Column<int>(type: "integer", nullable: false),
                    SkippedCount = table.Column<int>(type: "integer", nullable: false),
                    FailedCount = table.Column<int>(type: "integer", nullable: false),
                    HostName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ErrorSummary = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PromotionWorkerRuns", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ListingAutoBumpSubscriptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ListingId = table.Column<int>(type: "integer", nullable: false),
                    SellerProfileId = table.Column<int>(type: "integer", nullable: false),
                    PromotionPackageId = table.Column<int>(type: "integer", nullable: true),
                    PromotionPurchaseId = table.Column<int>(type: "integer", nullable: true),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    StartsAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndsAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IntervalMinutes = table.Column<int>(type: "integer", nullable: false),
                    MaxBumpCount = table.Column<int>(type: "integer", nullable: false),
                    CompletedBumpCount = table.Column<int>(type: "integer", nullable: false),
                    NextRunAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastRunAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LastBumpEventId = table.Column<int>(type: "integer", nullable: true),
                    FailureCount = table.Column<int>(type: "integer", nullable: false),
                    LastError = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    LeaseToken = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    LeaseUntil = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LastWorkerRunId = table.Column<int>(type: "integer", nullable: true),
                    CancelledAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CancelReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedByUserId = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedByUserId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ListingAutoBumpSubscriptions", x => x.Id);
                    table.CheckConstraint("CK_AutoBump_Counts", "\"MaxBumpCount\" > 0 AND \"CompletedBumpCount\" >= 0");
                    table.CheckConstraint("CK_AutoBump_Dates", "\"EndsAt\" > \"StartsAt\"");
                    table.CheckConstraint("CK_AutoBump_Interval", "\"IntervalMinutes\" IN (30,60,120,240,480,1440)");
                    table.ForeignKey(
                        name: "FK_ListingAutoBumpSubscriptions_Listings_ListingId",
                        column: x => x.ListingId,
                        principalTable: "Listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ListingAutoBumpSubscriptions_PromotionBumpEvents_LastBumpEv~",
                        column: x => x.LastBumpEventId,
                        principalTable: "PromotionBumpEvents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ListingAutoBumpSubscriptions_PromotionPackages_PromotionPac~",
                        column: x => x.PromotionPackageId,
                        principalTable: "PromotionPackages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ListingAutoBumpSubscriptions_PromotionPurchases_PromotionPu~",
                        column: x => x.PromotionPurchaseId,
                        principalTable: "PromotionPurchases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ListingAutoBumpSubscriptions_PromotionWorkerRuns_LastWorker~",
                        column: x => x.LastWorkerRunId,
                        principalTable: "PromotionWorkerRuns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ListingAutoBumpSubscriptions_SellerProfiles_SellerProfileId",
                        column: x => x.SellerProfileId,
                        principalTable: "SellerProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PromotionBumpEvents_AutoBumpSubscriptionId",
                table: "PromotionBumpEvents",
                column: "AutoBumpSubscriptionId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionBumpEvents_WorkerRunId",
                table: "PromotionBumpEvents",
                column: "WorkerRunId");

            migrationBuilder.CreateIndex(
                name: "IX_ListingAutoBumpSubscriptions_LastBumpEventId",
                table: "ListingAutoBumpSubscriptions",
                column: "LastBumpEventId");

            migrationBuilder.CreateIndex(
                name: "IX_ListingAutoBumpSubscriptions_LastWorkerRunId",
                table: "ListingAutoBumpSubscriptions",
                column: "LastWorkerRunId");

            migrationBuilder.CreateIndex(
                name: "IX_ListingAutoBumpSubscriptions_ListingId",
                table: "ListingAutoBumpSubscriptions",
                column: "ListingId",
                unique: true,
                filter: "\"Status\" = 'Active'");

            migrationBuilder.CreateIndex(
                name: "IX_ListingAutoBumpSubscriptions_PromotionPackageId",
                table: "ListingAutoBumpSubscriptions",
                column: "PromotionPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_ListingAutoBumpSubscriptions_PromotionPurchaseId",
                table: "ListingAutoBumpSubscriptions",
                column: "PromotionPurchaseId");

            migrationBuilder.CreateIndex(
                name: "IX_ListingAutoBumpSubscriptions_SellerProfileId",
                table: "ListingAutoBumpSubscriptions",
                column: "SellerProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_ListingAutoBumpSubscriptions_Status_NextRunAt",
                table: "ListingAutoBumpSubscriptions",
                columns: new[] { "Status", "NextRunAt" });

            migrationBuilder.CreateIndex(
                name: "IX_PromotionWorkerRuns_WorkerType_StartedAt",
                table: "PromotionWorkerRuns",
                columns: new[] { "WorkerType", "StartedAt" });

            migrationBuilder.AddForeignKey(
                name: "FK_PromotionBumpEvents_ListingAutoBumpSubscriptions_AutoBumpSu~",
                table: "PromotionBumpEvents",
                column: "AutoBumpSubscriptionId",
                principalTable: "ListingAutoBumpSubscriptions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PromotionBumpEvents_PromotionWorkerRuns_WorkerRunId",
                table: "PromotionBumpEvents",
                column: "WorkerRunId",
                principalTable: "PromotionWorkerRuns",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PromotionBumpEvents_ListingAutoBumpSubscriptions_AutoBumpSu~",
                table: "PromotionBumpEvents");

            migrationBuilder.DropForeignKey(
                name: "FK_PromotionBumpEvents_PromotionWorkerRuns_WorkerRunId",
                table: "PromotionBumpEvents");

            migrationBuilder.DropTable(
                name: "ListingAutoBumpSubscriptions");

            migrationBuilder.DropTable(
                name: "PromotionWorkerRuns");

            migrationBuilder.DropIndex(
                name: "IX_PromotionBumpEvents_AutoBumpSubscriptionId",
                table: "PromotionBumpEvents");

            migrationBuilder.DropIndex(
                name: "IX_PromotionBumpEvents_WorkerRunId",
                table: "PromotionBumpEvents");

            migrationBuilder.DropColumn(
                name: "AutoBumpSubscriptionId",
                table: "PromotionBumpEvents");

            migrationBuilder.DropColumn(
                name: "WorkerRunId",
                table: "PromotionBumpEvents");
        }
    }
}
