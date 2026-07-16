using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AutoParts.Data.Migrations
{
    /// <inheritdoc />
    public partial class PromotionPro3ManualBumpCredits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LastBumpedAt",
                table: "Listings",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PromotionBumpEvents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ListingId = table.Column<int>(type: "integer", nullable: false),
                    PromotionCreditAccountId = table.Column<int>(type: "integer", nullable: true),
                    PromotionCreditLedgerEntryId = table.Column<int>(type: "integer", nullable: true),
                    PromotionPurchaseId = table.Column<int>(type: "integer", nullable: true),
                    Source = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    BumpedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PreviousLastBumpedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    NewLastBumpedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IdempotencyKey = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    ActorUserId = table.Column<int>(type: "integer", nullable: true),
                    SellerProfileId = table.Column<int>(type: "integer", nullable: true),
                    Outcome = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PromotionBumpEvents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PromotionBumpEvents_Listings_ListingId",
                        column: x => x.ListingId,
                        principalTable: "Listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PromotionBumpEvents_PromotionCreditAccounts_PromotionCredit~",
                        column: x => x.PromotionCreditAccountId,
                        principalTable: "PromotionCreditAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PromotionBumpEvents_PromotionCreditLedgerEntries_PromotionC~",
                        column: x => x.PromotionCreditLedgerEntryId,
                        principalTable: "PromotionCreditLedgerEntries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PromotionBumpEvents_PromotionPurchases_PromotionPurchaseId",
                        column: x => x.PromotionPurchaseId,
                        principalTable: "PromotionPurchases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Listings_LastBumpedAt",
                table: "Listings",
                column: "LastBumpedAt");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionBumpEvents_BumpedAt",
                table: "PromotionBumpEvents",
                column: "BumpedAt");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionBumpEvents_IdempotencyKey",
                table: "PromotionBumpEvents",
                column: "IdempotencyKey",
                unique: true,
                filter: "\"IdempotencyKey\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionBumpEvents_ListingId",
                table: "PromotionBumpEvents",
                column: "ListingId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionBumpEvents_PromotionCreditAccountId",
                table: "PromotionBumpEvents",
                column: "PromotionCreditAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionBumpEvents_PromotionCreditLedgerEntryId",
                table: "PromotionBumpEvents",
                column: "PromotionCreditLedgerEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionBumpEvents_PromotionPurchaseId",
                table: "PromotionBumpEvents",
                column: "PromotionPurchaseId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionBumpEvents_Source",
                table: "PromotionBumpEvents",
                column: "Source");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PromotionBumpEvents");

            migrationBuilder.DropIndex(
                name: "IX_Listings_LastBumpedAt",
                table: "Listings");

            migrationBuilder.DropColumn(
                name: "LastBumpedAt",
                table: "Listings");
        }
    }
}
