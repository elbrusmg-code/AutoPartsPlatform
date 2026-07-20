using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AutoParts.Data.Migrations
{
    /// <inheritdoc />
    public partial class OEMCatalog1_InternalPartCodes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PartCodeCatalogItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PrimaryCode = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    NormalizedPrimaryCode = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    PartName = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    BrandName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    CategoryId = table.Column<int>(type: "integer", nullable: true),
                    SubCategoryId = table.Column<int>(type: "integer", nullable: true),
                    SourceType = table.Column<int>(type: "integer", nullable: false),
                    VerificationStatus = table.Column<int>(type: "integer", nullable: false),
                    ConfidenceScore = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    Notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_PartCodeCatalogItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PartCodeCatalogItems_PartCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "PartCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PartCodeCatalogItems_PartSubCategories_SubCategoryId",
                        column: x => x.SubCategoryId,
                        principalTable: "PartSubCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PartCodeAliases",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PartCodeCatalogItemId = table.Column<int>(type: "integer", nullable: false),
                    Code = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    NormalizedCode = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    AliasType = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_PartCodeAliases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PartCodeAliases_PartCodeCatalogItems_PartCodeCatalogItemId",
                        column: x => x.PartCodeCatalogItemId,
                        principalTable: "PartCodeCatalogItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PartCodeFitments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PartCodeCatalogItemId = table.Column<int>(type: "integer", nullable: false),
                    BrandId = table.Column<int>(type: "integer", nullable: true),
                    CarModelId = table.Column<int>(type: "integer", nullable: true),
                    CarGenerationId = table.Column<int>(type: "integer", nullable: true),
                    BodyCodeId = table.Column<int>(type: "integer", nullable: true),
                    EngineCodeId = table.Column<int>(type: "integer", nullable: true),
                    YearFrom = table.Column<int>(type: "integer", nullable: true),
                    YearTo = table.Column<int>(type: "integer", nullable: true),
                    Notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_PartCodeFitments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PartCodeFitments_BodyCodes_BodyCodeId",
                        column: x => x.BodyCodeId,
                        principalTable: "BodyCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PartCodeFitments_Brands_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PartCodeFitments_CarGenerations_CarGenerationId",
                        column: x => x.CarGenerationId,
                        principalTable: "CarGenerations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PartCodeFitments_CarModels_CarModelId",
                        column: x => x.CarModelId,
                        principalTable: "CarModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PartCodeFitments_EngineCodes_EngineCodeId",
                        column: x => x.EngineCodeId,
                        principalTable: "EngineCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PartCodeFitments_PartCodeCatalogItems_PartCodeCatalogItemId",
                        column: x => x.PartCodeCatalogItemId,
                        principalTable: "PartCodeCatalogItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PartCodeAliases_NormalizedCode",
                table: "PartCodeAliases",
                column: "NormalizedCode");

            migrationBuilder.CreateIndex(
                name: "IX_PartCodeAliases_PartCodeCatalogItemId_NormalizedCode",
                table: "PartCodeAliases",
                columns: new[] { "PartCodeCatalogItemId", "NormalizedCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartCodeCatalogItems_CategoryId",
                table: "PartCodeCatalogItems",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PartCodeCatalogItems_IsActive_VerificationStatus",
                table: "PartCodeCatalogItems",
                columns: new[] { "IsActive", "VerificationStatus" });

            migrationBuilder.CreateIndex(
                name: "IX_PartCodeCatalogItems_NormalizedPrimaryCode",
                table: "PartCodeCatalogItems",
                column: "NormalizedPrimaryCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartCodeCatalogItems_SubCategoryId",
                table: "PartCodeCatalogItems",
                column: "SubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PartCodeFitments_BodyCodeId",
                table: "PartCodeFitments",
                column: "BodyCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_PartCodeFitments_BrandId_CarModelId_CarGenerationId_BodyCod~",
                table: "PartCodeFitments",
                columns: new[] { "BrandId", "CarModelId", "CarGenerationId", "BodyCodeId", "EngineCodeId" });

            migrationBuilder.CreateIndex(
                name: "IX_PartCodeFitments_CarGenerationId",
                table: "PartCodeFitments",
                column: "CarGenerationId");

            migrationBuilder.CreateIndex(
                name: "IX_PartCodeFitments_CarModelId",
                table: "PartCodeFitments",
                column: "CarModelId");

            migrationBuilder.CreateIndex(
                name: "IX_PartCodeFitments_EngineCodeId",
                table: "PartCodeFitments",
                column: "EngineCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_PartCodeFitments_PartCodeCatalogItemId",
                table: "PartCodeFitments",
                column: "PartCodeCatalogItemId");

            migrationBuilder.Sql("""
                INSERT INTO "PartCodeCatalogItems"
                    ("PrimaryCode", "NormalizedPrimaryCode", "PartName", "BrandName", "SourceType", "VerificationStatus", "Notes", "IsActive", "CreatedAt", "IsDeleted")
                SELECT '11517586925', '11517586925', 'BMW E60/E61 N54 su nasosu', 'BMW', 1, 1,
                       'Demo daxili katalog datasıdır, rəsmi OEM təsdiqi deyil.', TRUE, NOW(), FALSE
                WHERE NOT EXISTS (SELECT 1 FROM "PartCodeCatalogItems" WHERE "NormalizedPrimaryCode" = '11517586925');

                INSERT INTO "PartCodeAliases"
                    ("PartCodeCatalogItemId", "Code", "NormalizedCode", "AliasType", "IsActive", "CreatedAt", "IsDeleted")
                SELECT item."Id", seed."Code", seed."NormalizedCode", seed."AliasType", TRUE, NOW(), FALSE
                FROM "PartCodeCatalogItems" item
                CROSS JOIN (VALUES
                    ('11517632426', '11517632426', 1),
                    ('PIERBURG-7.02851.20.0', 'PIERBURG702851200', 2),
                    ('WP-BMW-N54', 'WPBMWN54', 2)
                ) AS seed("Code", "NormalizedCode", "AliasType")
                WHERE item."NormalizedPrimaryCode" = '11517586925'
                  AND NOT EXISTS (SELECT 1 FROM "PartCodeAliases" a WHERE a."PartCodeCatalogItemId" = item."Id" AND a."NormalizedCode" = seed."NormalizedCode");

                INSERT INTO "PartCodeFitments"
                    ("PartCodeCatalogItemId", "BrandId", "CarModelId", "CarGenerationId", "BodyCodeId", "EngineCodeId", "YearFrom", "YearTo", "Notes", "IsActive", "CreatedAt", "IsDeleted")
                SELECT item."Id", brand."Id", model."Id", generation."Id", body."Id", engine."Id", generation."YearFrom", generation."YearTo",
                       'Demo BMW 5 Series ' || body."Code" || ' N54 uyğunluğu', TRUE, NOW(), FALSE
                FROM "PartCodeCatalogItems" item
                JOIN "Brands" brand ON brand."Name" = 'BMW'
                JOIN "CarModels" model ON model."BrandId" = brand."Id" AND model."Name" = '5 Series'
                JOIN "CarGenerations" generation ON generation."CarModelId" = model."Id" AND generation."Name" = 'E60/E61'
                JOIN "BodyCodes" body ON body."CarGenerationId" = generation."Id" AND body."Code" IN ('E60', 'E61')
                JOIN "EngineCodes" engine ON engine."CarModelId" = model."Id" AND engine."Code" = 'N54'
                WHERE item."NormalizedPrimaryCode" = '11517586925'
                  AND NOT EXISTS (SELECT 1 FROM "PartCodeFitments" f WHERE f."PartCodeCatalogItemId" = item."Id" AND f."BodyCodeId" = body."Id" AND f."EngineCodeId" = engine."Id");
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PartCodeAliases");

            migrationBuilder.DropTable(
                name: "PartCodeFitments");

            migrationBuilder.DropTable(
                name: "PartCodeCatalogItems");
        }
    }
}
