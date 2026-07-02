using AutoParts.Core.Entities.Admin;
using AutoParts.Core.Entities.Common;
using AutoParts.Core.Entities.Messaging;
using AutoParts.Core.Entities.Parts;
using AutoParts.Core.Entities.Payments;
using AutoParts.Core.Entities.Promotions;
using AutoParts.Core.Entities.Sellers;
using AutoParts.Core.Entities.Vehicle;
using AutoParts.Core.Entities.Localization;
using AutoParts.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Data.Seed;

public class DataSeeder : IDataSeeder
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
        await SeedBrandsAsync(cancellationToken);
        await SeedPartCategoriesAsync(cancellationToken);
        await SeedPartSubCategoriesAsync(cancellationToken);
        await SeedPartAliasesAsync(cancellationToken);
        await SeedCatalogTranslationsAsync(cancellationToken);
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
        var cities = new[]
        {
            new City { Name = "Bakı", Slug = "baki", DisplayOrder = 1, IsActive = true },
            new City { Name = "Sumqayıt", Slug = "sumqayit", DisplayOrder = 2, IsActive = true },
            new City { Name = "Gəncə", Slug = "gence", DisplayOrder = 3, IsActive = true },
            new City { Name = "Lənkəran", Slug = "lenkeran", DisplayOrder = 4, IsActive = true },
            new City { Name = "Şəki", Slug = "seki", DisplayOrder = 5, IsActive = true }
        };

        foreach (var city in cities)
        {
            if (!await _context.Cities.AnyAsync(existing => existing.Slug == city.Slug, cancellationToken))
                await _context.Cities.AddAsync(city, cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedBrandsAsync(CancellationToken cancellationToken)
    {
        var brands = new[]
        {
            new Brand { Name = "BMW", Slug = "bmw", DisplayOrder = 1, IsActive = true },
            new Brand { Name = "Mercedes-Benz", Slug = "mercedes-benz", DisplayOrder = 2, IsActive = true },
            new Brand { Name = "Toyota", Slug = "toyota", DisplayOrder = 3, IsActive = true },
            new Brand { Name = "Hyundai", Slug = "hyundai", DisplayOrder = 4, IsActive = true },
            new Brand { Name = "Kia", Slug = "kia", DisplayOrder = 5, IsActive = true }
        };

        foreach (var brand in brands)
        {
            if (!await _context.Brands.AnyAsync(existing => existing.Slug == brand.Slug, cancellationToken))
                await _context.Brands.AddAsync(brand, cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedPartCategoriesAsync(CancellationToken cancellationToken)
    {
        var categories = new[]
        {
            new PartCategory { Name = "Mühərrik", Slug = "muherrik", DisplayOrder = 1, IsActive = true },
            new PartCategory { Name = "Kuzov", Slug = "kuzov", DisplayOrder = 2, IsActive = true },
            new PartCategory { Name = "Elektrik", Slug = "elektrik", DisplayOrder = 3, IsActive = true },
            new PartCategory { Name = "Asqı", Slug = "asqi", DisplayOrder = 4, IsActive = true },
            new PartCategory { Name = "Əyləc", Slug = "eylec", DisplayOrder = 5, IsActive = true }
        };

        foreach (var category in categories)
        {
            if (!await _context.PartCategories.AnyAsync(existing => existing.Slug == category.Slug, cancellationToken))
                await _context.PartCategories.AddAsync(category, cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedPartSubCategoriesAsync(CancellationToken cancellationToken)
    {
        var categories = await _context.PartCategories
            .Where(category => category.IsActive)
            .ToDictionaryAsync(category => category.Slug, cancellationToken);

        var subCategories = new[]
        {
            ("muherrik", "Starter", "starter", 1),
            ("muherrik", "Generator", "generator", 2),
            ("muherrik", "Radiator", "radiator", 3),
            ("muherrik", "Turbo", "turbo", 4),
            ("kuzov", "Far", "far", 1),
            ("kuzov", "Qapı", "qapi", 2),
            ("kuzov", "Bamper", "bamper", 3),
            ("elektrik", "ABS blok", "abs-blok", 1),
            ("asqi", "Amortizator", "amortizator", 1),
            ("asqi", "Sükan reykası", "sukan-reykasi", 2),
            ("eylec", "Əyləc qəlibi", "eylec-qelibi", 1)
        };

        foreach (var (categorySlug, name, slug, order) in subCategories)
        {
            if (!categories.TryGetValue(categorySlug, out var category))
                continue;

            if (await _context.PartSubCategories.AnyAsync(
                    existing => existing.PartCategoryId == category.Id && existing.Slug == slug,
                    cancellationToken))
            {
                continue;
            }

            await _context.PartSubCategories.AddAsync(
                new PartSubCategory
                {
                    PartCategoryId = category.Id,
                    Name = name,
                    Slug = slug,
                    DisplayOrder = order,
                    IsActive = true
                },
                cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedPartAliasesAsync(CancellationToken cancellationToken)
    {
        var subCategories = await _context.PartSubCategories
            .Include(subCategory => subCategory.PartCategory)
            .Where(subCategory => subCategory.IsActive)
            .ToDictionaryAsync(subCategory => subCategory.Slug, cancellationToken);

        var aliases = new[]
        {
            ("eylec-qelibi", "az", "Əyləc qəlibi"),
            ("eylec-qelibi", "az", "nakladka"),
            ("eylec-qelibi", "az", "kolodka"),
            ("eylec-qelibi", "ru", "накладка"),
            ("eylec-qelibi", "en", "brake pad"),
            ("eylec-qelibi", "en", "brake pads"),
            ("far", "az", "Far"),
            ("far", "az", "Faralar"),
            ("far", "ru", "фара"),
            ("far", "en", "headlight"),
            ("far", "en", "headlights"),
            ("amortizator", "az", "Amortizator"),
            ("amortizator", "az", "amartizator"),
            ("amortizator", "ru", "амортизатор"),
            ("amortizator", "en", "shock absorber"),
            ("sukan-reykasi", "az", "Sükan reykası"),
            ("sukan-reykasi", "az", "rulevoy reyka"),
            ("sukan-reykasi", "az", "rulevaya reyka"),
            ("sukan-reykasi", "ru", "рулевая рейка"),
            ("sukan-reykasi", "en", "steering rack"),
            ("radiator", "az", "Radiator"),
            ("radiator", "ru", "радиатор"),
            ("radiator", "en", "radiator"),
            ("qapi", "az", "Qapı"),
            ("qapi", "ru", "дверь"),
            ("qapi", "en", "door"),
            ("bamper", "az", "Bamper"),
            ("bamper", "ru", "бампер"),
            ("bamper", "en", "bumper"),
            ("abs-blok", "az", "ABS blok"),
            ("abs-blok", "ru", "блок ABS"),
            ("abs-blok", "en", "ABS module"),
            ("starter", "az", "Starter"),
            ("starter", "ru", "стартер"),
            ("starter", "en", "starter"),
            ("generator", "az", "Generator"),
            ("generator", "ru", "генератор"),
            ("generator", "en", "alternator"),
            ("turbo", "az", "Turbo"),
            ("turbo", "ru", "турбина"),
            ("turbo", "en", "turbo"),
            ("turbo", "en", "turbocharger")
        };

        foreach (var (subCategorySlug, languageCode, keyword) in aliases)
        {
            if (!subCategories.TryGetValue(subCategorySlug, out var subCategory))
                continue;

            var normalized = NormalizeCatalogKeyword(keyword);
            if (await _context.PartAliases.AnyAsync(
                    existing => existing.PartSubCategoryId == subCategory.Id &&
                        existing.LanguageCode == languageCode &&
                        existing.NormalizedKeyword == normalized,
                    cancellationToken))
            {
                continue;
            }

            await _context.PartAliases.AddAsync(
                new PartAlias
                {
                    PartCategoryId = subCategory.PartCategoryId,
                    PartSubCategoryId = subCategory.Id,
                    Keyword = keyword,
                    NormalizedKeyword = normalized,
                    LanguageCode = languageCode,
                    IsActive = true
                },
                cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedCatalogTranslationsAsync(CancellationToken cancellationToken)
    {
        var languages = await _context.Languages
            .Where(language => language.IsActive)
            .ToDictionaryAsync(language => language.Code, cancellationToken);

        foreach (var (slug, values) in CategoryTranslations())
        {
            var category = await _context.PartCategories
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.Slug == slug, cancellationToken);

            if (category is null)
                continue;

            foreach (var (languageCode, value) in values)
                await EnsureEntityTranslationAsync(
                    languages,
                    nameof(PartCategory),
                    category.Id,
                    "Name",
                    languageCode,
                    value,
                    cancellationToken);
        }

        foreach (var (slug, values) in SubCategoryTranslations())
        {
            var subCategory = await _context.PartSubCategories
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.Slug == slug, cancellationToken);

            if (subCategory is null)
                continue;

            foreach (var (languageCode, value) in values)
                await EnsureEntityTranslationAsync(
                    languages,
                    nameof(PartSubCategory),
                    subCategory.Id,
                    "Name",
                    languageCode,
                    value,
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

    private static Dictionary<string, Dictionary<string, string>> CategoryTranslations()
    {
        return new Dictionary<string, Dictionary<string, string>>
        {
            ["muherrik"] = new() { ["az"] = "Mühərrik hissələri", ["ru"] = "Детали двигателя", ["en"] = "Engine parts" },
            ["kuzov"] = new() { ["az"] = "Kuzov hissələri", ["ru"] = "Кузовные детали", ["en"] = "Body parts" },
            ["elektrik"] = new() { ["az"] = "Elektrik sistemi", ["ru"] = "Электрика", ["en"] = "Electrical system" },
            ["asqi"] = new() { ["az"] = "Asqı və sükan sistemi", ["ru"] = "Подвеска и рулевое управление", ["en"] = "Suspension and steering" },
            ["eylec"] = new() { ["az"] = "Əyləc sistemi", ["ru"] = "Тормозная система", ["en"] = "Brake system" }
        };
    }

    private static Dictionary<string, Dictionary<string, string>> SubCategoryTranslations()
    {
        return new Dictionary<string, Dictionary<string, string>>
        {
            ["starter"] = new() { ["az"] = "Starter", ["ru"] = "Стартер", ["en"] = "Starter" },
            ["generator"] = new() { ["az"] = "Generator", ["ru"] = "Генератор", ["en"] = "Alternator" },
            ["radiator"] = new() { ["az"] = "Radiator", ["ru"] = "Радиатор", ["en"] = "Radiator" },
            ["turbo"] = new() { ["az"] = "Turbo", ["ru"] = "Турбина", ["en"] = "Turbocharger" },
            ["far"] = new() { ["az"] = "Faralar", ["ru"] = "Фары", ["en"] = "Headlights" },
            ["qapi"] = new() { ["az"] = "Qapı", ["ru"] = "Дверь", ["en"] = "Door" },
            ["bamper"] = new() { ["az"] = "Bamper", ["ru"] = "Бампер", ["en"] = "Bumper" },
            ["abs-blok"] = new() { ["az"] = "ABS blok", ["ru"] = "Блок ABS", ["en"] = "ABS module" },
            ["amortizator"] = new() { ["az"] = "Amortizator", ["ru"] = "Амортизатор", ["en"] = "Shock absorber" },
            ["sukan-reykasi"] = new() { ["az"] = "Sükan reykası", ["ru"] = "Рулевая рейка", ["en"] = "Steering rack" },
            ["eylec-qelibi"] = new() { ["az"] = "Əyləc qəlibi", ["ru"] = "Накладки", ["en"] = "Brake pads" }
        };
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

        var packages = new[]
        {
            new PromotionPackage
            {
                Code = "listing_vip_7_days",
                Name = "VIP elan 7 gün",
                TargetType = "listing",
                Price = 5m,
                CurrencyId = azn.Id,
                DurationDays = 7,
                MakesVip = true,
                DisplayOrder = 1,
                IsActive = true
            },
            new PromotionPackage
            {
                Code = "listing_boost_3_days",
                Name = "Elanı irəli çək 3 gün",
                TargetType = "listing",
                Price = 3m,
                CurrencyId = azn.Id,
                DurationDays = 3,
                MovesToTop = true,
                DisplayOrder = 2,
                IsActive = true
            },
            new PromotionPackage
            {
                Code = "listing_featured_7_days",
                Name = "Seçilmiş elan 7 gün",
                TargetType = "listing",
                Price = 7m,
                CurrencyId = azn.Id,
                DurationDays = 7,
                MakesFeatured = true,
                HighlightsListing = true,
                DisplayOrder = 3,
                IsActive = true
            },
            new PromotionPackage
            {
                Code = "store_premium_monthly",
                Name = "Premium mağaza aylıq",
                TargetType = "seller_profile",
                Price = 25m,
                CurrencyId = azn.Id,
                DurationDays = 30,
                ListingLimit = 100,
                AllowsStatistics = true,
                AllowsPartRequestOffers = true,
                DisplayOrder = 4,
                IsActive = true
            }
        };

        foreach (var package in packages)
        {
            if (!await _context.PromotionPackages.AnyAsync(existing => existing.Code == package.Code, cancellationToken))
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
