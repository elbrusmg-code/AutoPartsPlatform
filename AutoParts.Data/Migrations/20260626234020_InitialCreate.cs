using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AutoParts.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AdminActionLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AdminUserId = table.Column<int>(type: "integer", nullable: true),
                    ActionCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    TargetEntityName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    TargetEntityId = table.Column<int>(type: "integer", nullable: true),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    IpAddress = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    UserAgent = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdminActionLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AdPlacements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Platform = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Width = table.Column<int>(type: "integer", nullable: true),
                    Height = table.Column<int>(type: "integer", nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_AdPlacements", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AppUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FullName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    Email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    IsEmailVerified = table.Column<bool>(type: "boolean", nullable: false),
                    PhoneNumber = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    NormalizedPhoneNumber = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    IsPhoneVerified = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    PasswordSalt = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Role = table.Column<int>(type: "integer", nullable: false),
                    AuthProviderType = table.Column<int>(type: "integer", nullable: false),
                    AvatarUrl = table.Column<string>(type: "character varying(700)", maxLength: 700, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsBanned = table.Column<bool>(type: "boolean", nullable: false),
                    BanReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    BannedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    BannedByUserId = table.Column<int>(type: "integer", nullable: true),
                    LastLoginAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LastLoginIpAddress = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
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
                    table.PrimaryKey("PK_AppUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: true),
                    EntityName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    EntityId = table.Column<int>(type: "integer", nullable: true),
                    ActionCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    OldValuesJson = table.Column<string>(type: "text", nullable: true),
                    NewValuesJson = table.Column<string>(type: "text", nullable: true),
                    ChangedColumns = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    IpAddress = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    UserAgent = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BlockedKeywords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Keyword = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    NormalizedKeyword = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    ScopeCode = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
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
                    table.PrimaryKey("PK_BlockedKeywords", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Brands",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Slug = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    LogoUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CountryName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_Brands", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Slug = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_Cities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConversationStatusTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsSystem = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_ConversationStatusTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Currencies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Symbol = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    IsDefault = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_Currencies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Languages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    IsDefault = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_Languages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MessageTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    AllowsBody = table.Column<bool>(type: "boolean", nullable: false),
                    AllowsAttachments = table.Column<bool>(type: "boolean", nullable: false),
                    IsSystem = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_MessageTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OemNumbers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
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
                    table.PrimaryKey("PK_OemNumbers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PartCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Slug = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    IconUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_PartCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PaymentProviders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Supports3DSecure = table.Column<bool>(type: "boolean", nullable: false),
                    IsManual = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_PaymentProviders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PromotionPackages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    TargetType = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    CurrencyId = table.Column<int>(type: "integer", nullable: false),
                    DurationDays = table.Column<int>(type: "integer", nullable: false),
                    MakesVip = table.Column<bool>(type: "boolean", nullable: false),
                    MakesFeatured = table.Column<bool>(type: "boolean", nullable: false),
                    MovesToTop = table.Column<bool>(type: "boolean", nullable: false),
                    HighlightsListing = table.Column<bool>(type: "boolean", nullable: false),
                    ListingLimit = table.Column<int>(type: "integer", nullable: true),
                    AllowsStatistics = table.Column<bool>(type: "boolean", nullable: false),
                    AllowsPartRequestOffers = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_PromotionPackages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReportReasonTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_ReportReasonTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SellerProfileTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    IconUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_SellerProfileTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StaticContents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    Slug = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    Body = table.Column<string>(type: "text", nullable: true),
                    IsPublished = table.Column<bool>(type: "boolean", nullable: false),
                    IsSystem = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_StaticContents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SystemSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Key = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true),
                    ValueType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    GroupName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    IsPublic = table.Column<bool>(type: "boolean", nullable: false),
                    IsEditable = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_SystemSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AdCampaigns",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AdPlacementId = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    ImageUrl = table.Column<string>(type: "character varying(700)", maxLength: 700, nullable: true),
                    MobileImageUrl = table.Column<string>(type: "character varying(700)", maxLength: 700, nullable: true),
                    TargetUrl = table.Column<string>(type: "character varying(700)", maxLength: 700, nullable: true),
                    StartsAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndsAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Priority = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    ViewCount = table.Column<int>(type: "integer", nullable: false),
                    ClickCount = table.Column<int>(type: "integer", nullable: false),
                    SellerProfileId = table.Column<int>(type: "integer", nullable: true),
                    PaymentTransactionId = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("PK_AdCampaigns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdCampaigns_AdPlacements_AdPlacementId",
                        column: x => x.AdPlacementId,
                        principalTable: "AdPlacements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AppUserId = table.Column<int>(type: "integer", nullable: false),
                    TokenHash = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedByIp = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    RevokedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RevokedByIp = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ReplacedByTokenHash = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_AppUsers_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "AppUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserActivityLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AppUserId = table.Column<int>(type: "integer", nullable: true),
                    ActionCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    IpAddress = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    UserAgent = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserActivityLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserActivityLogs_AppUsers_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "AppUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserLoginProviders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AppUserId = table.Column<int>(type: "integer", nullable: false),
                    ProviderType = table.Column<int>(type: "integer", nullable: false),
                    ProviderUserId = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    ProviderName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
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
                    table.PrimaryKey("PK_UserLoginProviders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserLoginProviders_AppUsers_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "AppUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserOtpCodes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AppUserId = table.Column<int>(type: "integer", nullable: true),
                    PhoneNumber = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    ProviderType = table.Column<int>(type: "integer", nullable: false),
                    CodeHash = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UsedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AttemptCount = table.Column<int>(type: "integer", nullable: false),
                    IpAddress = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserOtpCodes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserOtpCodes_AppUsers_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "AppUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CarModels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BrandId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Slug = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    DisplayName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_CarModels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CarModels_Brands_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EntityTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    LanguageId = table.Column<int>(type: "integer", nullable: false),
                    EntityName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    EntityId = table.Column<int>(type: "integer", nullable: false),
                    FieldName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Value = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("PK_EntityTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EntityTranslations_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SeoMetadata",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    LanguageId = table.Column<int>(type: "integer", nullable: true),
                    PageCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    EntityName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    EntityId = table.Column<int>(type: "integer", nullable: true),
                    Title = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Keywords = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    OgTitle = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    OgDescription = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    OgImageUrl = table.Column<string>(type: "character varying(700)", maxLength: 700, nullable: true),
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
                    table.PrimaryKey("PK_SeoMetadata", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SeoMetadata_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AlternativePartNumbers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OemNumberId = table.Column<int>(type: "integer", nullable: true),
                    Number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    SourceName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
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
                    table.PrimaryKey("PK_AlternativePartNumbers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AlternativePartNumbers_OemNumbers_OemNumberId",
                        column: x => x.OemNumberId,
                        principalTable: "OemNumbers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PartSubCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PartCategoryId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Slug = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    IconUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_PartSubCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PartSubCategories_PartCategories_PartCategoryId",
                        column: x => x.PartCategoryId,
                        principalTable: "PartCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PaymentTransactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PaymentProviderId = table.Column<int>(type: "integer", nullable: false),
                    TransactionNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    PurposeType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ListingPromotionId = table.Column<int>(type: "integer", nullable: true),
                    SellerSubscriptionId = table.Column<int>(type: "integer", nullable: true),
                    AdCampaignId = table.Column<int>(type: "integer", nullable: true),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    CurrencyId = table.Column<int>(type: "integer", nullable: false),
                    StatusCode = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    ProviderReference = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ProviderResponseRaw = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<int>(type: "integer", nullable: true),
                    PaidAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FailedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FailureReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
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
                    table.PrimaryKey("PK_PaymentTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentTransactions_PaymentProviders_PaymentProviderId",
                        column: x => x.PaymentProviderId,
                        principalTable: "PaymentProviders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ReporterUserId = table.Column<int>(type: "integer", nullable: true),
                    ReporterName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    ReporterPhoneNumber = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    ReporterEmail = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    ReportReasonTypeId = table.Column<int>(type: "integer", nullable: false),
                    TargetEntityName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    TargetEntityId = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "character varying(3000)", maxLength: 3000, nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ReviewedByUserId = table.Column<int>(type: "integer", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ReviewNote = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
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
                    table.PrimaryKey("PK_Reports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reports_ReportReasonTypes_ReportReasonTypeId",
                        column: x => x.ReportReasonTypeId,
                        principalTable: "ReportReasonTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SellerProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OwnerUserId = table.Column<int>(type: "integer", nullable: true),
                    SellerProfileTypeId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Slug = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    Description = table.Column<string>(type: "character varying(3000)", maxLength: 3000, nullable: true),
                    LogoUrl = table.Column<string>(type: "character varying(700)", maxLength: 700, nullable: true),
                    CoverImageUrl = table.Column<string>(type: "character varying(700)", maxLength: 700, nullable: true),
                    PhoneNumber = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    WhatsAppNumber = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    WebsiteUrl = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    InstagramUrl = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    FacebookUrl = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    TikTokUrl = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    CityId = table.Column<int>(type: "integer", nullable: true),
                    AddressLine = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Latitude = table.Column<decimal>(type: "numeric(18,8)", precision: 18, scale: 8, nullable: true),
                    Longitude = table.Column<decimal>(type: "numeric(18,8)", precision: 18, scale: 8, nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    IsVerified = table.Column<bool>(type: "boolean", nullable: false),
                    IsPremium = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    ApprovedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ApprovedByUserId = table.Column<int>(type: "integer", nullable: true),
                    RejectedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RejectedByUserId = table.Column<int>(type: "integer", nullable: true),
                    RejectionReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ViewCount = table.Column<int>(type: "integer", nullable: false),
                    WhatsAppClickCount = table.Column<int>(type: "integer", nullable: false),
                    PhoneClickCount = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_SellerProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SellerProfiles_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SellerProfiles_SellerProfileTypes_SellerProfileTypeId",
                        column: x => x.SellerProfileTypeId,
                        principalTable: "SellerProfileTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StaticContentTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    StaticContentId = table.Column<int>(type: "integer", nullable: false),
                    LanguageId = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    Slug = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    Body = table.Column<string>(type: "text", nullable: true),
                    SeoTitle = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    SeoDescription = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsPublished = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_StaticContentTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StaticContentTranslations_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StaticContentTranslations_StaticContents_StaticContentId",
                        column: x => x.StaticContentId,
                        principalTable: "StaticContents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CarGenerations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CarModelId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    MainCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    YearFrom = table.Column<int>(type: "integer", nullable: true),
                    YearTo = table.Column<int>(type: "integer", nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_CarGenerations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CarGenerations_CarModels_CarModelId",
                        column: x => x.CarModelId,
                        principalTable: "CarModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PartAliases",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PartCategoryId = table.Column<int>(type: "integer", nullable: true),
                    PartSubCategoryId = table.Column<int>(type: "integer", nullable: true),
                    Keyword = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    NormalizedKeyword = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    LanguageCode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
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
                    table.PrimaryKey("PK_PartAliases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PartAliases_PartCategories_PartCategoryId",
                        column: x => x.PartCategoryId,
                        principalTable: "PartCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PartAliases_PartSubCategories_PartSubCategoryId",
                        column: x => x.PartSubCategoryId,
                        principalTable: "PartSubCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReportStatusHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ReportId = table.Column<int>(type: "integer", nullable: false),
                    OldStatus = table.Column<int>(type: "integer", nullable: false),
                    NewStatus = table.Column<int>(type: "integer", nullable: false),
                    Reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ChangedByUserId = table.Column<int>(type: "integer", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportStatusHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportStatusHistories_Reports_ReportId",
                        column: x => x.ReportId,
                        principalTable: "Reports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SellerBranches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SellerProfileId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    CityId = table.Column<int>(type: "integer", nullable: true),
                    AddressLine = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    PhoneNumber = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    WhatsAppNumber = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Latitude = table.Column<decimal>(type: "numeric(18,8)", precision: 18, scale: 8, nullable: true),
                    Longitude = table.Column<decimal>(type: "numeric(18,8)", precision: 18, scale: 8, nullable: true),
                    IsMain = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_SellerBranches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SellerBranches_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SellerBranches_SellerProfiles_SellerProfileId",
                        column: x => x.SellerProfileId,
                        principalTable: "SellerProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SellerBrands",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SellerProfileId = table.Column<int>(type: "integer", nullable: false),
                    BrandId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SellerBrands", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SellerBrands_Brands_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SellerBrands_SellerProfiles_SellerProfileId",
                        column: x => x.SellerProfileId,
                        principalTable: "SellerProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SellerProfileStatusHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SellerProfileId = table.Column<int>(type: "integer", nullable: false),
                    OldStatus = table.Column<int>(type: "integer", nullable: false),
                    NewStatus = table.Column<int>(type: "integer", nullable: false),
                    Reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ChangedByUserId = table.Column<int>(type: "integer", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SellerProfileStatusHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SellerProfileStatusHistories_SellerProfiles_SellerProfileId",
                        column: x => x.SellerProfileId,
                        principalTable: "SellerProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SellerSubscriptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SellerProfileId = table.Column<int>(type: "integer", nullable: false),
                    PromotionPackageId = table.Column<int>(type: "integer", nullable: false),
                    StartsAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndsAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    AutoRenew = table.Column<bool>(type: "boolean", nullable: false),
                    PaymentTransactionId = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("PK_SellerSubscriptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SellerSubscriptions_PromotionPackages_PromotionPackageId",
                        column: x => x.PromotionPackageId,
                        principalTable: "PromotionPackages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SellerSubscriptions_SellerProfiles_SellerProfileId",
                        column: x => x.SellerProfileId,
                        principalTable: "SellerProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SellerWorkingHours",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SellerProfileId = table.Column<int>(type: "integer", nullable: false),
                    DayOfWeek = table.Column<int>(type: "integer", nullable: false),
                    OpensAt = table.Column<TimeSpan>(type: "interval", nullable: true),
                    ClosesAt = table.Column<TimeSpan>(type: "interval", nullable: true),
                    IsClosed = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_SellerWorkingHours", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SellerWorkingHours_SellerProfiles_SellerProfileId",
                        column: x => x.SellerProfileId,
                        principalTable: "SellerProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BodyCodes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CarModelId = table.Column<int>(type: "integer", nullable: false),
                    CarGenerationId = table.Column<int>(type: "integer", nullable: true),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    BodyTypeName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    YearFrom = table.Column<int>(type: "integer", nullable: true),
                    YearTo = table.Column<int>(type: "integer", nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_BodyCodes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BodyCodes_CarGenerations_CarGenerationId",
                        column: x => x.CarGenerationId,
                        principalTable: "CarGenerations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BodyCodes_CarModels_CarModelId",
                        column: x => x.CarModelId,
                        principalTable: "CarModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EngineCodes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CarModelId = table.Column<int>(type: "integer", nullable: false),
                    CarGenerationId = table.Column<int>(type: "integer", nullable: true),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    FuelTypeName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Displacement = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    YearFrom = table.Column<int>(type: "integer", nullable: true),
                    YearTo = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("PK_EngineCodes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EngineCodes_CarGenerations_CarGenerationId",
                        column: x => x.CarGenerationId,
                        principalTable: "CarGenerations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EngineCodes_CarModels_CarModelId",
                        column: x => x.CarModelId,
                        principalTable: "CarModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Listings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OwnerUserId = table.Column<int>(type: "integer", nullable: true),
                    SellerProfileId = table.Column<int>(type: "integer", nullable: true),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Slug = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    Description = table.Column<string>(type: "character varying(5000)", maxLength: 5000, nullable: true),
                    Price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    CurrencyId = table.Column<int>(type: "integer", nullable: false),
                    CityId = table.Column<int>(type: "integer", nullable: true),
                    PartCategoryId = table.Column<int>(type: "integer", nullable: true),
                    PartSubCategoryId = table.Column<int>(type: "integer", nullable: true),
                    BrandId = table.Column<int>(type: "integer", nullable: true),
                    CarModelId = table.Column<int>(type: "integer", nullable: true),
                    CarGenerationId = table.Column<int>(type: "integer", nullable: true),
                    BodyCodeId = table.Column<int>(type: "integer", nullable: true),
                    EngineCodeId = table.Column<int>(type: "integer", nullable: true),
                    YearFrom = table.Column<int>(type: "integer", nullable: true),
                    YearTo = table.Column<int>(type: "integer", nullable: true),
                    ConditionName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    OemCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    AlternativeCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    IsGuestListing = table.Column<bool>(type: "boolean", nullable: false),
                    IsNegotiable = table.Column<bool>(type: "boolean", nullable: false),
                    IsFeatured = table.Column<bool>(type: "boolean", nullable: false),
                    IsVip = table.Column<bool>(type: "boolean", nullable: false),
                    ViewCount = table.Column<int>(type: "integer", nullable: false),
                    WhatsAppClickCount = table.Column<int>(type: "integer", nullable: false),
                    PhoneClickCount = table.Column<int>(type: "integer", nullable: false),
                    ApprovedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ApprovedByUserId = table.Column<int>(type: "integer", nullable: true),
                    RejectedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RejectedByUserId = table.Column<int>(type: "integer", nullable: true),
                    RejectionReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("PK_Listings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Listings_BodyCodes_BodyCodeId",
                        column: x => x.BodyCodeId,
                        principalTable: "BodyCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Listings_Brands_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Listings_CarGenerations_CarGenerationId",
                        column: x => x.CarGenerationId,
                        principalTable: "CarGenerations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Listings_CarModels_CarModelId",
                        column: x => x.CarModelId,
                        principalTable: "CarModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Listings_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Listings_Currencies_CurrencyId",
                        column: x => x.CurrencyId,
                        principalTable: "Currencies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Listings_EngineCodes_EngineCodeId",
                        column: x => x.EngineCodeId,
                        principalTable: "EngineCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Listings_PartCategories_PartCategoryId",
                        column: x => x.PartCategoryId,
                        principalTable: "PartCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Listings_PartSubCategories_PartSubCategoryId",
                        column: x => x.PartSubCategoryId,
                        principalTable: "PartSubCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Listings_SellerProfiles_SellerProfileId",
                        column: x => x.SellerProfileId,
                        principalTable: "SellerProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PartCompatibilities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PartCategoryId = table.Column<int>(type: "integer", nullable: true),
                    PartSubCategoryId = table.Column<int>(type: "integer", nullable: true),
                    BrandId = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_PartCompatibilities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PartCompatibilities_BodyCodes_BodyCodeId",
                        column: x => x.BodyCodeId,
                        principalTable: "BodyCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PartCompatibilities_Brands_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PartCompatibilities_CarGenerations_CarGenerationId",
                        column: x => x.CarGenerationId,
                        principalTable: "CarGenerations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PartCompatibilities_CarModels_CarModelId",
                        column: x => x.CarModelId,
                        principalTable: "CarModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PartCompatibilities_EngineCodes_EngineCodeId",
                        column: x => x.EngineCodeId,
                        principalTable: "EngineCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PartCompatibilities_PartCategories_PartCategoryId",
                        column: x => x.PartCategoryId,
                        principalTable: "PartCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PartCompatibilities_PartSubCategories_PartSubCategoryId",
                        column: x => x.PartSubCategoryId,
                        principalTable: "PartSubCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PartRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: true),
                    ContactName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    PhoneNumber = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    WhatsAppNumber = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    CityId = table.Column<int>(type: "integer", nullable: true),
                    BrandId = table.Column<int>(type: "integer", nullable: true),
                    CarModelId = table.Column<int>(type: "integer", nullable: true),
                    CarGenerationId = table.Column<int>(type: "integer", nullable: true),
                    BodyCodeId = table.Column<int>(type: "integer", nullable: true),
                    EngineCodeId = table.Column<int>(type: "integer", nullable: true),
                    VehicleYear = table.Column<int>(type: "integer", nullable: true),
                    PartCategoryId = table.Column<int>(type: "integer", nullable: true),
                    PartSubCategoryId = table.Column<int>(type: "integer", nullable: true),
                    PartName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(3000)", maxLength: 3000, nullable: true),
                    OemCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    AlternativeCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    PreferredConditionName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    MaxBudget = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    CurrencyId = table.Column<int>(type: "integer", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsGuestRequest = table.Column<bool>(type: "boolean", nullable: false),
                    AllowWhatsAppContact = table.Column<bool>(type: "boolean", nullable: false),
                    AllowPhoneContact = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_PartRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PartRequests_BodyCodes_BodyCodeId",
                        column: x => x.BodyCodeId,
                        principalTable: "BodyCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PartRequests_Brands_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PartRequests_CarGenerations_CarGenerationId",
                        column: x => x.CarGenerationId,
                        principalTable: "CarGenerations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PartRequests_CarModels_CarModelId",
                        column: x => x.CarModelId,
                        principalTable: "CarModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PartRequests_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PartRequests_Currencies_CurrencyId",
                        column: x => x.CurrencyId,
                        principalTable: "Currencies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PartRequests_EngineCodes_EngineCodeId",
                        column: x => x.EngineCodeId,
                        principalTable: "EngineCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PartRequests_PartCategories_PartCategoryId",
                        column: x => x.PartCategoryId,
                        principalTable: "PartCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PartRequests_PartSubCategories_PartSubCategoryId",
                        column: x => x.PartSubCategoryId,
                        principalTable: "PartSubCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ListingContacts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ListingId = table.Column<int>(type: "integer", nullable: false),
                    ContactName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    PhoneNumber = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    WhatsAppNumber = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    ShowPhoneNumber = table.Column<bool>(type: "boolean", nullable: false),
                    AllowWhatsApp = table.Column<bool>(type: "boolean", nullable: false),
                    AllowInternalMessages = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_ListingContacts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ListingContacts_Listings_ListingId",
                        column: x => x.ListingId,
                        principalTable: "Listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ListingFavorites",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ListingId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ListingFavorites", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ListingFavorites_Listings_ListingId",
                        column: x => x.ListingId,
                        principalTable: "Listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ListingImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ListingId = table.Column<int>(type: "integer", nullable: false),
                    Url = table.Column<string>(type: "character varying(700)", maxLength: 700, nullable: false),
                    PublicId = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    AltText = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    IsMain = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_ListingImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ListingImages_Listings_ListingId",
                        column: x => x.ListingId,
                        principalTable: "Listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ListingPromotions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ListingId = table.Column<int>(type: "integer", nullable: false),
                    PromotionPackageId = table.Column<int>(type: "integer", nullable: false),
                    StartsAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndsAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    PaymentTransactionId = table.Column<int>(type: "integer", nullable: true),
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
                    table.PrimaryKey("PK_ListingPromotions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ListingPromotions_Listings_ListingId",
                        column: x => x.ListingId,
                        principalTable: "Listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ListingPromotions_PromotionPackages_PromotionPackageId",
                        column: x => x.PromotionPackageId,
                        principalTable: "PromotionPackages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ListingStatusHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ListingId = table.Column<int>(type: "integer", nullable: false),
                    OldStatus = table.Column<int>(type: "integer", nullable: false),
                    NewStatus = table.Column<int>(type: "integer", nullable: false),
                    Reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ChangedByUserId = table.Column<int>(type: "integer", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ListingStatusHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ListingStatusHistories_Listings_ListingId",
                        column: x => x.ListingId,
                        principalTable: "Listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ListingViews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ListingId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: true),
                    IpAddress = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    UserAgent = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ViewedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ListingViews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ListingViews_Listings_ListingId",
                        column: x => x.ListingId,
                        principalTable: "Listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PartRequestImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PartRequestId = table.Column<int>(type: "integer", nullable: false),
                    Url = table.Column<string>(type: "character varying(700)", maxLength: 700, nullable: false),
                    PublicId = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    AltText = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    IsMain = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_PartRequestImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PartRequestImages_PartRequests_PartRequestId",
                        column: x => x.PartRequestId,
                        principalTable: "PartRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PartRequestStatusHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PartRequestId = table.Column<int>(type: "integer", nullable: false),
                    OldStatus = table.Column<int>(type: "integer", nullable: false),
                    NewStatus = table.Column<int>(type: "integer", nullable: false),
                    Reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ChangedByUserId = table.Column<int>(type: "integer", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartRequestStatusHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PartRequestStatusHistories_PartRequests_PartRequestId",
                        column: x => x.PartRequestId,
                        principalTable: "PartRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SellerOffers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PartRequestId = table.Column<int>(type: "integer", nullable: false),
                    SellerProfileId = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(3000)", maxLength: 3000, nullable: true),
                    Price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    CurrencyId = table.Column<int>(type: "integer", nullable: false),
                    ConditionName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    OemCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    AlternativeCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    IsAvailableNow = table.Column<bool>(type: "boolean", nullable: false),
                    HasWarranty = table.Column<bool>(type: "boolean", nullable: false),
                    WarrantyNote = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CanDeliver = table.Column<bool>(type: "boolean", nullable: false),
                    DeliveryNote = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("PK_SellerOffers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SellerOffers_Currencies_CurrencyId",
                        column: x => x.CurrencyId,
                        principalTable: "Currencies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SellerOffers_PartRequests_PartRequestId",
                        column: x => x.PartRequestId,
                        principalTable: "PartRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SellerOffers_SellerProfiles_SellerProfileId",
                        column: x => x.SellerProfileId,
                        principalTable: "SellerProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Conversations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BuyerUserId = table.Column<int>(type: "integer", nullable: false),
                    SellerUserId = table.Column<int>(type: "integer", nullable: true),
                    SellerProfileId = table.Column<int>(type: "integer", nullable: true),
                    ListingId = table.Column<int>(type: "integer", nullable: true),
                    PartRequestId = table.Column<int>(type: "integer", nullable: true),
                    SellerOfferId = table.Column<int>(type: "integer", nullable: true),
                    ConversationStatusTypeId = table.Column<int>(type: "integer", nullable: false),
                    Subject = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    LastMessageAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LastMessagePreview = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsBuyerArchived = table.Column<bool>(type: "boolean", nullable: false),
                    IsSellerArchived = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_Conversations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Conversations_ConversationStatusTypes_ConversationStatusTyp~",
                        column: x => x.ConversationStatusTypeId,
                        principalTable: "ConversationStatusTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Conversations_Listings_ListingId",
                        column: x => x.ListingId,
                        principalTable: "Listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Conversations_PartRequests_PartRequestId",
                        column: x => x.PartRequestId,
                        principalTable: "PartRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Conversations_SellerOffers_SellerOfferId",
                        column: x => x.SellerOfferId,
                        principalTable: "SellerOffers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Conversations_SellerProfiles_SellerProfileId",
                        column: x => x.SellerProfileId,
                        principalTable: "SellerProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SellerOfferImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SellerOfferId = table.Column<int>(type: "integer", nullable: false),
                    Url = table.Column<string>(type: "character varying(700)", maxLength: 700, nullable: false),
                    PublicId = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    AltText = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    IsMain = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_SellerOfferImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SellerOfferImages_SellerOffers_SellerOfferId",
                        column: x => x.SellerOfferId,
                        principalTable: "SellerOffers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConversationParticipants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ConversationId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    IsMuted = table.Column<bool>(type: "boolean", nullable: false),
                    IsArchived = table.Column<bool>(type: "boolean", nullable: false),
                    LastReadAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    JoinedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConversationParticipants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConversationParticipants_Conversations_ConversationId",
                        column: x => x.ConversationId,
                        principalTable: "Conversations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Messages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ConversationId = table.Column<int>(type: "integer", nullable: false),
                    SenderUserId = table.Column<int>(type: "integer", nullable: false),
                    MessageTypeId = table.Column<int>(type: "integer", nullable: false),
                    Body = table.Column<string>(type: "character varying(5000)", maxLength: 5000, nullable: true),
                    IsSystemMessage = table.Column<bool>(type: "boolean", nullable: false),
                    SentAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DeliveredAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ReadAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("PK_Messages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Messages_Conversations_ConversationId",
                        column: x => x.ConversationId,
                        principalTable: "Conversations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Messages_MessageTypes_MessageTypeId",
                        column: x => x.MessageTypeId,
                        principalTable: "MessageTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MessageAttachments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MessageId = table.Column<int>(type: "integer", nullable: false),
                    Url = table.Column<string>(type: "character varying(700)", maxLength: 700, nullable: false),
                    PublicId = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    FileName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    ContentType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    SizeInBytes = table.Column<long>(type: "bigint", nullable: true),
                    IsImage = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_MessageAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MessageAttachments_Messages_MessageId",
                        column: x => x.MessageId,
                        principalTable: "Messages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdCampaigns_AdPlacementId",
                table: "AdCampaigns",
                column: "AdPlacementId");

            migrationBuilder.CreateIndex(
                name: "IX_AdCampaigns_ClickCount",
                table: "AdCampaigns",
                column: "ClickCount");

            migrationBuilder.CreateIndex(
                name: "IX_AdCampaigns_EndsAt",
                table: "AdCampaigns",
                column: "EndsAt");

            migrationBuilder.CreateIndex(
                name: "IX_AdCampaigns_IsActive",
                table: "AdCampaigns",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_AdCampaigns_PaymentTransactionId",
                table: "AdCampaigns",
                column: "PaymentTransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_AdCampaigns_Priority",
                table: "AdCampaigns",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_AdCampaigns_SellerProfileId",
                table: "AdCampaigns",
                column: "SellerProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_AdCampaigns_StartsAt",
                table: "AdCampaigns",
                column: "StartsAt");

            migrationBuilder.CreateIndex(
                name: "IX_AdCampaigns_ViewCount",
                table: "AdCampaigns",
                column: "ViewCount");

            migrationBuilder.CreateIndex(
                name: "IX_AdminActionLogs_ActionCode",
                table: "AdminActionLogs",
                column: "ActionCode");

            migrationBuilder.CreateIndex(
                name: "IX_AdminActionLogs_AdminUserId",
                table: "AdminActionLogs",
                column: "AdminUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AdminActionLogs_CreatedAt",
                table: "AdminActionLogs",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_AdminActionLogs_TargetEntityId",
                table: "AdminActionLogs",
                column: "TargetEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_AdminActionLogs_TargetEntityName",
                table: "AdminActionLogs",
                column: "TargetEntityName");

            migrationBuilder.CreateIndex(
                name: "IX_AdPlacements_Code",
                table: "AdPlacements",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AdPlacements_DisplayOrder",
                table: "AdPlacements",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_AdPlacements_Height",
                table: "AdPlacements",
                column: "Height");

            migrationBuilder.CreateIndex(
                name: "IX_AdPlacements_IsActive",
                table: "AdPlacements",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_AdPlacements_Platform",
                table: "AdPlacements",
                column: "Platform");

            migrationBuilder.CreateIndex(
                name: "IX_AdPlacements_Width",
                table: "AdPlacements",
                column: "Width");

            migrationBuilder.CreateIndex(
                name: "IX_AlternativePartNumbers_IsActive",
                table: "AlternativePartNumbers",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_AlternativePartNumbers_Number",
                table: "AlternativePartNumbers",
                column: "Number");

            migrationBuilder.CreateIndex(
                name: "IX_AlternativePartNumbers_OemNumberId",
                table: "AlternativePartNumbers",
                column: "OemNumberId");

            migrationBuilder.CreateIndex(
                name: "IX_AppUsers_AuthProviderType",
                table: "AppUsers",
                column: "AuthProviderType");

            migrationBuilder.CreateIndex(
                name: "IX_AppUsers_BannedAt",
                table: "AppUsers",
                column: "BannedAt");

            migrationBuilder.CreateIndex(
                name: "IX_AppUsers_BannedByUserId",
                table: "AppUsers",
                column: "BannedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AppUsers_IsActive",
                table: "AppUsers",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_AppUsers_IsBanned",
                table: "AppUsers",
                column: "IsBanned");

            migrationBuilder.CreateIndex(
                name: "IX_AppUsers_IsEmailVerified",
                table: "AppUsers",
                column: "IsEmailVerified");

            migrationBuilder.CreateIndex(
                name: "IX_AppUsers_IsPhoneVerified",
                table: "AppUsers",
                column: "IsPhoneVerified");

            migrationBuilder.CreateIndex(
                name: "IX_AppUsers_LastLoginAt",
                table: "AppUsers",
                column: "LastLoginAt");

            migrationBuilder.CreateIndex(
                name: "IX_AppUsers_NormalizedEmail",
                table: "AppUsers",
                column: "NormalizedEmail",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AppUsers_NormalizedPhoneNumber",
                table: "AppUsers",
                column: "NormalizedPhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AppUsers_Role",
                table: "AppUsers",
                column: "Role");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_ActionCode",
                table: "AuditLogs",
                column: "ActionCode");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_CreatedAt",
                table: "AuditLogs",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_EntityId",
                table: "AuditLogs",
                column: "EntityId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_EntityName",
                table: "AuditLogs",
                column: "EntityName");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserId",
                table: "AuditLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_BlockedKeywords_IsActive",
                table: "BlockedKeywords",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_BlockedKeywords_NormalizedKeyword",
                table: "BlockedKeywords",
                column: "NormalizedKeyword",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BlockedKeywords_ScopeCode",
                table: "BlockedKeywords",
                column: "ScopeCode");

            migrationBuilder.CreateIndex(
                name: "IX_BodyCodes_CarGenerationId",
                table: "BodyCodes",
                column: "CarGenerationId");

            migrationBuilder.CreateIndex(
                name: "IX_BodyCodes_CarModelId",
                table: "BodyCodes",
                column: "CarModelId");

            migrationBuilder.CreateIndex(
                name: "IX_BodyCodes_CarModelId_Code",
                table: "BodyCodes",
                columns: new[] { "CarModelId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BodyCodes_Code",
                table: "BodyCodes",
                column: "Code");

            migrationBuilder.CreateIndex(
                name: "IX_BodyCodes_IsActive",
                table: "BodyCodes",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Brands_DisplayOrder",
                table: "Brands",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_Brands_IsActive",
                table: "Brands",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Brands_Name",
                table: "Brands",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Brands_Slug",
                table: "Brands",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CarGenerations_CarModelId",
                table: "CarGenerations",
                column: "CarModelId");

            migrationBuilder.CreateIndex(
                name: "IX_CarGenerations_CarModelId_Name",
                table: "CarGenerations",
                columns: new[] { "CarModelId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CarGenerations_IsActive",
                table: "CarGenerations",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_CarGenerations_MainCode",
                table: "CarGenerations",
                column: "MainCode");

            migrationBuilder.CreateIndex(
                name: "IX_CarModels_BrandId",
                table: "CarModels",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_CarModels_BrandId_Slug",
                table: "CarModels",
                columns: new[] { "BrandId", "Slug" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CarModels_IsActive",
                table: "CarModels",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_CarModels_Name",
                table: "CarModels",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_DisplayOrder",
                table: "Cities",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_IsActive",
                table: "Cities",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_Slug",
                table: "Cities",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConversationParticipants_ConversationId",
                table: "ConversationParticipants",
                column: "ConversationId");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationParticipants_ConversationId_UserId",
                table: "ConversationParticipants",
                columns: new[] { "ConversationId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConversationParticipants_IsArchived",
                table: "ConversationParticipants",
                column: "IsArchived");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationParticipants_IsMuted",
                table: "ConversationParticipants",
                column: "IsMuted");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationParticipants_JoinedAt",
                table: "ConversationParticipants",
                column: "JoinedAt");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationParticipants_LastReadAt",
                table: "ConversationParticipants",
                column: "LastReadAt");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationParticipants_UserId",
                table: "ConversationParticipants",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_BuyerUserId",
                table: "Conversations",
                column: "BuyerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_ConversationStatusTypeId",
                table: "Conversations",
                column: "ConversationStatusTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_CreatedAt",
                table: "Conversations",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_IsBuyerArchived",
                table: "Conversations",
                column: "IsBuyerArchived");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_IsSellerArchived",
                table: "Conversations",
                column: "IsSellerArchived");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_LastMessageAt",
                table: "Conversations",
                column: "LastMessageAt");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_ListingId",
                table: "Conversations",
                column: "ListingId");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_PartRequestId",
                table: "Conversations",
                column: "PartRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_SellerOfferId",
                table: "Conversations",
                column: "SellerOfferId");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_SellerProfileId",
                table: "Conversations",
                column: "SellerProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_SellerUserId",
                table: "Conversations",
                column: "SellerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationStatusTypes_Code",
                table: "ConversationStatusTypes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConversationStatusTypes_DisplayOrder",
                table: "ConversationStatusTypes",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationStatusTypes_IsActive",
                table: "ConversationStatusTypes",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationStatusTypes_IsSystem",
                table: "ConversationStatusTypes",
                column: "IsSystem");

            migrationBuilder.CreateIndex(
                name: "IX_Currencies_Code",
                table: "Currencies",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Currencies_IsActive",
                table: "Currencies",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Currencies_IsDefault",
                table: "Currencies",
                column: "IsDefault");

            migrationBuilder.CreateIndex(
                name: "IX_EngineCodes_CarGenerationId",
                table: "EngineCodes",
                column: "CarGenerationId");

            migrationBuilder.CreateIndex(
                name: "IX_EngineCodes_CarModelId",
                table: "EngineCodes",
                column: "CarModelId");

            migrationBuilder.CreateIndex(
                name: "IX_EngineCodes_CarModelId_Code",
                table: "EngineCodes",
                columns: new[] { "CarModelId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EngineCodes_Code",
                table: "EngineCodes",
                column: "Code");

            migrationBuilder.CreateIndex(
                name: "IX_EngineCodes_IsActive",
                table: "EngineCodes",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_EntityTranslations_EntityId",
                table: "EntityTranslations",
                column: "EntityId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityTranslations_EntityName",
                table: "EntityTranslations",
                column: "EntityName");

            migrationBuilder.CreateIndex(
                name: "IX_EntityTranslations_FieldName",
                table: "EntityTranslations",
                column: "FieldName");

            migrationBuilder.CreateIndex(
                name: "IX_EntityTranslations_IsActive",
                table: "EntityTranslations",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_EntityTranslations_LanguageId",
                table: "EntityTranslations",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityTranslations_LanguageId_EntityName_EntityId_FieldName",
                table: "EntityTranslations",
                columns: new[] { "LanguageId", "EntityName", "EntityId", "FieldName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Languages_Code",
                table: "Languages",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Languages_IsActive",
                table: "Languages",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Languages_IsDefault",
                table: "Languages",
                column: "IsDefault");

            migrationBuilder.CreateIndex(
                name: "IX_ListingContacts_ListingId",
                table: "ListingContacts",
                column: "ListingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ListingFavorites_ListingId",
                table: "ListingFavorites",
                column: "ListingId");

            migrationBuilder.CreateIndex(
                name: "IX_ListingFavorites_ListingId_UserId",
                table: "ListingFavorites",
                columns: new[] { "ListingId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ListingFavorites_UserId",
                table: "ListingFavorites",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ListingImages_DisplayOrder",
                table: "ListingImages",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_ListingImages_IsMain",
                table: "ListingImages",
                column: "IsMain");

            migrationBuilder.CreateIndex(
                name: "IX_ListingImages_ListingId",
                table: "ListingImages",
                column: "ListingId");

            migrationBuilder.CreateIndex(
                name: "IX_ListingPromotions_CreatedAt",
                table: "ListingPromotions",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_ListingPromotions_EndsAt",
                table: "ListingPromotions",
                column: "EndsAt");

            migrationBuilder.CreateIndex(
                name: "IX_ListingPromotions_IsActive",
                table: "ListingPromotions",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_ListingPromotions_ListingId",
                table: "ListingPromotions",
                column: "ListingId");

            migrationBuilder.CreateIndex(
                name: "IX_ListingPromotions_PaymentTransactionId",
                table: "ListingPromotions",
                column: "PaymentTransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_ListingPromotions_PromotionPackageId",
                table: "ListingPromotions",
                column: "PromotionPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_ListingPromotions_StartsAt",
                table: "ListingPromotions",
                column: "StartsAt");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_BodyCodeId",
                table: "Listings",
                column: "BodyCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_BrandId",
                table: "Listings",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_CarGenerationId",
                table: "Listings",
                column: "CarGenerationId");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_CarModelId",
                table: "Listings",
                column: "CarModelId");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_CityId",
                table: "Listings",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_CreatedAt",
                table: "Listings",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_CreatedByUserId",
                table: "Listings",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_CurrencyId",
                table: "Listings",
                column: "CurrencyId");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_EngineCodeId",
                table: "Listings",
                column: "EngineCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_IsFeatured",
                table: "Listings",
                column: "IsFeatured");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_IsVip",
                table: "Listings",
                column: "IsVip");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_PartCategoryId",
                table: "Listings",
                column: "PartCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_PartSubCategoryId",
                table: "Listings",
                column: "PartSubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_Price",
                table: "Listings",
                column: "Price");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_SellerProfileId",
                table: "Listings",
                column: "SellerProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_Slug",
                table: "Listings",
                column: "Slug");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_Status",
                table: "Listings",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_ListingStatusHistories_ChangedAt",
                table: "ListingStatusHistories",
                column: "ChangedAt");

            migrationBuilder.CreateIndex(
                name: "IX_ListingStatusHistories_ChangedByUserId",
                table: "ListingStatusHistories",
                column: "ChangedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ListingStatusHistories_ListingId",
                table: "ListingStatusHistories",
                column: "ListingId");

            migrationBuilder.CreateIndex(
                name: "IX_ListingStatusHistories_NewStatus",
                table: "ListingStatusHistories",
                column: "NewStatus");

            migrationBuilder.CreateIndex(
                name: "IX_ListingStatusHistories_OldStatus",
                table: "ListingStatusHistories",
                column: "OldStatus");

            migrationBuilder.CreateIndex(
                name: "IX_ListingViews_ListingId",
                table: "ListingViews",
                column: "ListingId");

            migrationBuilder.CreateIndex(
                name: "IX_ListingViews_UserId",
                table: "ListingViews",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ListingViews_ViewedAt",
                table: "ListingViews",
                column: "ViewedAt");

            migrationBuilder.CreateIndex(
                name: "IX_MessageAttachments_IsImage",
                table: "MessageAttachments",
                column: "IsImage");

            migrationBuilder.CreateIndex(
                name: "IX_MessageAttachments_MessageId",
                table: "MessageAttachments",
                column: "MessageId");

            migrationBuilder.CreateIndex(
                name: "IX_MessageAttachments_SizeInBytes",
                table: "MessageAttachments",
                column: "SizeInBytes");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ConversationId",
                table: "Messages",
                column: "ConversationId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_DeliveredAt",
                table: "Messages",
                column: "DeliveredAt");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_IsSystemMessage",
                table: "Messages",
                column: "IsSystemMessage");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_MessageTypeId",
                table: "Messages",
                column: "MessageTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ReadAt",
                table: "Messages",
                column: "ReadAt");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_SenderUserId",
                table: "Messages",
                column: "SenderUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_SentAt",
                table: "Messages",
                column: "SentAt");

            migrationBuilder.CreateIndex(
                name: "IX_MessageTypes_AllowsAttachments",
                table: "MessageTypes",
                column: "AllowsAttachments");

            migrationBuilder.CreateIndex(
                name: "IX_MessageTypes_AllowsBody",
                table: "MessageTypes",
                column: "AllowsBody");

            migrationBuilder.CreateIndex(
                name: "IX_MessageTypes_Code",
                table: "MessageTypes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MessageTypes_DisplayOrder",
                table: "MessageTypes",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_MessageTypes_IsActive",
                table: "MessageTypes",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_MessageTypes_IsSystem",
                table: "MessageTypes",
                column: "IsSystem");

            migrationBuilder.CreateIndex(
                name: "IX_OemNumbers_IsActive",
                table: "OemNumbers",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_OemNumbers_Number",
                table: "OemNumbers",
                column: "Number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartAliases_IsActive",
                table: "PartAliases",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_PartAliases_LanguageCode",
                table: "PartAliases",
                column: "LanguageCode");

            migrationBuilder.CreateIndex(
                name: "IX_PartAliases_NormalizedKeyword",
                table: "PartAliases",
                column: "NormalizedKeyword");

            migrationBuilder.CreateIndex(
                name: "IX_PartAliases_NormalizedKeyword_LanguageCode_PartCategoryId_P~",
                table: "PartAliases",
                columns: new[] { "NormalizedKeyword", "LanguageCode", "PartCategoryId", "PartSubCategoryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartAliases_PartCategoryId",
                table: "PartAliases",
                column: "PartCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PartAliases_PartSubCategoryId",
                table: "PartAliases",
                column: "PartSubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PartCategories_DisplayOrder",
                table: "PartCategories",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_PartCategories_IsActive",
                table: "PartCategories",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_PartCategories_Name",
                table: "PartCategories",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_PartCategories_Slug",
                table: "PartCategories",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartCompatibilities_BodyCodeId",
                table: "PartCompatibilities",
                column: "BodyCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_PartCompatibilities_BrandId",
                table: "PartCompatibilities",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_PartCompatibilities_CarGenerationId",
                table: "PartCompatibilities",
                column: "CarGenerationId");

            migrationBuilder.CreateIndex(
                name: "IX_PartCompatibilities_CarModelId",
                table: "PartCompatibilities",
                column: "CarModelId");

            migrationBuilder.CreateIndex(
                name: "IX_PartCompatibilities_EngineCodeId",
                table: "PartCompatibilities",
                column: "EngineCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_PartCompatibilities_IsActive",
                table: "PartCompatibilities",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_PartCompatibilities_PartCategoryId",
                table: "PartCompatibilities",
                column: "PartCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PartCompatibilities_PartSubCategoryId",
                table: "PartCompatibilities",
                column: "PartSubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PartRequestImages_DisplayOrder",
                table: "PartRequestImages",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_PartRequestImages_IsMain",
                table: "PartRequestImages",
                column: "IsMain");

            migrationBuilder.CreateIndex(
                name: "IX_PartRequestImages_PartRequestId",
                table: "PartRequestImages",
                column: "PartRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_PartRequests_BodyCodeId",
                table: "PartRequests",
                column: "BodyCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_PartRequests_BrandId",
                table: "PartRequests",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_PartRequests_CarGenerationId",
                table: "PartRequests",
                column: "CarGenerationId");

            migrationBuilder.CreateIndex(
                name: "IX_PartRequests_CarModelId",
                table: "PartRequests",
                column: "CarModelId");

            migrationBuilder.CreateIndex(
                name: "IX_PartRequests_CityId",
                table: "PartRequests",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_PartRequests_CreatedAt",
                table: "PartRequests",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_PartRequests_CurrencyId",
                table: "PartRequests",
                column: "CurrencyId");

            migrationBuilder.CreateIndex(
                name: "IX_PartRequests_EngineCodeId",
                table: "PartRequests",
                column: "EngineCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_PartRequests_ExpiresAt",
                table: "PartRequests",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_PartRequests_PartCategoryId",
                table: "PartRequests",
                column: "PartCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PartRequests_PartSubCategoryId",
                table: "PartRequests",
                column: "PartSubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PartRequests_Status",
                table: "PartRequests",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_PartRequests_UserId",
                table: "PartRequests",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PartRequestStatusHistories_ChangedAt",
                table: "PartRequestStatusHistories",
                column: "ChangedAt");

            migrationBuilder.CreateIndex(
                name: "IX_PartRequestStatusHistories_ChangedByUserId",
                table: "PartRequestStatusHistories",
                column: "ChangedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PartRequestStatusHistories_NewStatus",
                table: "PartRequestStatusHistories",
                column: "NewStatus");

            migrationBuilder.CreateIndex(
                name: "IX_PartRequestStatusHistories_OldStatus",
                table: "PartRequestStatusHistories",
                column: "OldStatus");

            migrationBuilder.CreateIndex(
                name: "IX_PartRequestStatusHistories_PartRequestId",
                table: "PartRequestStatusHistories",
                column: "PartRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_PartSubCategories_IsActive",
                table: "PartSubCategories",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_PartSubCategories_Name",
                table: "PartSubCategories",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_PartSubCategories_PartCategoryId",
                table: "PartSubCategories",
                column: "PartCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PartSubCategories_PartCategoryId_Slug",
                table: "PartSubCategories",
                columns: new[] { "PartCategoryId", "Slug" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PaymentProviders_Code",
                table: "PaymentProviders",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PaymentProviders_DisplayOrder",
                table: "PaymentProviders",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentProviders_IsActive",
                table: "PaymentProviders",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentProviders_IsManual",
                table: "PaymentProviders",
                column: "IsManual");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentProviders_Supports3DSecure",
                table: "PaymentProviders",
                column: "Supports3DSecure");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransactions_AdCampaignId",
                table: "PaymentTransactions",
                column: "AdCampaignId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransactions_CurrencyId",
                table: "PaymentTransactions",
                column: "CurrencyId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransactions_FailedAt",
                table: "PaymentTransactions",
                column: "FailedAt");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransactions_ListingPromotionId",
                table: "PaymentTransactions",
                column: "ListingPromotionId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransactions_PaidAt",
                table: "PaymentTransactions",
                column: "PaidAt");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransactions_PaymentProviderId",
                table: "PaymentTransactions",
                column: "PaymentProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransactions_ProviderReference",
                table: "PaymentTransactions",
                column: "ProviderReference");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransactions_PurposeType",
                table: "PaymentTransactions",
                column: "PurposeType");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransactions_SellerSubscriptionId",
                table: "PaymentTransactions",
                column: "SellerSubscriptionId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransactions_StatusCode",
                table: "PaymentTransactions",
                column: "StatusCode");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransactions_TransactionNumber",
                table: "PaymentTransactions",
                column: "TransactionNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransactions_UserId",
                table: "PaymentTransactions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionPackages_AllowsPartRequestOffers",
                table: "PromotionPackages",
                column: "AllowsPartRequestOffers");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionPackages_AllowsStatistics",
                table: "PromotionPackages",
                column: "AllowsStatistics");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionPackages_Code",
                table: "PromotionPackages",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PromotionPackages_CurrencyId",
                table: "PromotionPackages",
                column: "CurrencyId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionPackages_DisplayOrder",
                table: "PromotionPackages",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionPackages_DurationDays",
                table: "PromotionPackages",
                column: "DurationDays");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionPackages_HighlightsListing",
                table: "PromotionPackages",
                column: "HighlightsListing");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionPackages_IsActive",
                table: "PromotionPackages",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionPackages_ListingLimit",
                table: "PromotionPackages",
                column: "ListingLimit");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionPackages_MakesFeatured",
                table: "PromotionPackages",
                column: "MakesFeatured");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionPackages_MakesVip",
                table: "PromotionPackages",
                column: "MakesVip");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionPackages_MovesToTop",
                table: "PromotionPackages",
                column: "MovesToTop");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionPackages_TargetType",
                table: "PromotionPackages",
                column: "TargetType");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_AppUserId",
                table: "RefreshTokens",
                column: "AppUserId");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_CreatedAt",
                table: "RefreshTokens",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_ExpiresAt",
                table: "RefreshTokens",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_RevokedAt",
                table: "RefreshTokens",
                column: "RevokedAt");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_TokenHash",
                table: "RefreshTokens",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReportReasonTypes_Code",
                table: "ReportReasonTypes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReportReasonTypes_DisplayOrder",
                table: "ReportReasonTypes",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_ReportReasonTypes_IsActive",
                table: "ReportReasonTypes",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_ReporterUserId",
                table: "Reports",
                column: "ReporterUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_ReportReasonTypeId",
                table: "Reports",
                column: "ReportReasonTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_ReviewedAt",
                table: "Reports",
                column: "ReviewedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_ReviewedByUserId",
                table: "Reports",
                column: "ReviewedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_Status",
                table: "Reports",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_TargetEntityId",
                table: "Reports",
                column: "TargetEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_TargetEntityName",
                table: "Reports",
                column: "TargetEntityName");

            migrationBuilder.CreateIndex(
                name: "IX_ReportStatusHistories_ChangedAt",
                table: "ReportStatusHistories",
                column: "ChangedAt");

            migrationBuilder.CreateIndex(
                name: "IX_ReportStatusHistories_ChangedByUserId",
                table: "ReportStatusHistories",
                column: "ChangedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportStatusHistories_NewStatus",
                table: "ReportStatusHistories",
                column: "NewStatus");

            migrationBuilder.CreateIndex(
                name: "IX_ReportStatusHistories_OldStatus",
                table: "ReportStatusHistories",
                column: "OldStatus");

            migrationBuilder.CreateIndex(
                name: "IX_ReportStatusHistories_ReportId",
                table: "ReportStatusHistories",
                column: "ReportId");

            migrationBuilder.CreateIndex(
                name: "IX_SellerBranches_CityId",
                table: "SellerBranches",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_SellerBranches_IsActive",
                table: "SellerBranches",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_SellerBranches_IsMain",
                table: "SellerBranches",
                column: "IsMain");

            migrationBuilder.CreateIndex(
                name: "IX_SellerBranches_SellerProfileId",
                table: "SellerBranches",
                column: "SellerProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_SellerBrands_BrandId",
                table: "SellerBrands",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_SellerBrands_SellerProfileId",
                table: "SellerBrands",
                column: "SellerProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_SellerBrands_SellerProfileId_BrandId",
                table: "SellerBrands",
                columns: new[] { "SellerProfileId", "BrandId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SellerOfferImages_DisplayOrder",
                table: "SellerOfferImages",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_SellerOfferImages_IsMain",
                table: "SellerOfferImages",
                column: "IsMain");

            migrationBuilder.CreateIndex(
                name: "IX_SellerOfferImages_SellerOfferId",
                table: "SellerOfferImages",
                column: "SellerOfferId");

            migrationBuilder.CreateIndex(
                name: "IX_SellerOffers_CreatedAt",
                table: "SellerOffers",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_SellerOffers_CurrencyId",
                table: "SellerOffers",
                column: "CurrencyId");

            migrationBuilder.CreateIndex(
                name: "IX_SellerOffers_ExpiresAt",
                table: "SellerOffers",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_SellerOffers_PartRequestId",
                table: "SellerOffers",
                column: "PartRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_SellerOffers_Price",
                table: "SellerOffers",
                column: "Price");

            migrationBuilder.CreateIndex(
                name: "IX_SellerOffers_SellerProfileId",
                table: "SellerOffers",
                column: "SellerProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_SellerOffers_Status",
                table: "SellerOffers",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_SellerProfiles_CityId",
                table: "SellerProfiles",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_SellerProfiles_IsActive",
                table: "SellerProfiles",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_SellerProfiles_IsVerified",
                table: "SellerProfiles",
                column: "IsVerified");

            migrationBuilder.CreateIndex(
                name: "IX_SellerProfiles_OwnerUserId",
                table: "SellerProfiles",
                column: "OwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SellerProfiles_SellerProfileTypeId",
                table: "SellerProfiles",
                column: "SellerProfileTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SellerProfiles_Slug",
                table: "SellerProfiles",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SellerProfiles_Status",
                table: "SellerProfiles",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_SellerProfileStatusHistories_ChangedAt",
                table: "SellerProfileStatusHistories",
                column: "ChangedAt");

            migrationBuilder.CreateIndex(
                name: "IX_SellerProfileStatusHistories_ChangedByUserId",
                table: "SellerProfileStatusHistories",
                column: "ChangedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SellerProfileStatusHistories_NewStatus",
                table: "SellerProfileStatusHistories",
                column: "NewStatus");

            migrationBuilder.CreateIndex(
                name: "IX_SellerProfileStatusHistories_OldStatus",
                table: "SellerProfileStatusHistories",
                column: "OldStatus");

            migrationBuilder.CreateIndex(
                name: "IX_SellerProfileStatusHistories_SellerProfileId",
                table: "SellerProfileStatusHistories",
                column: "SellerProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_SellerProfileTypes_Code",
                table: "SellerProfileTypes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SellerProfileTypes_DisplayOrder",
                table: "SellerProfileTypes",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_SellerProfileTypes_IsActive",
                table: "SellerProfileTypes",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_SellerSubscriptions_AutoRenew",
                table: "SellerSubscriptions",
                column: "AutoRenew");

            migrationBuilder.CreateIndex(
                name: "IX_SellerSubscriptions_CreatedAt",
                table: "SellerSubscriptions",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_SellerSubscriptions_EndsAt",
                table: "SellerSubscriptions",
                column: "EndsAt");

            migrationBuilder.CreateIndex(
                name: "IX_SellerSubscriptions_IsActive",
                table: "SellerSubscriptions",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_SellerSubscriptions_PaymentTransactionId",
                table: "SellerSubscriptions",
                column: "PaymentTransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_SellerSubscriptions_PromotionPackageId",
                table: "SellerSubscriptions",
                column: "PromotionPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_SellerSubscriptions_SellerProfileId",
                table: "SellerSubscriptions",
                column: "SellerProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_SellerSubscriptions_StartsAt",
                table: "SellerSubscriptions",
                column: "StartsAt");

            migrationBuilder.CreateIndex(
                name: "IX_SellerWorkingHours_DayOfWeek",
                table: "SellerWorkingHours",
                column: "DayOfWeek");

            migrationBuilder.CreateIndex(
                name: "IX_SellerWorkingHours_IsClosed",
                table: "SellerWorkingHours",
                column: "IsClosed");

            migrationBuilder.CreateIndex(
                name: "IX_SellerWorkingHours_SellerProfileId",
                table: "SellerWorkingHours",
                column: "SellerProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_SeoMetadata_EntityId",
                table: "SeoMetadata",
                column: "EntityId");

            migrationBuilder.CreateIndex(
                name: "IX_SeoMetadata_EntityName",
                table: "SeoMetadata",
                column: "EntityName");

            migrationBuilder.CreateIndex(
                name: "IX_SeoMetadata_EntityName_EntityId_LanguageId",
                table: "SeoMetadata",
                columns: new[] { "EntityName", "EntityId", "LanguageId" });

            migrationBuilder.CreateIndex(
                name: "IX_SeoMetadata_IsActive",
                table: "SeoMetadata",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_SeoMetadata_LanguageId",
                table: "SeoMetadata",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_SeoMetadata_PageCode",
                table: "SeoMetadata",
                column: "PageCode");

            migrationBuilder.CreateIndex(
                name: "IX_SeoMetadata_PageCode_LanguageId",
                table: "SeoMetadata",
                columns: new[] { "PageCode", "LanguageId" });

            migrationBuilder.CreateIndex(
                name: "IX_StaticContents_Code",
                table: "StaticContents",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StaticContents_DisplayOrder",
                table: "StaticContents",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_StaticContents_IsPublished",
                table: "StaticContents",
                column: "IsPublished");

            migrationBuilder.CreateIndex(
                name: "IX_StaticContents_IsSystem",
                table: "StaticContents",
                column: "IsSystem");

            migrationBuilder.CreateIndex(
                name: "IX_StaticContents_Slug",
                table: "StaticContents",
                column: "Slug");

            migrationBuilder.CreateIndex(
                name: "IX_StaticContentTranslations_IsPublished",
                table: "StaticContentTranslations",
                column: "IsPublished");

            migrationBuilder.CreateIndex(
                name: "IX_StaticContentTranslations_LanguageId",
                table: "StaticContentTranslations",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_StaticContentTranslations_Slug",
                table: "StaticContentTranslations",
                column: "Slug");

            migrationBuilder.CreateIndex(
                name: "IX_StaticContentTranslations_StaticContentId",
                table: "StaticContentTranslations",
                column: "StaticContentId");

            migrationBuilder.CreateIndex(
                name: "IX_StaticContentTranslations_StaticContentId_LanguageId",
                table: "StaticContentTranslations",
                columns: new[] { "StaticContentId", "LanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemSettings_GroupName",
                table: "SystemSettings",
                column: "GroupName");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSettings_IsEditable",
                table: "SystemSettings",
                column: "IsEditable");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSettings_IsPublic",
                table: "SystemSettings",
                column: "IsPublic");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSettings_Key",
                table: "SystemSettings",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemSettings_ValueType",
                table: "SystemSettings",
                column: "ValueType");

            migrationBuilder.CreateIndex(
                name: "IX_UserActivityLogs_ActionCode",
                table: "UserActivityLogs",
                column: "ActionCode");

            migrationBuilder.CreateIndex(
                name: "IX_UserActivityLogs_AppUserId",
                table: "UserActivityLogs",
                column: "AppUserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserActivityLogs_CreatedAt",
                table: "UserActivityLogs",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_UserLoginProviders_AppUserId",
                table: "UserLoginProviders",
                column: "AppUserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLoginProviders_IsActive",
                table: "UserLoginProviders",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_UserLoginProviders_ProviderType",
                table: "UserLoginProviders",
                column: "ProviderType");

            migrationBuilder.CreateIndex(
                name: "IX_UserLoginProviders_ProviderType_ProviderUserId",
                table: "UserLoginProviders",
                columns: new[] { "ProviderType", "ProviderUserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserOtpCodes_AppUserId",
                table: "UserOtpCodes",
                column: "AppUserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserOtpCodes_AttemptCount",
                table: "UserOtpCodes",
                column: "AttemptCount");

            migrationBuilder.CreateIndex(
                name: "IX_UserOtpCodes_CreatedAt",
                table: "UserOtpCodes",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_UserOtpCodes_Email",
                table: "UserOtpCodes",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_UserOtpCodes_ExpiresAt",
                table: "UserOtpCodes",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_UserOtpCodes_PhoneNumber",
                table: "UserOtpCodes",
                column: "PhoneNumber");

            migrationBuilder.CreateIndex(
                name: "IX_UserOtpCodes_ProviderType",
                table: "UserOtpCodes",
                column: "ProviderType");

            migrationBuilder.CreateIndex(
                name: "IX_UserOtpCodes_UsedAt",
                table: "UserOtpCodes",
                column: "UsedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdCampaigns");

            migrationBuilder.DropTable(
                name: "AdminActionLogs");

            migrationBuilder.DropTable(
                name: "AlternativePartNumbers");

            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "BlockedKeywords");

            migrationBuilder.DropTable(
                name: "ConversationParticipants");

            migrationBuilder.DropTable(
                name: "EntityTranslations");

            migrationBuilder.DropTable(
                name: "ListingContacts");

            migrationBuilder.DropTable(
                name: "ListingFavorites");

            migrationBuilder.DropTable(
                name: "ListingImages");

            migrationBuilder.DropTable(
                name: "ListingPromotions");

            migrationBuilder.DropTable(
                name: "ListingStatusHistories");

            migrationBuilder.DropTable(
                name: "ListingViews");

            migrationBuilder.DropTable(
                name: "MessageAttachments");

            migrationBuilder.DropTable(
                name: "PartAliases");

            migrationBuilder.DropTable(
                name: "PartCompatibilities");

            migrationBuilder.DropTable(
                name: "PartRequestImages");

            migrationBuilder.DropTable(
                name: "PartRequestStatusHistories");

            migrationBuilder.DropTable(
                name: "PaymentTransactions");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "ReportStatusHistories");

            migrationBuilder.DropTable(
                name: "SellerBranches");

            migrationBuilder.DropTable(
                name: "SellerBrands");

            migrationBuilder.DropTable(
                name: "SellerOfferImages");

            migrationBuilder.DropTable(
                name: "SellerProfileStatusHistories");

            migrationBuilder.DropTable(
                name: "SellerSubscriptions");

            migrationBuilder.DropTable(
                name: "SellerWorkingHours");

            migrationBuilder.DropTable(
                name: "SeoMetadata");

            migrationBuilder.DropTable(
                name: "StaticContentTranslations");

            migrationBuilder.DropTable(
                name: "SystemSettings");

            migrationBuilder.DropTable(
                name: "UserActivityLogs");

            migrationBuilder.DropTable(
                name: "UserLoginProviders");

            migrationBuilder.DropTable(
                name: "UserOtpCodes");

            migrationBuilder.DropTable(
                name: "AdPlacements");

            migrationBuilder.DropTable(
                name: "OemNumbers");

            migrationBuilder.DropTable(
                name: "Messages");

            migrationBuilder.DropTable(
                name: "PaymentProviders");

            migrationBuilder.DropTable(
                name: "Reports");

            migrationBuilder.DropTable(
                name: "PromotionPackages");

            migrationBuilder.DropTable(
                name: "Languages");

            migrationBuilder.DropTable(
                name: "StaticContents");

            migrationBuilder.DropTable(
                name: "AppUsers");

            migrationBuilder.DropTable(
                name: "Conversations");

            migrationBuilder.DropTable(
                name: "MessageTypes");

            migrationBuilder.DropTable(
                name: "ReportReasonTypes");

            migrationBuilder.DropTable(
                name: "ConversationStatusTypes");

            migrationBuilder.DropTable(
                name: "Listings");

            migrationBuilder.DropTable(
                name: "SellerOffers");

            migrationBuilder.DropTable(
                name: "PartRequests");

            migrationBuilder.DropTable(
                name: "SellerProfiles");

            migrationBuilder.DropTable(
                name: "BodyCodes");

            migrationBuilder.DropTable(
                name: "Currencies");

            migrationBuilder.DropTable(
                name: "EngineCodes");

            migrationBuilder.DropTable(
                name: "PartSubCategories");

            migrationBuilder.DropTable(
                name: "Cities");

            migrationBuilder.DropTable(
                name: "SellerProfileTypes");

            migrationBuilder.DropTable(
                name: "CarGenerations");

            migrationBuilder.DropTable(
                name: "PartCategories");

            migrationBuilder.DropTable(
                name: "CarModels");

            migrationBuilder.DropTable(
                name: "Brands");
        }
    }
}
