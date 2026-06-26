using AutoParts.Core.Entities.Admin;
using AutoParts.Core.Entities.Common;
using AutoParts.Core.Entities.Identity;
using AutoParts.Core.Entities.Listings;
using AutoParts.Core.Entities.Localization;
using AutoParts.Core.Entities.Messaging;
using AutoParts.Core.Entities.Parts;
using AutoParts.Core.Entities.Payments;
using AutoParts.Core.Entities.Promotions;
using AutoParts.Core.Entities.Requests;
using AutoParts.Core.Entities.Sellers;
using AutoParts.Core.Entities.Vehicle;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Data.Context;

public class AutoPartsDbContext : DbContext
{
    public AutoPartsDbContext(DbContextOptions<AutoPartsDbContext> options)
        : base(options)
    {
    }

    public DbSet<AppUser> AppUsers { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<UserLoginProvider> UserLoginProviders { get; set; }
    public DbSet<UserOtpCode> UserOtpCodes { get; set; }
    public DbSet<UserActivityLog> UserActivityLogs { get; set; }

    public DbSet<City> Cities { get; set; }
    public DbSet<Currency> Currencies { get; set; }
    public DbSet<Language> Languages { get; set; }

    public DbSet<Brand> Brands { get; set; }
    public DbSet<CarModel> CarModels { get; set; }
    public DbSet<CarGeneration> CarGenerations { get; set; }
    public DbSet<BodyCode> BodyCodes { get; set; }
    public DbSet<EngineCode> EngineCodes { get; set; }

    public DbSet<PartCategory> PartCategories { get; set; }
    public DbSet<PartSubCategory> PartSubCategories { get; set; }
    public DbSet<PartAlias> PartAliases { get; set; }
    public DbSet<OemNumber> OemNumbers { get; set; }
    public DbSet<AlternativePartNumber> AlternativePartNumbers { get; set; }
    public DbSet<PartCompatibility> PartCompatibilities { get; set; }

    public DbSet<Listing> Listings { get; set; }
    public DbSet<ListingImage> ListingImages { get; set; }
    public DbSet<ListingContact> ListingContacts { get; set; }
    public DbSet<ListingFavorite> ListingFavorites { get; set; }
    public DbSet<ListingStatusHistory> ListingStatusHistories { get; set; }
    public DbSet<ListingView> ListingViews { get; set; }

    public DbSet<SellerProfileType> SellerProfileTypes { get; set; }
    public DbSet<SellerProfile> SellerProfiles { get; set; }
    public DbSet<SellerBranch> SellerBranches { get; set; }
    public DbSet<SellerWorkingHour> SellerWorkingHours { get; set; }
    public DbSet<SellerBrand> SellerBrands { get; set; }
    public DbSet<SellerProfileStatusHistory> SellerProfileStatusHistories { get; set; }

    public DbSet<PartRequest> PartRequests { get; set; }
    public DbSet<PartRequestImage> PartRequestImages { get; set; }
    public DbSet<SellerOffer> SellerOffers { get; set; }
    public DbSet<SellerOfferImage> SellerOfferImages { get; set; }
    public DbSet<PartRequestStatusHistory> PartRequestStatusHistories { get; set; }

    public DbSet<ConversationStatusType> ConversationStatusTypes { get; set; }
    public DbSet<MessageType> MessageTypes { get; set; }
    public DbSet<Conversation> Conversations { get; set; }
    public DbSet<Message> Messages { get; set; }
    public DbSet<MessageAttachment> MessageAttachments { get; set; }
    public DbSet<ConversationParticipant> ConversationParticipants { get; set; }

    public DbSet<PromotionPackage> PromotionPackages { get; set; }
    public DbSet<ListingPromotion> ListingPromotions { get; set; }
    public DbSet<SellerSubscription> SellerSubscriptions { get; set; }
    public DbSet<AdPlacement> AdPlacements { get; set; }
    public DbSet<AdCampaign> AdCampaigns { get; set; }

    public DbSet<PaymentProvider> PaymentProviders { get; set; }
    public DbSet<PaymentTransaction> PaymentTransactions { get; set; }

    public DbSet<AdminActionLog> AdminActionLogs { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<ReportReasonType> ReportReasonTypes { get; set; }
    public DbSet<Report> Reports { get; set; }
    public DbSet<ReportStatusHistory> ReportStatusHistories { get; set; }
    public DbSet<SystemSetting> SystemSettings { get; set; }
    public DbSet<BlockedKeyword> BlockedKeywords { get; set; }

    public DbSet<EntityTranslation> EntityTranslations { get; set; }
    public DbSet<StaticContent> StaticContents { get; set; }
    public DbSet<StaticContentTranslation> StaticContentTranslations { get; set; }
    public DbSet<SeoMetadata> SeoMetadata { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AutoPartsDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
