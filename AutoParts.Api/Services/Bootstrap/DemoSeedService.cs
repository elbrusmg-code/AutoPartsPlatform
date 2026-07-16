using AutoParts.Api.Common.Options;
using AutoParts.Business.Features.Identity.Interfaces;
using AutoParts.Core.Entities.Admin;
using AutoParts.Core.Entities.Common;
using AutoParts.Core.Entities.Identity;
using AutoParts.Core.Entities.Listings;
using AutoParts.Core.Entities.Parts;
using AutoParts.Core.Entities.Payments;
using AutoParts.Core.Entities.Promotions;
using AutoParts.Core.Entities.Requests;
using AutoParts.Core.Entities.Sellers;
using AutoParts.Core.Entities.Vehicle;
using AutoParts.Core.Enums;
using AutoParts.Data.UnitOfWork.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AutoParts.Api.Services.Bootstrap;

public class DemoSeedService : IDemoSeedService
{
    private const string DemoPassword = "Demo12345!";

    private readonly DemoSeedOptions _options;
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _environment;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<DemoSeedService> _logger;

    public DemoSeedService(
        IOptions<DemoSeedOptions> options,
        IConfiguration configuration,
        IWebHostEnvironment environment,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        ILogger<DemoSeedService> logger)
    {
        _options = options.Value;
        _configuration = configuration;
        _environment = environment;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (!_environment.IsDevelopment())
        {
            _logger.LogInformation("Demo seed skipped outside Development environment.");
            return;
        }

        var isDemoSeedEnabled = _options.Enabled ||
            _configuration.GetValue<bool>("SeedOptions:EnableDemoSeed");

        if (!isDemoSeedEnabled)
        {
            _logger.LogInformation("Demo seed is disabled.");
            return;
        }

        var context = await EnsurePrerequisitesAsync(cancellationToken);

        if (_options.IncludeUsers)
            await EnsureDemoUsersAsync(context, cancellationToken);
        else
            await LoadExistingDemoUsersAsync(context, cancellationToken);

        if (_options.IncludeListings || _options.IncludePartRequests || _options.IncludeReports)
            await EnsureDemoSellersAsync(context, cancellationToken);

        if (_options.IncludeListings)
            await EnsureDemoListingsAsync(context, cancellationToken);

        await EnsurePromotionPackagesAsync(context, cancellationToken);

        if (_options.IncludePartRequests)
            await EnsureDemoPartRequestsAndOffersAsync(context, cancellationToken);

        if (_options.IncludePayments)
            await EnsureDemoPaymentsAsync(context, cancellationToken);

        if (_options.IncludeReports)
            await EnsureDemoReportsAndLogsAsync(context, cancellationToken);

        _logger.LogInformation("Development demo seed completed.");
    }

    private async Task<DemoSeedContext> EnsurePrerequisitesAsync(CancellationToken cancellationToken)
    {
        var context = new DemoSeedContext
        {
            Currency = await EnsureCurrencyAsync(cancellationToken),
            Baku = await EnsureCityAsync("Baki", "baki", 1, cancellationToken),
            Ganja = await EnsureCityAsync("Ganja", "ganja", 2, cancellationToken),
            PartCategory = await EnsurePartCategoryAsync(cancellationToken),
            PaymentProvider = await EnsurePaymentProviderAsync(cancellationToken)
        };

        foreach (var (code, name, order) in new[]
        {
            ("store", "Store", 1),
            ("auto_service", "Auto Service", 2),
            ("salvage_yard", "Salvage Yard", 3),
            ("official_dealer", "Official Dealer", 4),
            ("individual", "Individual", 5)
        })
        {
            context.SellerProfileTypes[code] = await EnsureSellerProfileTypeAsync(
                code,
                name,
                order,
                cancellationToken);
        }

        foreach (var (name, slug, order) in new[]
        {
            ("BMW", "bmw", 1),
            ("Mercedes-Benz", "mercedes-benz", 2),
            ("Toyota", "toyota", 3),
            ("Hyundai", "hyundai", 4),
            ("Kia", "kia", 5)
        })
        {
            context.Brands[slug] = await EnsureBrandAsync(name, slug, order, cancellationToken);
        }

        foreach (var (code, name, order) in new[]
        {
            ("fake_listing", "Fake listing", 1),
            ("wrong_price", "Wrong price", 2),
            ("duplicate", "Duplicate listing", 3),
            ("inappropriate_content", "Inappropriate content", 4)
        })
        {
            context.ReportReasons[code] = await EnsureReportReasonAsync(
                code,
                name,
                order,
                cancellationToken);
        }

        return context;
    }

    private async Task EnsureDemoUsersAsync(
        DemoSeedContext context,
        CancellationToken cancellationToken)
    {
        context.CustomerUser = await EnsureUserAsync(
            "demo.customer@autoparts.local",
            "Demo Customer",
            UserRoleType.User,
            cancellationToken);

        context.SellerUser = await EnsureUserAsync(
            "demo.seller@autoparts.local",
            "Demo Seller",
            UserRoleType.Seller,
            cancellationToken);

        context.AdminUser = await EnsureUserAsync(
            "demo.admin@autoparts.local",
            "Demo Admin",
            UserRoleType.Admin,
            cancellationToken);
    }

    private async Task LoadExistingDemoUsersAsync(
        DemoSeedContext context,
        CancellationToken cancellationToken)
    {
        context.CustomerUser = await FindUserByEmailAsync("demo.customer@autoparts.local", cancellationToken);
        context.SellerUser = await FindUserByEmailAsync("demo.seller@autoparts.local", cancellationToken);
        context.AdminUser = await FindUserByEmailAsync("demo.admin@autoparts.local", cancellationToken);
    }

    private async Task EnsureDemoSellersAsync(
        DemoSeedContext context,
        CancellationToken cancellationToken)
    {
        var sellers = new[] { new DemoSeller(
            "AutoParts Demo Store", "demo-parts-store", "store",
            ModerationStatus.Approved, true, false, context.Baku.Id,
            "+994501110001", "OEM və alternativ ehtiyat hissələri üçün demo mağaza.") };

        foreach (var seller in sellers)
        {
            var profile = await _unitOfWork.Repository<SellerProfile>()
                .Query()
                .FirstOrDefaultAsync(item => item.Slug == seller.Slug, cancellationToken);

            if (profile is null)
            {
                profile = new SellerProfile
                {
                    OwnerUserId = context.SellerUser?.Id,
                    SellerProfileTypeId = context.SellerProfileTypes[seller.TypeCode].Id,
                    Name = seller.Name,
                    Slug = seller.Slug,
                    Description = seller.Description,
                    LogoUrl = $"/uploads/demo/{seller.Slug}-logo.webp",
                    CoverImageUrl = $"/uploads/demo/{seller.Slug}-cover.webp",
                    PhoneNumber = seller.PhoneNumber,
                    WhatsAppNumber = seller.PhoneNumber,
                    Email = $"contact@{seller.Slug}.local",
                    CityId = seller.CityId,
                    AddressLine = seller.CityId == context.Ganja.Id
                        ? "Ganja demo branch"
                        : "Baku demo branch",
                    Status = seller.Status,
                    IsVerified = seller.IsVerified,
                    IsPremium = seller.IsPremium,
                    IsActive = seller.Status != ModerationStatus.Blocked,
                    ApprovedAt = seller.Status == ModerationStatus.Approved ? DateTime.UtcNow.AddDays(-10) : null,
                    CreatedAt = DateTime.UtcNow.AddDays(-20)
                };

                await _unitOfWork.Repository<SellerProfile>().AddAsync(profile, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            context.Sellers[seller.Slug] = profile;

            await EnsureSellerBranchAsync(profile, context, cancellationToken);
            await EnsureSellerWorkingHoursAsync(profile, cancellationToken);
        }
    }

    private async Task EnsureDemoListingsAsync(
        DemoSeedContext context,
        CancellationToken cancellationToken)
    {
        var listings = new[]
        {
            new DemoListing("BMW E60/E61 N54 su nasosu", "demo-bmw-e60-water-pump", "Elektrik su nasosu", "bmw", "demo-parts-store", ListingStatus.Approved, 280m, false, false),
            new DemoListing("BMW F30 sol LED fara", "demo-bmw-f30-led-headlight", "Sol LED fara", "bmw", "demo-parts-store", ListingStatus.Approved, 650m, true, false),
            new DemoListing("Mercedes W211 radiator", "demo-mercedes-w211-radiator", "Radiator", "mercedes-benz", "demo-parts-store", ListingStatus.Approved, 190m, false, true)
        };

        foreach (var demo in listings)
        {
            var listing = await _unitOfWork.Repository<Listing>()
                .Query()
                .Include(item => item.Images)
                .Include(item => item.Contact)
                .FirstOrDefaultAsync(item => item.Slug == demo.Slug, cancellationToken);

            if (listing is null)
            {
                context.Sellers.TryGetValue(demo.SellerSlug, out var seller);
                context.Brands.TryGetValue(demo.BrandSlug, out var brand);

                listing = new Listing
                {
                    OwnerUserId = context.SellerUser?.Id,
                    SellerProfileId = seller?.Id,
                    Title = demo.Title,
                    Slug = demo.Slug,
                    Description = $"Demo listing for frontend testing: {demo.Title}.",
                    PartName = demo.PartName,
                    Price = demo.Price,
                    CurrencyId = context.Currency.Id,
                    CityId = context.Baku.Id,
                    PartCategoryId = context.PartCategory.Id,
                    BrandId = brand?.Id,
                    ConditionName = "used original",
                    Status = demo.Status,
                    IsNegotiable = true,
                    IsFeatured = demo.IsFeatured,
                    IsVip = demo.IsVip,
                    ViewCount = demo.Status == ListingStatus.Approved ? 25 : 2,
                    ApprovedAt = demo.Status == ListingStatus.Approved ? DateTime.UtcNow.AddDays(-5) : null,
                    RejectedAt = demo.Status == ListingStatus.Rejected ? DateTime.UtcNow.AddDays(-2) : null,
                    RejectionReason = demo.Status == ListingStatus.Rejected ? "Demo rejected listing" : null,
                    ExpiresAt = DateTime.UtcNow.AddDays(30),
                    CreatedAt = DateTime.UtcNow.AddDays(-8)
                };

                await _unitOfWork.Repository<Listing>().AddAsync(listing, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            context.Listings[demo.Slug] = listing;

            await EnsureListingContactAsync(listing, cancellationToken);
            await EnsureListingImageAsync(listing, demo.Slug, cancellationToken);
        }

        await EnsureListingCompatibilityDemoAsync(context, cancellationToken);
    }

    private async Task EnsureDemoPartRequestsAndOffersAsync(
        DemoSeedContext context,
        CancellationToken cancellationToken)
    {
        var requests = new[]
        {
            new DemoPartRequest("demo-pr-bmw-f30-sol-fara", "BMW F30 sol fara lazimdir", "bmw", PartRequestStatus.Open, 300m),
            new DemoPartRequest("demo-pr-prius-batareya-modulu", "Prius batareya modulu axtariram", "toyota", PartRequestStatus.OfferReceived, 450m),
            new DemoPartRequest("demo-pr-w211-radiator", "W211 radiator tecili lazimdir", "mercedes-benz", PartRequestStatus.Open, 220m),
            new DemoPartRequest("demo-pr-sonata-bufer", "Sonata on bufer lazimdir", "hyundai", PartRequestStatus.Closed, 180m),
            new DemoPartRequest("demo-pr-kia-sportage-guzgu", "Kia Sportage sag guzgu axtariram", "kia", PartRequestStatus.Cancelled, 140m)
        };

        foreach (var demo in requests)
        {
            var request = await _unitOfWork.Repository<PartRequest>()
                .Query()
                .Include(item => item.Images)
                .FirstOrDefaultAsync(item => item.AlternativeCode == demo.Code, cancellationToken);

            if (request is null)
            {
                context.Brands.TryGetValue(demo.BrandSlug, out var brand);

                request = new PartRequest
                {
                    UserId = context.CustomerUser?.Id,
                    ContactName = "Demo Customer",
                    PhoneNumber = "+994501119999",
                    WhatsAppNumber = "+994501119999",
                    Email = "demo.customer@autoparts.local",
                    CityId = context.Baku.Id,
                    BrandId = brand?.Id,
                    PartCategoryId = context.PartCategory.Id,
                    PartName = demo.PartName,
                    Description = $"Demo part request for testing: {demo.PartName}.",
                    AlternativeCode = demo.Code,
                    PreferredConditionName = "any",
                    MaxBudget = demo.MaxBudget,
                    CurrencyId = context.Currency.Id,
                    Status = demo.Status,
                    ExpiresAt = DateTime.UtcNow.AddDays(14),
                    AllowWhatsAppContact = true,
                    AllowPhoneContact = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-3)
                };

                await _unitOfWork.Repository<PartRequest>().AddAsync(request, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            await EnsurePartRequestImageAsync(request, demo.Code, cancellationToken);

            if (request.Status is PartRequestStatus.Open or PartRequestStatus.OfferReceived)
                await EnsureSellerOfferAsync(request, context, cancellationToken);
        }
    }

    private async Task EnsureListingCompatibilityDemoAsync(DemoSeedContext context, CancellationToken ct)
    {
        var bmw = context.Brands["bmw"];
        var model = await _unitOfWork.Repository<CarModel>().Query().FirstAsync(x => x.BrandId == bmw.Id && x.Name == "5 Series", ct);
        var generation = await _unitOfWork.Repository<CarGeneration>().Query().FirstAsync(x => x.CarModelId == model.Id && x.Name == "E60/E61", ct);
        var bodies = await _unitOfWork.Repository<BodyCode>().Query().Where(x => x.CarGenerationId == generation.Id && (x.Code == "E60" || x.Code == "E61")).ToListAsync(ct);
        var engine = await _unitOfWork.Repository<EngineCode>().Query().FirstAsync(x => x.CarModelId == model.Id && x.Code == "N54", ct);
        var listing = context.Listings["demo-bmw-e60-water-pump"];
        listing.BrandId=bmw.Id; listing.CarModelId=model.Id; listing.CarGenerationId=generation.Id;
        listing.BodyCodeId=bodies.First(x=>x.Code=="E60").Id; listing.EngineCodeId=engine.Id;
        listing.YearFrom=2004; listing.YearTo=2010;
        listing.OemCode="11517586925, 11517632426";
        listing.AlternativeCode="PIERBURG-7.02851.20.0, WP-BMW-N54";
        _unitOfWork.Repository<Listing>().Update(listing);
        await _unitOfWork.SaveChangesAsync(ct);
        foreach(var body in bodies)
        {
            if(await _unitOfWork.Repository<ListingFitment>().AnyAsync(x=>x.ListingId==listing.Id&&x.BodyCodeId==body.Id,ct))continue;
            await _unitOfWork.Repository<ListingFitment>().AddAsync(new ListingFitment{ListingId=listing.Id,BrandId=bmw.Id,CarModelId=model.Id,CarGenerationId=generation.Id,BodyCodeId=body.Id,EngineCodeId=engine.Id,YearFrom=2004,YearTo=body.Code=="E60"?2009:2010,IsPrimary=body.Code=="E60"},ct);
        }
        await _unitOfWork.SaveChangesAsync(ct);
    }

    private async Task EnsurePromotionPackagesAsync(DemoSeedContext context, CancellationToken ct)
    {
        var products = new[]
        {
            new PromotionProductSeed("manual_bump","Elanı yuxarı çək","Hər istifadə 1 haqq çıxır və elan yuxarı qalxır.","ManualBump","listing",false,false,false,false),
            new PromotionProductSeed("auto_bump","Avtomatik yuxarı çəkmə","Elanı seçilmiş interval üzrə avtomatik yuxarı qaldırır.","AutoBump","listing",false,false,false,false),
            new PromotionProductSeed("vip_listing","VIP elan","VIP nişanı və VIP elan blokunda görünmə.","Vip","listing",true,false,false,false),
            new PromotionProductSeed("premium_listing","Premium elan","Premium nişanı, Premium blok və axtarış üstünlüyü.","Premium","listing",true,true,true,true),
            new PromotionProductSeed("premium_store","Premium mağaza","Premium mağaza nişanı, prioritet görünmə və bump haqları.","StorePremium","seller_profile",false,true,false,true)
        };
        var plans = new List<PromotionPlanSeed>
        {
            new("manual_bump","manual_30","30 haqq",15m,null,30,null,null,false,false,false,false),
            new("manual_bump","manual_40","40 haqq",20m,null,40,null,null,false,false,false,false),
            new("manual_bump","manual_50","50 haqq",25m,null,50,null,null,false,false,false,false),
            new("manual_bump","manual_75","75 haqq",37.50m,null,75,null,null,false,false,false,false)
        };
        foreach(var days in new[]{1,3,7,15,30}){var interval=days<=3?180:360;plans.Add(new("auto_bump",$"auto_{days}d",$"{days} gün",days*5m,days,null,interval,days*(1440/interval),false,false,false,false));}
        foreach(var days in new[]{1,5,15,30})plans.Add(new("vip_listing",$"vip_plan_{days}d",$"{days} gün",days*2m,days,null,null,null,true,false,false,false));
        foreach(var days in new[]{1,5,15,30})plans.Add(new("premium_listing",$"premium_plan_{days}d",$"{days} gün",days*3m,days,null,null,null,true,true,true,true));
        plans.Add(new("premium_store","store_plan_30d","30 gün",30m,30,30,null,null,false,true,false,true));
        var cleanCodes=products.Select(x=>x.Code).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var legacyPackages=await _unitOfWork.Repository<PromotionPackage>().Query().Where(x=>!cleanCodes.Contains(x.Code)&&x.IsActive).ToListAsync(ct);
        foreach(var legacy in legacyPackages){legacy.IsActive=false;legacy.IsDeleted=true;legacy.DeletedAt=DateTime.UtcNow;_unitOfWork.Repository<PromotionPackage>().Update(legacy);}
        var order=1;
        var packageMap=new Dictionary<string,PromotionPackage>(StringComparer.OrdinalIgnoreCase);
        foreach(var product in products)
        {
            var existing=await _unitOfWork.Repository<PromotionPackage>().Query().FirstOrDefaultAsync(x=>x.Code==product.Code,ct);
            var isNew=existing is null;
            if(isNew){existing=new PromotionPackage{Code=product.Code};await _unitOfWork.Repository<PromotionPackage>().AddAsync(existing,ct);}
            var package=existing!;
            package.Name=product.Name;package.Description=product.Description;package.PackageType=product.PackageType;package.TargetType=product.TargetType;package.PromotionTypeCode=product.PackageType;
            package.Price=0;package.IsFreeCurrently=true;package.CurrencyId=context.Currency.Id;package.DurationDays=null;package.ManualBumpCreditAmount=null;package.AutoBumpIntervalMinutes=null;package.AutoBumpMaxCount=null;
            package.EnablesVip=product.Vip;package.MakesVip=product.Vip;package.EnablesPremium=product.Premium;package.EnablesSearchBoost=product.SearchBoost;package.MakesFeatured=product.Featured;package.HighlightsListing=product.Premium;
            package.DisplayOrder=order++;package.DisplayPriority=product.Premium?10:product.Vip?5:1;package.Notes=product.Description;package.IsActive=true;
            if(!isNew)_unitOfWork.Repository<PromotionPackage>().Update(package);
            await _unitOfWork.SaveChangesAsync(ct);packageMap[product.Code]=package;
        }
        var planOrder=new Dictionary<string,int>();
        foreach(var seed in plans)
        {
            var existing=await _unitOfWork.Repository<PromotionPackagePlan>().Query().FirstOrDefaultAsync(x=>x.Code==seed.Code,ct);var isNew=existing is null;
            if(isNew){existing=new PromotionPackagePlan{Code=seed.Code};await _unitOfWork.Repository<PromotionPackagePlan>().AddAsync(existing,ct);}var plan=existing!;var product=products.Single(x=>x.Code==seed.PackageCode);
            plan.PromotionPackageId=packageMap[seed.PackageCode].Id;plan.Label=seed.Label;plan.Price=seed.Price;plan.CurrencyId=context.Currency.Id;plan.DurationDays=seed.DurationDays;plan.ManualBumpCreditAmount=seed.Credits;
            plan.AutoBumpIntervalMinutes=seed.Interval;plan.AutoBumpMaxCount=seed.MaxCount;plan.EnablesVip=seed.Vip;plan.EnablesPremium=seed.Premium;plan.EnablesSearchBoost=seed.SearchBoost;plan.MakesFeatured=seed.Featured;plan.HighlightsListing=seed.Premium;
            plan.IsPopular=seed.Label is "7 gün" or "50 haqq";plan.IsRecommended=seed.Label is "30 gün" or "40 haqq";plan.DisplayOrder=planOrder[seed.PackageCode]=planOrder.GetValueOrDefault(seed.PackageCode)+1;plan.IsActive=true;plan.Notes=BuildBenefitText(product,seed);
            if(!isNew)_unitOfWork.Repository<PromotionPackagePlan>().Update(plan);
        }
        var configuredPlanCodes=plans.Select(x=>x.Code).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var obsoletePlans=await _unitOfWork.Repository<PromotionPackagePlan>().Query().Where(x=>!configuredPlanCodes.Contains(x.Code)&&packageMap.Values.Select(p=>p.Id).Contains(x.PromotionPackageId)&&x.IsActive).ToListAsync(ct);
        foreach(var obsolete in obsoletePlans){obsolete.IsActive=false;obsolete.IsDeleted=true;obsolete.DeletedAt=DateTime.UtcNow;_unitOfWork.Repository<PromotionPackagePlan>().Update(obsolete);}
        await _unitOfWork.SaveChangesAsync(ct);
    }

    private static string BuildBenefitText(PromotionProductSeed product,PromotionPlanSeed p)=>product.PackageType switch{"ManualBump"=>$"{p.Credits} elan qaldırma haqqı","AutoBump"=>$"Hər {p.Interval/60} saat · maksimum {p.MaxCount} dəfə","Vip"=>"VIP nişanı və VIP elan bloku","Premium"=>"Premium nişanı · Premium blok · axtarış üstünlüyü","StorePremium"=>$"Premium mağaza · prioritet görünmə · {p.Credits} bump haqqı",_=>p.Label};

    private sealed record PromotionProductSeed(string Code,string Name,string Description,string PackageType,string TargetType,bool Vip,bool Premium,bool SearchBoost,bool Featured);
    private sealed record PromotionPlanSeed(string PackageCode,string Code,string Label,decimal Price,int? DurationDays,int? Credits,int? Interval,int? MaxCount,bool Vip,bool Premium,bool SearchBoost,bool Featured);

    private async Task EnsureDemoPaymentsAsync(
        DemoSeedContext context,
        CancellationToken cancellationToken)
    {
        var payments = new[]
        {
            new DemoPayment("DEMO-PAY-0001", "listing_promotion", "pending", 5m),
            new DemoPayment("DEMO-PAY-0002", "seller_subscription", "paid", 25m),
            new DemoPayment("DEMO-PAY-0003", "ad_campaign", "failed", 15m),
            new DemoPayment("DEMO-PAY-0004", "listing_promotion", "cancelled", 7m)
        };

        foreach (var demo in payments)
        {
            if (await _unitOfWork.Repository<PaymentTransaction>()
                .AnyAsync(item => item.TransactionNumber == demo.TransactionNumber, cancellationToken))
            {
                continue;
            }

            var payment = new PaymentTransaction
            {
                PaymentProviderId = context.PaymentProvider.Id,
                TransactionNumber = demo.TransactionNumber,
                PurposeType = demo.PurposeType,
                Amount = demo.Amount,
                CurrencyId = context.Currency.Id,
                StatusCode = demo.StatusCode,
                ProviderReference = $"DEMO-REF-{demo.TransactionNumber}",
                UserId = context.SellerUser?.Id ?? context.CustomerUser?.Id,
                PaidAt = demo.StatusCode == "paid" ? DateTime.UtcNow.AddDays(-1) : null,
                FailedAt = demo.StatusCode == "failed" ? DateTime.UtcNow.AddDays(-1) : null,
                FailureReason = demo.StatusCode == "failed" ? "Demo failed payment" : null,
                CreatedAt = DateTime.UtcNow.AddDays(-2)
            };

            await _unitOfWork.Repository<PaymentTransaction>().AddAsync(payment, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task EnsureDemoReportsAndLogsAsync(
        DemoSeedContext context,
        CancellationToken cancellationToken)
    {
        var targetListings = context.Listings.Values.ToList();
        if (targetListings.Count == 0)
        {
            targetListings = await _unitOfWork.Repository<Listing>()
                .Query()
                .Take(4)
                .ToListAsync(cancellationToken);
        }

        var reportDemos = new[]
        {
            ("fake_listing", "Demo report: suspected fake listing"),
            ("wrong_price", "Demo report: wrong price"),
            ("duplicate", "Demo report: duplicate listing"),
            ("inappropriate_content", "Demo report: inappropriate content")
        };

        for (var index = 0; index < reportDemos.Length && index < targetListings.Count; index++)
        {
            var listing = targetListings[index];
            var (reasonCode, description) = reportDemos[index];
            var reason = context.ReportReasons[reasonCode];

            var exists = await _unitOfWork.Repository<Report>()
                .AnyAsync(
                    item => item.TargetEntityName == nameof(Listing) &&
                        item.TargetEntityId == listing.Id &&
                        item.ReportReasonTypeId == reason.Id &&
                        item.Description == description,
                    cancellationToken);

            if (exists)
                continue;

            await _unitOfWork.Repository<Report>().AddAsync(new Report
            {
                ReporterUserId = context.CustomerUser?.Id,
                ReporterName = "Demo Customer",
                ReporterEmail = "demo.customer@autoparts.local",
                ReportReasonTypeId = reason.Id,
                TargetEntityName = nameof(Listing),
                TargetEntityId = listing.Id,
                Description = description,
                Status = index < 2 ? ModerationStatus.Pending : ModerationStatus.Approved,
                ReviewedByUserId = index < 2 ? null : context.AdminUser?.Id,
                ReviewedAt = index < 2 ? null : DateTime.UtcNow.AddDays(-1),
                ReviewNote = index < 2 ? null : "Demo reviewed report",
                CreatedAt = DateTime.UtcNow.AddDays(-1)
            }, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        await EnsureAdminActionLogAsync(context, cancellationToken);
        await EnsureAuditLogAsync(context, cancellationToken);
    }

    private async Task<Currency> EnsureCurrencyAsync(CancellationToken cancellationToken)
    {
        var currency = await _unitOfWork.Repository<Currency>()
            .Query()
            .FirstOrDefaultAsync(item => item.Code == "AZN", cancellationToken);

        if (currency is not null)
            return currency;

        currency = new Currency
        {
            Code = "AZN",
            Name = "Azerbaijani manat",
            Symbol = "AZN",
            IsDefault = true,
            IsActive = true
        };

        await _unitOfWork.Repository<Currency>().AddAsync(currency, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return currency;
    }

    private async Task<City> EnsureCityAsync(
        string name,
        string slug,
        int displayOrder,
        CancellationToken cancellationToken)
    {
        var city = await _unitOfWork.Repository<City>()
            .Query()
            .FirstOrDefaultAsync(item => item.Slug == slug, cancellationToken);

        if (city is not null)
            return city;

        city = new City
        {
            Name = name,
            Slug = slug,
            DisplayOrder = displayOrder,
            IsActive = true
        };

        await _unitOfWork.Repository<City>().AddAsync(city, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return city;
    }

    private async Task<PartCategory> EnsurePartCategoryAsync(CancellationToken cancellationToken)
    {
        var category = await _unitOfWork.Repository<PartCategory>()
            .Query()
            .OrderBy(item => item.DisplayOrder)
            .FirstOrDefaultAsync(cancellationToken);

        if (category is not null)
            return category;

        category = new PartCategory
        {
            Name = "Demo parts",
            Slug = "demo-parts",
            DisplayOrder = 1,
            IsActive = true
        };

        await _unitOfWork.Repository<PartCategory>().AddAsync(category, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return category;
    }

    private async Task<PaymentProvider> EnsurePaymentProviderAsync(CancellationToken cancellationToken)
    {
        var provider = await _unitOfWork.Repository<PaymentProvider>()
            .Query()
            .FirstOrDefaultAsync(item => item.Code == "manual", cancellationToken);

        if (provider is not null)
            return provider;

        provider = new PaymentProvider
        {
            Code = "manual",
            Name = "Manual payment",
            IsManual = true,
            Supports3DSecure = false,
            DisplayOrder = 1,
            IsActive = true
        };

        await _unitOfWork.Repository<PaymentProvider>().AddAsync(provider, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return provider;
    }

    private async Task<SellerProfileType> EnsureSellerProfileTypeAsync(
        string code,
        string name,
        int displayOrder,
        CancellationToken cancellationToken)
    {
        var type = await _unitOfWork.Repository<SellerProfileType>()
            .Query()
            .FirstOrDefaultAsync(item => item.Code == code, cancellationToken);

        if (type is not null)
            return type;

        type = new SellerProfileType
        {
            Code = code,
            Name = name,
            DisplayOrder = displayOrder,
            IsActive = true
        };

        await _unitOfWork.Repository<SellerProfileType>().AddAsync(type, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return type;
    }

    private async Task<Brand> EnsureBrandAsync(
        string name,
        string slug,
        int displayOrder,
        CancellationToken cancellationToken)
    {
        var brand = await _unitOfWork.Repository<Brand>()
            .Query()
            .FirstOrDefaultAsync(item => item.Slug == slug, cancellationToken);

        if (brand is not null)
            return brand;

        brand = new Brand
        {
            Name = name,
            Slug = slug,
            DisplayOrder = displayOrder,
            IsActive = true
        };

        await _unitOfWork.Repository<Brand>().AddAsync(brand, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return brand;
    }

    private async Task<ReportReasonType> EnsureReportReasonAsync(
        string code,
        string name,
        int displayOrder,
        CancellationToken cancellationToken)
    {
        var reason = await _unitOfWork.Repository<ReportReasonType>()
            .Query()
            .FirstOrDefaultAsync(item => item.Code == code, cancellationToken);

        if (reason is not null)
            return reason;

        reason = new ReportReasonType
        {
            Code = code,
            Name = name,
            DisplayOrder = displayOrder,
            IsActive = true
        };

        await _unitOfWork.Repository<ReportReasonType>().AddAsync(reason, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return reason;
    }

    private async Task<AppUser> EnsureUserAsync(
        string email,
        string fullName,
        UserRoleType role,
        CancellationToken cancellationToken)
    {
        var existing = await FindUserByEmailAsync(email, cancellationToken);
        if (existing is not null)
            return existing;

        var user = new AppUser
        {
            FullName = fullName,
            Email = email,
            NormalizedEmail = NormalizeEmail(email),
            PasswordHash = _passwordHasher.HashPassword(DemoPassword),
            Role = role,
            AuthProviderType = AuthProviderType.EmailPassword,
            IsActive = true,
            IsBanned = false,
            CreatedAt = DateTime.UtcNow.AddDays(-30)
        };

        await _unitOfWork.Repository<AppUser>().AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return user;
    }

    private Task<AppUser?> FindUserByEmailAsync(
        string email,
        CancellationToken cancellationToken)
    {
        var normalizedEmail = NormalizeEmail(email);

        return _unitOfWork.Repository<AppUser>()
            .Query()
            .FirstOrDefaultAsync(item => item.NormalizedEmail == normalizedEmail, cancellationToken);
    }

    private async Task EnsureSellerBranchAsync(
        SellerProfile profile,
        DemoSeedContext context,
        CancellationToken cancellationToken)
    {
        var exists = await _unitOfWork.Repository<SellerBranch>()
            .AnyAsync(
                item => item.SellerProfileId == profile.Id && item.Name == "Main branch",
                cancellationToken);

        if (exists)
            return;

        await _unitOfWork.Repository<SellerBranch>().AddAsync(new SellerBranch
        {
            SellerProfileId = profile.Id,
            Name = "Main branch",
            CityId = profile.CityId ?? context.Baku.Id,
            AddressLine = profile.AddressLine,
            PhoneNumber = profile.PhoneNumber,
            WhatsAppNumber = profile.WhatsAppNumber,
            IsMain = true,
            IsActive = true
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureSellerWorkingHoursAsync(
        SellerProfile profile,
        CancellationToken cancellationToken)
    {
        var hasHours = await _unitOfWork.Repository<SellerWorkingHour>()
            .AnyAsync(item => item.SellerProfileId == profile.Id, cancellationToken);

        if (hasHours)
            return;

        for (var day = 1; day <= 7; day++)
        {
            await _unitOfWork.Repository<SellerWorkingHour>().AddAsync(new SellerWorkingHour
            {
                SellerProfileId = profile.Id,
                DayOfWeek = day,
                OpensAt = day == 7 ? null : new TimeSpan(9, 0, 0),
                ClosesAt = day == 7 ? null : new TimeSpan(18, 0, 0),
                IsClosed = day == 7
            }, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureListingContactAsync(
        Listing listing,
        CancellationToken cancellationToken)
    {
        var exists = await _unitOfWork.Repository<ListingContact>()
            .AnyAsync(item => item.ListingId == listing.Id, cancellationToken);

        if (exists)
            return;

        await _unitOfWork.Repository<ListingContact>().AddAsync(new ListingContact
        {
            ListingId = listing.Id,
            ContactName = "Demo Seller",
            PhoneNumber = "+994501110000",
            WhatsAppNumber = "+994501110000",
            Email = "demo.seller@autoparts.local",
            ShowPhoneNumber = true,
            AllowWhatsApp = true,
            AllowInternalMessages = true
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureListingImageAsync(
        Listing listing,
        string slug,
        CancellationToken cancellationToken)
    {
        var url = $"/uploads/demo/{slug}.webp";
        var exists = await _unitOfWork.Repository<ListingImage>()
            .AnyAsync(item => item.ListingId == listing.Id && item.Url == url, cancellationToken);

        if (exists)
            return;

        await _unitOfWork.Repository<ListingImage>().AddAsync(new ListingImage
        {
            ListingId = listing.Id,
            Url = url,
            AltText = listing.Title,
            IsMain = true,
            DisplayOrder = 1
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsurePartRequestImageAsync(
        PartRequest request,
        string code,
        CancellationToken cancellationToken)
    {
        var url = $"/uploads/demo/{code}.webp";
        var exists = await _unitOfWork.Repository<PartRequestImage>()
            .AnyAsync(item => item.PartRequestId == request.Id && item.Url == url, cancellationToken);

        if (exists)
            return;

        await _unitOfWork.Repository<PartRequestImage>().AddAsync(new PartRequestImage
        {
            PartRequestId = request.Id,
            Url = url,
            AltText = request.PartName,
            IsMain = true,
            DisplayOrder = 1
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureSellerOfferAsync(
        PartRequest request,
        DemoSeedContext context,
        CancellationToken cancellationToken)
    {
        var seller = context.Sellers.Values.FirstOrDefault(item => item.Status == ModerationStatus.Approved);
        if (seller is null)
            return;

        var exists = await _unitOfWork.Repository<SellerOffer>()
            .AnyAsync(
                item => item.PartRequestId == request.Id &&
                    item.SellerProfileId == seller.Id &&
                    item.Title.StartsWith("Demo offer:"),
                cancellationToken);

        if (exists)
            return;

        var offer = new SellerOffer
        {
            PartRequestId = request.Id,
            SellerProfileId = seller.Id,
            Title = $"Demo offer: {request.PartName}",
            Description = "Demo seller offer for frontend testing.",
            Price = Math.Max(50m, request.MaxBudget.GetValueOrDefault(100m) * 0.9m),
            CurrencyId = context.Currency.Id,
            ConditionName = "used original",
            IsAvailableNow = true,
            HasWarranty = true,
            WarrantyNote = "Demo 14 day warranty",
            CanDeliver = true,
            DeliveryNote = "Delivery in Baku",
            Status = SellerOfferStatus.Pending,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow.AddDays(-1)
        };

        await _unitOfWork.Repository<SellerOffer>().AddAsync(offer, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureAdminActionLogAsync(
        DemoSeedContext context,
        CancellationToken cancellationToken)
    {
        var exists = await _unitOfWork.Repository<AdminActionLog>()
            .AnyAsync(
                item => item.ActionCode == "demo_seed_created" &&
                    item.Description == "Demo seed created sample admin activity",
                cancellationToken);

        if (exists)
            return;

        await _unitOfWork.Repository<AdminActionLog>().AddAsync(new AdminActionLog
        {
            AdminUserId = context.AdminUser?.Id,
            ActionCode = "demo_seed_created",
            TargetEntityName = nameof(Listing),
            TargetEntityId = context.Listings.Values.FirstOrDefault()?.Id,
            Description = "Demo seed created sample admin activity",
            Reason = "Development demo data",
            IpAddress = "127.0.0.1",
            UserAgent = "DemoSeed",
            CreatedAt = DateTime.UtcNow.AddHours(-3)
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureAuditLogAsync(
        DemoSeedContext context,
        CancellationToken cancellationToken)
    {
        var exists = await _unitOfWork.Repository<AuditLog>()
            .AnyAsync(
                item => item.ActionCode == "demo_seed" &&
                    item.EntityName == "DemoSeed",
                cancellationToken);

        if (exists)
            return;

        await _unitOfWork.Repository<AuditLog>().AddAsync(new AuditLog
        {
            UserId = context.AdminUser?.Id,
            EntityName = "DemoSeed",
            ActionCode = "demo_seed",
            NewValuesJson = "{\"source\":\"development-demo-seed\"}",
            ChangedColumns = "demo",
            IpAddress = "127.0.0.1",
            UserAgent = "DemoSeed",
            CreatedAt = DateTime.UtcNow.AddHours(-2)
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }

    private sealed class DemoSeedContext
    {
        public Currency Currency { get; init; } = null!;
        public City Baku { get; init; } = null!;
        public City Ganja { get; init; } = null!;
        public PartCategory PartCategory { get; init; } = null!;
        public PaymentProvider PaymentProvider { get; init; } = null!;
        public AppUser? CustomerUser { get; set; }
        public AppUser? SellerUser { get; set; }
        public AppUser? AdminUser { get; set; }
        public Dictionary<string, SellerProfileType> SellerProfileTypes { get; } = new(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, Brand> Brands { get; } = new(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, ReportReasonType> ReportReasons { get; } = new(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, SellerProfile> Sellers { get; } = new(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, Listing> Listings { get; } = new(StringComparer.OrdinalIgnoreCase);
    }

    private sealed record DemoSeller(
        string Name,
        string Slug,
        string TypeCode,
        ModerationStatus Status,
        bool IsVerified,
        bool IsPremium,
        int CityId,
        string PhoneNumber,
        string Description);

    private sealed record DemoListing(
        string Title,
        string Slug,
        string PartName,
        string BrandSlug,
        string SellerSlug,
        ListingStatus Status,
        decimal Price,
        bool IsVip,
        bool IsFeatured);

    private sealed record DemoPartRequest(
        string Code,
        string PartName,
        string BrandSlug,
        PartRequestStatus Status,
        decimal MaxBudget);

    private sealed record DemoPayment(
        string TransactionNumber,
        string PurposeType,
        string StatusCode,
        decimal Amount);
}
