using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AutoParts.Data.Migrations
{
    /// <inheritdoc />
    public partial class PromotionFix3IndividualAutoBumpOwnership : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "SellerProfileId",
                table: "ListingAutoBumpSubscriptions",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<int>(
                name: "OwnerUserId",
                table: "ListingAutoBumpSubscriptions",
                type: "integer",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE "ListingAutoBumpSubscriptions" AS subscription
                SET "OwnerUserId" = listing."OwnerUserId"
                FROM "Listings" AS listing
                WHERE listing."Id" = subscription."ListingId"
                  AND subscription."OwnerUserId" IS NULL;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_ListingAutoBumpSubscriptions_OwnerUserId",
                table: "ListingAutoBumpSubscriptions",
                column: "OwnerUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ListingAutoBumpSubscriptions_OwnerUserId",
                table: "ListingAutoBumpSubscriptions");

            migrationBuilder.DropColumn(
                name: "OwnerUserId",
                table: "ListingAutoBumpSubscriptions");

            migrationBuilder.AlterColumn<int>(
                name: "SellerProfileId",
                table: "ListingAutoBumpSubscriptions",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);
        }
    }
}
