using AutoParts.Core.Entities.Admin;
using AutoParts.Core.Entities.Common;
using AutoParts.Core.Entities.Messaging;
using AutoParts.Core.Entities.Payments;
using AutoParts.Core.Entities.Promotions;
using AutoParts.Core.Entities.Sellers;
using AutoParts.Core.Entities.Localization;
using AutoParts.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Data.Seed;

/// <summary>
/// Master/catalog seed. Seeds only foundation data (languages, currencies,
/// cities, vehicle catalog, part catalog, lookup types, system settings).
/// It never creates users, sellers, listings, requests, offers, or messages —
/// demo marketplace data lives in the Development-only DemoSeedService and is
/// opt-in via SeedOptions:EnableDemoSeed.
/// The seed is idempotent: records are matched by slug/code and re-running
/// updates names/translations/aliases without duplicating rows. It never
/// deletes existing data.
/// </summary>
public partial class DataSeeder : IDataSeeder
{
    private readonly AutoPartsDbContext _context;

    public DataSeeder(AutoPartsDbContext context)
    {
        _context = context;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await SeedLanguagesAsync(cancellationToken);
        await SeedCurrenciesAsync(cancellationToken);
        await SeedCitiesAsync(cancellationToken);
        await SeedVehicleCatalogAsync(cancellationToken);
        await SeedPartCatalogAsync(cancellationToken);
        await SeedSellerProfileTypesAsync(cancellationToken);
        await SeedConversationStatusTypesAsync(cancellationToken);
        await SeedMessageTypesAsync(cancellationToken);
        await SeedReportReasonTypesAsync(cancellationToken);
        await SeedPaymentProvidersAsync(cancellationToken);
        await SeedAdPlacementsAsync(cancellationToken);
        await SeedPromotionPackagesAsync(cancellationToken);
        await SeedSystemSettingsAsync(cancellationToken);
    }

    private async Task SeedLanguagesAsync(CancellationToken cancellationToken)
    {
        var languages = new[]
        {
            new Language { Code = "az", Name = "Azərbaycan dili", IsDefault = true, IsActive = true },
            new Language { Code = "ru", Name = "Русский", IsActive = true },
            new Language { Code = "en", Name = "English", IsActive = true }
        };

        foreach (var language in languages)
        {
            if (!await _context.Languages.AnyAsync(existing => existing.Code == language.Code, cancellationToken))
                await _context.Languages.AddAsync(language, cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedCurrenciesAsync(CancellationToken cancellationToken)
    {
        if (!await _context.Currencies.AnyAsync(currency => currency.Code == "AZN", cancellationToken))
        {
            await _context.Currencies.AddAsync(new Currency
            {
                Code = "AZN",
                Name = "Azərbaycan manatı",
                Symbol = "₼",
                IsDefault = true,
                IsActive = true
            }, cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedCitiesAsync(CancellationToken cancellationToken)
    {
        var cities = new (string Name, string Slug, int Order)[]
        {
            ("Bakı", "baki", 1),
            ("Sumqayıt", "sumqayit", 2),
            ("Gəncə", "gence", 3),
            ("Xırdalan", "xirdalan", 4),
            ("Mingəçevir", "mingecevir", 5),
            ("Şirvan", "sirvan", 6),
            ("Naxçıvan", "naxcivan", 7),
            ("Lənkəran", "lenkeran", 8),
            ("Şəki", "seki", 9),
            ("Yevlax", "yevlax", 10),
            ("Quba", "quba", 11),
            ("Qusar", "qusar", 12),
            ("Xaçmaz", "xacmaz", 13),
            ("Şamaxı", "samaxi", 14),
            ("İsmayıllı", "ismayilli", 15),
            ("Qəbələ", "qebele", 16),
            ("Zaqatala", "zaqatala", 17),
            ("Bərdə", "berde", 18),
            ("Ağcabədi", "agcabedi", 19),
            ("İmişli", "imisli", 20),
            ("Salyan", "salyan", 21),
            ("Masallı", "masalli", 22),
            ("Cəlilabad", "celilabad", 23),
            ("Astara", "astara", 24),
            ("Şəmkir", "semkir", 25),
            ("Tovuz", "tovuz", 26),
            ("Qazax", "qazax", 27),
            ("Göyçay", "goycay", 28),
            ("Kürdəmir", "kurdemir", 29),
            ("Sabirabad", "sabirabad", 30),
            ("Ağdaş", "agdas", 31),
            ("Ağstafa", "agstafa", 32),
            ("Göygöl", "goygol", 33),
            ("Siyəzən", "siyezen", 34),
            ("Hacıqabul", "haciqabul", 35)
        };

        var existingCities = await _context.Cities
            .ToDictionaryAsync(city => city.Slug, cancellationToken);

        foreach (var (name, slug, order) in cities)
        {
            if (existingCities.TryGetValue(slug, out var existing))
            {
                existing.Name = name;
                existing.DisplayOrder = order;
                existing.IsActive = true;
                continue;
            }

            await _context.Cities.AddAsync(
                new City { Name = name, Slug = slug, DisplayOrder = order, IsActive = true },
                cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedSellerProfileTypesAsync(CancellationToken cancellationToken)
    {
        var profileTypes = new[]
        {
            new SellerProfileType { Code = "store", Name = "Mağaza", DisplayOrder = 1, IsActive = true },
            new SellerProfileType { Code = "auto_service", Name = "Avtoservis", DisplayOrder = 2, IsActive = true },
            new SellerProfileType { Code = "salvage_yard", Name = "Ölüxana", DisplayOrder = 3, IsActive = true },
            new SellerProfileType { Code = "official_dealer", Name = "Rəsmi diler", DisplayOrder = 4, IsActive = true },
            new SellerProfileType { Code = "individual", Name = "Fərdi satıcı", DisplayOrder = 5, IsActive = true }
        };

        foreach (var profileType in profileTypes)
        {
            if (!await _context.SellerProfileTypes.AnyAsync(existing => existing.Code == profileType.Code, cancellationToken))
                await _context.SellerProfileTypes.AddAsync(profileType, cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureEntityTranslationAsync(
        IReadOnlyDictionary<string, Language> languages,
        string entityName,
        int entityId,
        string fieldName,
        string languageCode,
        string value,
        CancellationToken cancellationToken)
    {
        if (!languages.TryGetValue(languageCode, out var language))
            return;

        var existing = await _context.EntityTranslations.FirstOrDefaultAsync(
            translation => translation.LanguageId == language.Id &&
                translation.EntityName == entityName &&
                translation.EntityId == entityId &&
                translation.FieldName == fieldName,
            cancellationToken);

        if (existing is not null)
        {
            existing.Value = value;
            existing.IsActive = true;
            return;
        }

        await _context.EntityTranslations.AddAsync(
            new EntityTranslation
            {
                LanguageId = language.Id,
                EntityName = entityName,
                EntityId = entityId,
                FieldName = fieldName,
                Value = value,
                IsActive = true
            },
            cancellationToken);
    }

    private static string NormalizeCatalogKeyword(string keyword)
    {
        return keyword.Trim().ToLowerInvariant();
    }

    private async Task SeedConversationStatusTypesAsync(CancellationToken cancellationToken)
    {
        var statusTypes = new[]
        {
            new ConversationStatusType { Code = "active", Name = "Aktiv", DisplayOrder = 1, IsSystem = true, IsActive = true },
            new ConversationStatusType { Code = "archived", Name = "Arxivdə", DisplayOrder = 2, IsSystem = true, IsActive = true },
            new ConversationStatusType { Code = "blocked", Name = "Bloklanıb", DisplayOrder = 3, IsSystem = true, IsActive = true },
            new ConversationStatusType { Code = "deleted", Name = "Silinib", DisplayOrder = 4, IsSystem = true, IsActive = true }
        };

        foreach (var statusType in statusTypes)
        {
            if (!await _context.ConversationStatusTypes.AnyAsync(existing => existing.Code == statusType.Code, cancellationToken))
                await _context.ConversationStatusTypes.AddAsync(statusType, cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedMessageTypesAsync(CancellationToken cancellationToken)
    {
        var messageTypes = new[]
        {
            new MessageType { Code = "text", Name = "Mətn", AllowsBody = true, AllowsAttachments = false, DisplayOrder = 1, IsActive = true },
            new MessageType { Code = "image", Name = "Şəkil", AllowsBody = false, AllowsAttachments = true, DisplayOrder = 2, IsActive = true },
            new MessageType { Code = "file", Name = "Fayl", AllowsBody = false, AllowsAttachments = true, DisplayOrder = 3, IsActive = true },
            new MessageType { Code = "system", Name = "Sistem", AllowsBody = true, AllowsAttachments = false, IsSystem = true, DisplayOrder = 4, IsActive = true },
            new MessageType { Code = "offer", Name = "Təklif", AllowsBody = true, AllowsAttachments = false, DisplayOrder = 5, IsActive = true }
        };

        foreach (var messageType in messageTypes)
        {
            if (!await _context.MessageTypes.AnyAsync(existing => existing.Code == messageType.Code, cancellationToken))
                await _context.MessageTypes.AddAsync(messageType, cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedReportReasonTypesAsync(CancellationToken cancellationToken)
    {
        var reasonTypes = new[]
        {
            new ReportReasonType { Code = "fake_listing", Name = "Saxta elan", DisplayOrder = 1, IsActive = true },
            new ReportReasonType { Code = "wrong_price", Name = "Yanlış qiymət", DisplayOrder = 2, IsActive = true },
            new ReportReasonType { Code = "spam", Name = "Spam", DisplayOrder = 3, IsActive = true },
            new ReportReasonType { Code = "fraud", Name = "Dələduzluq", DisplayOrder = 4, IsActive = true },
            new ReportReasonType { Code = "duplicate", Name = "Təkrar elan", DisplayOrder = 5, IsActive = true }
        };

        foreach (var reasonType in reasonTypes)
        {
            if (!await _context.ReportReasonTypes.AnyAsync(existing => existing.Code == reasonType.Code, cancellationToken))
                await _context.ReportReasonTypes.AddAsync(reasonType, cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedPaymentProvidersAsync(CancellationToken cancellationToken)
    {
        var providers = new[]
        {
            new PaymentProvider { Code = "manual", Name = "Manual payment", IsManual = true, Supports3DSecure = false, DisplayOrder = 1, IsActive = true },
            new PaymentProvider { Code = "kapital_bank", Name = "Kapital Bank", IsManual = false, Supports3DSecure = true, DisplayOrder = 2, IsActive = true },
            new PaymentProvider { Code = "pasha_bank", Name = "PASHA Bank", IsManual = false, Supports3DSecure = true, DisplayOrder = 3, IsActive = true },
            new PaymentProvider { Code = "azericard", Name = "AzeriCard", IsManual = false, Supports3DSecure = true, DisplayOrder = 4, IsActive = true }
        };

        foreach (var provider in providers)
        {
            if (!await _context.PaymentProviders.AnyAsync(existing => existing.Code == provider.Code, cancellationToken))
                await _context.PaymentProviders.AddAsync(provider, cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedAdPlacementsAsync(CancellationToken cancellationToken)
    {
        var placements = new[]
        {
            new AdPlacement { Code = "home_top", Name = "Ana səhifə üst banner", Platform = "web", DisplayOrder = 1, IsActive = true },
            new AdPlacement { Code = "category_top", Name = "Kateqoriya üst banner", Platform = "web", DisplayOrder = 2, IsActive = true },
            new AdPlacement { Code = "listing_detail_sidebar", Name = "Elan detalları yan reklam", Platform = "web", DisplayOrder = 3, IsActive = true },
            new AdPlacement { Code = "mobile_home_banner", Name = "Mobil ana səhifə banner", Platform = "mobile", DisplayOrder = 4, IsActive = true }
        };

        foreach (var placement in placements)
        {
            if (!await _context.AdPlacements.AnyAsync(existing => existing.Code == placement.Code, cancellationToken))
                await _context.AdPlacements.AddAsync(placement, cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedPromotionPackagesAsync(CancellationToken cancellationToken)
    {
        var azn = await _context.Currencies
            .AsNoTracking()
            .FirstOrDefaultAsync(currency => currency.Code == "AZN", cancellationToken);

        if (azn is null)
            return;

        // Stage 20C free-promotion foundation: packages are currently free
        // (Price = 0, IsFreeCurrently = true) while the marketplace is early;
        // FuturePrice keeps the intended paid price for later billing. Real
        // payment providers are NOT wired — admin approves free requests.
        var packages = new[]
        {
            new PromotionPackage
            {
                Code = "listing_vip_7_days",
                PackageType = "Vip",
                Name = "VIP elan 7 gün",
                TargetType = "listing",
                PromotionTypeCode = "Vip",
                Price = 0m,
                IsFreeCurrently = true,
                FuturePrice = 5m,
                CurrencyId = azn.Id,
                DurationDays = 7,
                MakesVip = true,
                EnablesVip = true,
                DisplayOrder = 1,
                IsActive = true
            },
            new PromotionPackage
            {
                Code = "listing_vip_15_days",
                PackageType = "Vip",
                Name = "VIP elan 15 gün",
                TargetType = "listing",
                PromotionTypeCode = "Vip",
                Price = 0m,
                IsFreeCurrently = true,
                FuturePrice = 9m,
                CurrencyId = azn.Id,
                DurationDays = 15,
                MakesVip = true,
                EnablesVip = true,
                DisplayOrder = 2,
                IsActive = true
            },
            new PromotionPackage
            {
                Code = "listing_boost_3_days",
                PackageType = "SearchBoost",
                Name = "Elanı irəli çək 3 gün",
                TargetType = "listing",
                PromotionTypeCode = "Bump",
                Price = 0m,
                IsFreeCurrently = true,
                FuturePrice = 3m,
                CurrencyId = azn.Id,
                DurationDays = 3,
                MovesToTop = true,
                EnablesSearchBoost = true,
                DisplayOrder = 3,
                IsActive = true
            },
            new PromotionPackage
            {
                Code = "listing_featured_7_days",
                PackageType = "Featured",
                Name = "Seçilmiş elan 7 gün",
                TargetType = "listing",
                PromotionTypeCode = "Featured",
                Price = 0m,
                IsFreeCurrently = true,
                FuturePrice = 7m,
                CurrencyId = azn.Id,
                DurationDays = 7,
                MakesFeatured = true,
                HighlightsListing = true,
                DisplayOrder = 4,
                IsActive = true
            },
            new PromotionPackage
            {
                Code = "listing_premium_7_days",
                PackageType = "Premium",
                Name = "Premium elan 7 gün",
                TargetType = "listing",
                PromotionTypeCode = "Premium",
                Price = 0m,
                IsFreeCurrently = true,
                FuturePrice = 12m,
                CurrencyId = azn.Id,
                DurationDays = 7,
                MakesVip = true,
                EnablesVip = true,
                EnablesPremium = true,
                EnablesSearchBoost = true,
                MakesFeatured = true,
                HighlightsListing = true,
                MovesToTop = true,
                DisplayOrder = 5,
                IsActive = true
            },
            new PromotionPackage
            {
                Code = "store_premium_monthly",
                PackageType = "StorePremium",
                Name = "Premium mağaza aylıq",
                TargetType = "seller_profile",
                PromotionTypeCode = "Premium",
                Price = 0m,
                IsFreeCurrently = true,
                FuturePrice = 25m,
                CurrencyId = azn.Id,
                DurationDays = 30,
                ListingLimit = 100,
                AllowsStatistics = true,
                AllowsPartRequestOffers = true,
                DisplayOrder = 6,
                IsActive = true
            }
        };

        var existingByCode = await _context.PromotionPackages.IgnoreQueryFilters()
            .Where(package => packages.Select(seed => seed.Code).Contains(package.Code))
            .ToDictionaryAsync(package => package.Code, cancellationToken);

        foreach (var package in packages)
        {
            if (existingByCode.TryGetValue(package.Code, out var current))
            {
                // Idempotent: bring existing DB rows in line with the free-stage
                // catalog. Price rows previously seeded at non-zero switch to
                // free without duplicating rows or losing existing promotion
                // history.
                current.Name = package.Name;
                current.PackageType = package.PackageType;
                current.TargetType = package.TargetType;
                current.PromotionTypeCode = package.PromotionTypeCode;
                current.Price = package.Price;
                current.IsFreeCurrently = package.IsFreeCurrently;
                current.FuturePrice = package.FuturePrice;
                current.CurrencyId = package.CurrencyId;
                current.DurationDays = package.DurationDays;
                current.MakesVip = package.MakesVip;
                current.EnablesVip = package.EnablesVip;
                current.EnablesPremium = package.EnablesPremium;
                current.EnablesSearchBoost = package.EnablesSearchBoost;
                current.MakesFeatured = package.MakesFeatured;
                current.MovesToTop = package.MovesToTop;
                current.HighlightsListing = package.HighlightsListing;
                current.ListingLimit = package.ListingLimit;
                current.AllowsStatistics = package.AllowsStatistics;
                current.AllowsPartRequestOffers = package.AllowsPartRequestOffers;
                current.DisplayOrder = package.DisplayOrder;
                current.IsActive = package.IsActive;
                continue;
            }

            await _context.PromotionPackages.AddAsync(package, cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedSystemSettingsAsync(CancellationToken cancellationToken)
    {
        var settings = new[]
        {
            new SystemSetting { Key = "default_language", Value = "az", ValueType = "string", GroupName = "localization", IsPublic = true, IsEditable = true },
            new SystemSetting { Key = "listing_auto_expire_days", Value = "30", ValueType = "number", GroupName = "listings", IsPublic = false, IsEditable = true },
            new SystemSetting { Key = "max_listing_images", Value = "10", ValueType = "number", GroupName = "listings", IsPublic = false, IsEditable = true },
            new SystemSetting { Key = "max_part_request_images", Value = "5", ValueType = "number", GroupName = "part_requests", IsPublic = false, IsEditable = true },
            new SystemSetting { Key = "support_whatsapp_number", Value = string.Empty, ValueType = "string", GroupName = "support", IsPublic = true, IsEditable = true }
        };

        foreach (var setting in settings)
        {
            if (!await _context.SystemSettings.AnyAsync(existing => existing.Key == setting.Key, cancellationToken))
                await _context.SystemSettings.AddAsync(setting, cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}
