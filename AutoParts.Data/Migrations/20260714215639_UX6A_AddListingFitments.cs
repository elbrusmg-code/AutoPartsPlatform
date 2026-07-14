using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AutoParts.Data.Migrations
{
    /// <inheritdoc />
    public partial class UX6A_AddListingFitments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ListingFitments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ListingId = table.Column<int>(type: "integer", nullable: false),
                    BrandId = table.Column<int>(type: "integer", nullable: true),
                    CarModelId = table.Column<int>(type: "integer", nullable: true),
                    CarGenerationId = table.Column<int>(type: "integer", nullable: true),
                    BodyCodeId = table.Column<int>(type: "integer", nullable: true),
                    EngineCodeId = table.Column<int>(type: "integer", nullable: true),
                    YearFrom = table.Column<int>(type: "integer", nullable: true),
                    YearTo = table.Column<int>(type: "integer", nullable: true),
                    IsPrimary = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedByUserId = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedByUserId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ListingFitments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ListingFitments_BodyCodes_BodyCodeId",
                        column: x => x.BodyCodeId,
                        principalTable: "BodyCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ListingFitments_Brands_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ListingFitments_CarGenerations_CarGenerationId",
                        column: x => x.CarGenerationId,
                        principalTable: "CarGenerations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ListingFitments_CarModels_CarModelId",
                        column: x => x.CarModelId,
                        principalTable: "CarModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ListingFitments_EngineCodes_EngineCodeId",
                        column: x => x.EngineCodeId,
                        principalTable: "EngineCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ListingFitments_Listings_ListingId",
                        column: x => x.ListingId,
                        principalTable: "Listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ListingFitments_BodyCodeId",
                table: "ListingFitments",
                column: "BodyCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_ListingFitments_BrandId",
                table: "ListingFitments",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_ListingFitments_CarGenerationId",
                table: "ListingFitments",
                column: "CarGenerationId");

            migrationBuilder.CreateIndex(
                name: "IX_ListingFitments_CarModelId",
                table: "ListingFitments",
                column: "CarModelId");

            migrationBuilder.CreateIndex(
                name: "IX_ListingFitments_EngineCodeId",
                table: "ListingFitments",
                column: "EngineCodeId");

            migrationBuilder.CreateIndex(
                name: "UX_ListingFitments_PrimaryListingId",
                table: "ListingFitments",
                column: "ListingId",
                unique: true,
                filter: "\"IsPrimary\" = TRUE");

            migrationBuilder.Sql(
                """
                INSERT INTO "ListingFitments"
                    ("ListingId", "BrandId", "CarModelId", "CarGenerationId", "BodyCodeId", "EngineCodeId",
                     "YearFrom", "YearTo", "IsPrimary", "CreatedAt", "CreatedByUserId", "UpdatedAt", "UpdatedByUserId")
                SELECT
                    listing."Id", listing."BrandId", listing."CarModelId", listing."CarGenerationId",
                    listing."BodyCodeId", listing."EngineCodeId", listing."YearFrom", listing."YearTo",
                    TRUE, listing."CreatedAt", listing."CreatedByUserId", listing."UpdatedAt", listing."UpdatedByUserId"
                FROM "Listings" AS listing
                WHERE
                    (listing."BrandId" IS NOT NULL OR listing."CarModelId" IS NOT NULL OR
                     listing."CarGenerationId" IS NOT NULL OR listing."BodyCodeId" IS NOT NULL OR
                     listing."EngineCodeId" IS NOT NULL OR listing."YearFrom" IS NOT NULL OR
                     listing."YearTo" IS NOT NULL)
                    AND NOT EXISTS (
                        SELECT 1 FROM "ListingFitments" AS fitment
                        WHERE fitment."ListingId" = listing."Id");
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ListingFitments");
        }
    }
}
