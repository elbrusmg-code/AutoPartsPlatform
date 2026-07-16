using AutoParts.Core.Entities.Listings;
using AutoParts.Core.Entities.Parts;
using AutoParts.Core.Enums;
using AutoParts.Data.Context;
using AutoParts.Data.Repositories.Interfaces;
using AutoParts.Data.Search.Listings;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Data.Repositories.Implementations;

public class ListingRepository : IListingRepository
{
    private readonly AutoPartsDbContext _context;

    public ListingRepository(AutoPartsDbContext context)
    {
        _context = context;
    }

    public IQueryable<Listing> GetQueryable()
    {
        return _context.Listings
            .AsNoTracking()
            .Include(listing => listing.Currency)
            .Include(listing => listing.City)
            .Include(listing => listing.PartCategory)
            .Include(listing => listing.PartSubCategory)
            .Include(listing => listing.Brand)
            .Include(listing => listing.CarModel)
            .Include(listing => listing.CarGeneration)
            .Include(listing => listing.BodyCode)
            .Include(listing => listing.EngineCode)
            .Include(listing => listing.Fitments).ThenInclude(fitment => fitment.Brand)
            .Include(listing => listing.Fitments).ThenInclude(fitment => fitment.CarModel)
            .Include(listing => listing.Fitments).ThenInclude(fitment => fitment.CarGeneration)
            .Include(listing => listing.Fitments).ThenInclude(fitment => fitment.BodyCode)
            .Include(listing => listing.Fitments).ThenInclude(fitment => fitment.EngineCode)
            .Include(listing => listing.Images)
            .AsSplitQuery();
    }

    public async Task<ListingSearchResult> SearchAsync(
        ListingSearchQuery query,
        CancellationToken cancellationToken = default)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize < 1 ? 20 : query.PageSize;
        pageSize = pageSize > 100 ? 100 : pageSize;

        query.Page = page;
        query.PageSize = pageSize;

        var listings = BuildSearchQuery(query);

        var totalCount = await listings.CountAsync(cancellationToken);

        var items = await listings
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new ListingSearchResult
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public IQueryable<Listing> BuildSearchQuery(ListingSearchQuery query)
    {
        var listings = _context.Listings
            .AsNoTracking()
            .Include(listing => listing.Images)
            .Include(listing => listing.Contact)
            .Include(listing => listing.Brand)
            .Include(listing => listing.CarModel)
            .Include(listing => listing.CarGeneration)
            .Include(listing => listing.BodyCode)
            .Include(listing => listing.EngineCode)
            .Include(listing => listing.Fitments).ThenInclude(fitment => fitment.Brand)
            .Include(listing => listing.Fitments).ThenInclude(fitment => fitment.CarModel)
            .Include(listing => listing.Fitments).ThenInclude(fitment => fitment.CarGeneration)
            .Include(listing => listing.Fitments).ThenInclude(fitment => fitment.BodyCode)
            .Include(listing => listing.Fitments).ThenInclude(fitment => fitment.EngineCode)
            .Include(listing => listing.PartCategory)
            .Include(listing => listing.PartSubCategory)
            .Include(listing => listing.City)
            .Include(listing => listing.Currency)
            .AsSplitQuery()
            .AsQueryable();

        var keyword = query.Keyword?.Trim();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var normalizedKeyword = keyword.ToLowerInvariant();
            var normalizedCodeKeyword = NormalizeCodeSearchTerm(keyword);
            var hasNormalizedCodeKeyword = normalizedCodeKeyword.Length > 0;
            listings = listings.Where(listing =>
                listing.Title.ToLower().Contains(normalizedKeyword) ||
                listing.PartName.ToLower().Contains(normalizedKeyword) ||
                (listing.Description != null && listing.Description.ToLower().Contains(normalizedKeyword)) ||
                listing.Slug.ToLower().Contains(normalizedKeyword) ||
                (listing.ConditionName != null && listing.ConditionName.ToLower().Contains(normalizedKeyword)) ||
                (listing.OemCode != null && listing.OemCode.ToLower().Contains(normalizedKeyword)) ||
                (listing.AlternativeCode != null && listing.AlternativeCode.ToLower().Contains(normalizedKeyword)) ||
                (hasNormalizedCodeKeyword && listing.OemCode != null &&
                    listing.OemCode.ToLower()
                        .Replace(" ", "")
                        .Replace("-", "")
                        .Replace(".", "")
                        .Replace(",", "")
                        .Replace(";", "")
                        .Replace("/", "")
                        .Replace("_", "")
                        .Contains(normalizedCodeKeyword)) ||
                (hasNormalizedCodeKeyword && listing.AlternativeCode != null &&
                    listing.AlternativeCode.ToLower()
                        .Replace(" ", "")
                        .Replace("-", "")
                        .Replace(".", "")
                        .Replace(",", "")
                        .Replace(";", "")
                        .Replace("/", "")
                        .Replace("_", "")
                        .Contains(normalizedCodeKeyword)) ||
                (listing.Brand != null && listing.Brand.Name.ToLower().Contains(normalizedKeyword)) ||
                (listing.CarModel != null &&
                    (listing.CarModel.Name.ToLower().Contains(normalizedKeyword) ||
                        (listing.CarModel.DisplayName != null && listing.CarModel.DisplayName.ToLower().Contains(normalizedKeyword)))) ||
                (listing.CarGeneration != null &&
                    (listing.CarGeneration.Name.ToLower().Contains(normalizedKeyword) ||
                        (listing.CarGeneration.MainCode != null && listing.CarGeneration.MainCode.ToLower().Contains(normalizedKeyword)))) ||
                (listing.BodyCode != null &&
                    (listing.BodyCode.Code.ToLower().Contains(normalizedKeyword) ||
                        (listing.BodyCode.BodyTypeName != null && listing.BodyCode.BodyTypeName.ToLower().Contains(normalizedKeyword)))) ||
                (listing.EngineCode != null &&
                    (listing.EngineCode.Code.ToLower().Contains(normalizedKeyword) ||
                        (listing.EngineCode.Name != null && listing.EngineCode.Name.ToLower().Contains(normalizedKeyword)))) ||
                listing.Fitments.Any(fitment =>
                    (fitment.Brand != null && fitment.Brand.Name.ToLower().Contains(normalizedKeyword)) ||
                    (fitment.CarModel != null && fitment.CarModel.Name.ToLower().Contains(normalizedKeyword)) ||
                    (fitment.CarGeneration != null &&
                        (fitment.CarGeneration.Name.ToLower().Contains(normalizedKeyword) ||
                            (fitment.CarGeneration.MainCode != null && fitment.CarGeneration.MainCode.ToLower().Contains(normalizedKeyword)))) ||
                    (fitment.BodyCode != null && fitment.BodyCode.Code.ToLower().Contains(normalizedKeyword)) ||
                    (fitment.EngineCode != null && fitment.EngineCode.Code.ToLower().Contains(normalizedKeyword))) ||
                (listing.PartCategory != null &&
                    (listing.PartCategory.Name.ToLower().Contains(normalizedKeyword) ||
                        _context.EntityTranslations.Any(translation =>
                            translation.IsActive &&
                            translation.EntityName == nameof(PartCategory) &&
                            translation.EntityId == listing.PartCategoryId &&
                            translation.FieldName == "Name" &&
                            translation.Value.ToLower().Contains(normalizedKeyword)) ||
                        listing.PartCategory.Aliases.Any(alias =>
                            alias.IsActive &&
                            (alias.NormalizedKeyword.Contains(normalizedKeyword) ||
                                alias.Keyword.ToLower().Contains(normalizedKeyword))))) ||
                (listing.PartSubCategory != null &&
                    (listing.PartSubCategory.Name.ToLower().Contains(normalizedKeyword) ||
                        _context.EntityTranslations.Any(translation =>
                            translation.IsActive &&
                            translation.EntityName == nameof(PartSubCategory) &&
                            translation.EntityId == listing.PartSubCategoryId &&
                            translation.FieldName == "Name" &&
                            translation.Value.ToLower().Contains(normalizedKeyword)) ||
                        listing.PartSubCategory.Aliases.Any(alias =>
                            alias.IsActive &&
                            (alias.NormalizedKeyword.Contains(normalizedKeyword) ||
                                alias.Keyword.ToLower().Contains(normalizedKeyword))))));
        }

        if (query.BrandId.HasValue)
            listings = listings.Where(listing => listing.BrandId == query.BrandId.Value ||
                listing.Fitments.Any(fitment => fitment.BrandId == query.BrandId.Value));

        if (query.CarModelId.HasValue)
            listings = listings.Where(listing => listing.CarModelId == query.CarModelId.Value ||
                listing.Fitments.Any(fitment => fitment.CarModelId == query.CarModelId.Value));

        if (query.CarGenerationId.HasValue)
            listings = listings.Where(listing => listing.CarGenerationId == query.CarGenerationId.Value ||
                listing.Fitments.Any(fitment => fitment.CarGenerationId == query.CarGenerationId.Value));

        if (query.BodyCodeId.HasValue)
            listings = listings.Where(listing => listing.BodyCodeId == query.BodyCodeId.Value ||
                listing.Fitments.Any(fitment => fitment.BodyCodeId == query.BodyCodeId.Value));

        if (query.EngineCodeId.HasValue)
            listings = listings.Where(listing => listing.EngineCodeId == query.EngineCodeId.Value ||
                listing.Fitments.Any(fitment => fitment.EngineCodeId == query.EngineCodeId.Value));

        if (query.PartCategoryId.HasValue)
            listings = listings.Where(listing => listing.PartCategoryId == query.PartCategoryId.Value);

        if (query.PartSubCategoryId.HasValue)
            listings = listings.Where(listing => listing.PartSubCategoryId == query.PartSubCategoryId.Value);

        if (query.CityId.HasValue)
            listings = listings.Where(listing => listing.CityId == query.CityId.Value);

        if (query.SellerProfileId.HasValue)
            listings = listings.Where(listing => listing.SellerProfileId == query.SellerProfileId.Value);

        if (query.UserId.HasValue)
            listings = listings.Where(listing => listing.OwnerUserId == query.UserId.Value);

        if (query.MinPrice.HasValue)
            listings = listings.Where(listing => listing.Price >= query.MinPrice.Value);

        if (query.MaxPrice.HasValue)
            listings = listings.Where(listing => listing.Price <= query.MaxPrice.Value);

        if (!string.IsNullOrWhiteSpace(query.StatusCode) &&
            Enum.TryParse<ListingStatus>(query.StatusCode, ignoreCase: true, out var status))
        {
            listings = listings.Where(listing => listing.Status == status);
            if (status == ListingStatus.Approved)
            {
                var utcNow = DateTime.UtcNow;
                listings = listings.Where(listing =>
                    !listing.ExpiresAt.HasValue || listing.ExpiresAt > utcNow);
            }
        }

        // Listing currently has ListingStatus, but no separate moderation status property.
        if (!string.IsNullOrWhiteSpace(query.ModerationStatusCode))
        {
        }

        if (query.IsVip.HasValue)
        {
            var utcNow = DateTime.UtcNow;
            listings = query.IsVip.Value
                ? listings.Where(listing =>
                    _context.ListingPromotions.Any(promotion =>
                        promotion.ListingId == listing.Id &&
                        promotion.IsActive &&
                        promotion.PromotionStatus == "Active" &&
                        promotion.StartsAt <= utcNow &&
                        promotion.EndsAt > utcNow &&
                        promotion.PromotionPackage.MakesVip))
                : listings.Where(listing =>
                    !_context.ListingPromotions.Any(promotion =>
                        promotion.ListingId == listing.Id &&
                        promotion.IsActive &&
                        promotion.PromotionStatus == "Active" &&
                        promotion.StartsAt <= utcNow &&
                        promotion.EndsAt > utcNow &&
                        promotion.PromotionPackage.MakesVip));
        }

        if (query.IsFeatured.HasValue)
        {
            var utcNow = DateTime.UtcNow;
            listings = query.IsFeatured.Value
                ? listings.Where(listing =>
                    _context.ListingPromotions.Any(promotion =>
                        promotion.ListingId == listing.Id &&
                        promotion.IsActive &&
                        promotion.PromotionStatus == "Active" &&
                        promotion.StartsAt <= utcNow &&
                        promotion.EndsAt > utcNow &&
                        (promotion.PromotionPackage.MakesFeatured ||
                            promotion.PromotionPackage.HighlightsListing ||
                            promotion.PromotionPackage.MovesToTop)))
                : listings.Where(listing =>
                    !_context.ListingPromotions.Any(promotion =>
                        promotion.ListingId == listing.Id &&
                        promotion.IsActive &&
                        promotion.PromotionStatus == "Active" &&
                        promotion.StartsAt <= utcNow &&
                        promotion.EndsAt > utcNow &&
                        (promotion.PromotionPackage.MakesFeatured ||
                            promotion.PromotionPackage.HighlightsListing ||
                            promotion.PromotionPackage.MovesToTop)));
        }

        if (query.HasImages == true)
            listings = listings.Where(listing => listing.Images.Any());

        if (!string.IsNullOrWhiteSpace(query.OemNumber))
        {
            var oemNumber = query.OemNumber.Trim().ToLowerInvariant();
            var normalizedOemNumber = NormalizeCodeSearchTerm(query.OemNumber);
            listings = listings.Where(listing => listing.OemCode != null &&
                (listing.OemCode.ToLower().Contains(oemNumber) ||
                    (normalizedOemNumber.Length > 0 && listing.OemCode.ToLower()
                        .Replace(" ", "")
                        .Replace("-", "")
                        .Replace(".", "")
                        .Replace(",", "")
                        .Replace(";", "")
                        .Replace("/", "")
                        .Replace("_", "")
                        .Contains(normalizedOemNumber))));
        }

        if (!string.IsNullOrWhiteSpace(query.PartNumber))
        {
            var partNumber = query.PartNumber.Trim().ToLowerInvariant();
            var normalizedPartNumber = NormalizeCodeSearchTerm(query.PartNumber);
            listings = listings.Where(listing =>
                (listing.OemCode != null && listing.OemCode.ToLower().Contains(partNumber)) ||
                (listing.AlternativeCode != null && listing.AlternativeCode.ToLower().Contains(partNumber)) ||
                (normalizedPartNumber.Length > 0 && listing.OemCode != null && listing.OemCode.ToLower()
                    .Replace(" ", "")
                    .Replace("-", "")
                    .Replace(".", "")
                    .Replace(",", "")
                    .Replace(";", "")
                    .Replace("/", "")
                    .Replace("_", "")
                    .Contains(normalizedPartNumber)) ||
                (normalizedPartNumber.Length > 0 && listing.AlternativeCode != null && listing.AlternativeCode.ToLower()
                    .Replace(" ", "")
                    .Replace("-", "")
                    .Replace(".", "")
                    .Replace(",", "")
                    .Replace(";", "")
                    .Replace("/", "")
                    .Replace("_", "")
                    .Contains(normalizedPartNumber)) ||
                listing.PartName.ToLower().Contains(partNumber));
        }

        if (!string.IsNullOrWhiteSpace(query.AlternativePartNumber))
        {
            var alternativePartNumber = query.AlternativePartNumber.Trim().ToLowerInvariant();
            var normalizedAlternativePartNumber = NormalizeCodeSearchTerm(query.AlternativePartNumber);
            listings = listings.Where(listing => listing.AlternativeCode != null &&
                (listing.AlternativeCode.ToLower().Contains(alternativePartNumber) ||
                    (normalizedAlternativePartNumber.Length > 0 && listing.AlternativeCode.ToLower()
                        .Replace(" ", "")
                        .Replace("-", "")
                        .Replace(".", "")
                        .Replace(",", "")
                        .Replace(";", "")
                        .Replace("/", "")
                        .Replace("_", "")
                        .Contains(normalizedAlternativePartNumber))));
        }

        if (!string.IsNullOrWhiteSpace(query.PartAliasKeyword))
        {
            var partAliasKeyword = query.PartAliasKeyword.Trim().ToLowerInvariant();
            listings = listings.Where(listing =>
                (listing.PartCategory != null &&
                    (_context.EntityTranslations.Any(translation =>
                        translation.IsActive &&
                        translation.EntityName == nameof(PartCategory) &&
                        translation.EntityId == listing.PartCategoryId &&
                        translation.FieldName == "Name" &&
                        translation.Value.ToLower().Contains(partAliasKeyword)) ||
                        listing.PartCategory.Aliases.Any(alias =>
                            alias.IsActive &&
                            (alias.NormalizedKeyword.Contains(partAliasKeyword) ||
                                alias.Keyword.ToLower().Contains(partAliasKeyword))))) ||
                (listing.PartSubCategory != null &&
                    (_context.EntityTranslations.Any(translation =>
                        translation.IsActive &&
                        translation.EntityName == nameof(PartSubCategory) &&
                        translation.EntityId == listing.PartSubCategoryId &&
                        translation.FieldName == "Name" &&
                        translation.Value.ToLower().Contains(partAliasKeyword)) ||
                        listing.PartSubCategory.Aliases.Any(alias =>
                            alias.IsActive &&
                            (alias.NormalizedKeyword.Contains(partAliasKeyword) ||
                                alias.Keyword.ToLower().Contains(partAliasKeyword))))));
        }

        if (!string.IsNullOrWhiteSpace(query.CompatibilityKeyword))
        {
            var compatibilityKeyword = query.CompatibilityKeyword.Trim().ToLowerInvariant();
            listings = listings.Where(listing =>
                (listing.Brand != null && listing.Brand.Name.ToLower().Contains(compatibilityKeyword)) ||
                (listing.CarModel != null &&
                    (listing.CarModel.Name.ToLower().Contains(compatibilityKeyword) ||
                        (listing.CarModel.DisplayName != null && listing.CarModel.DisplayName.ToLower().Contains(compatibilityKeyword)))) ||
                (listing.CarGeneration != null &&
                    (listing.CarGeneration.Name.ToLower().Contains(compatibilityKeyword) ||
                        (listing.CarGeneration.MainCode != null && listing.CarGeneration.MainCode.ToLower().Contains(compatibilityKeyword)))) ||
                (listing.BodyCode != null &&
                    (listing.BodyCode.Code.ToLower().Contains(compatibilityKeyword) ||
                        (listing.BodyCode.BodyTypeName != null && listing.BodyCode.BodyTypeName.ToLower().Contains(compatibilityKeyword)))) ||
                (listing.EngineCode != null &&
                    (listing.EngineCode.Code.ToLower().Contains(compatibilityKeyword) ||
                        (listing.EngineCode.Name != null && listing.EngineCode.Name.ToLower().Contains(compatibilityKeyword)))) ||
                listing.Fitments.Any(fitment =>
                    (fitment.Brand != null && fitment.Brand.Name.ToLower().Contains(compatibilityKeyword)) ||
                    (fitment.CarModel != null &&
                        (fitment.CarModel.Name.ToLower().Contains(compatibilityKeyword) ||
                            (fitment.CarModel.DisplayName != null && fitment.CarModel.DisplayName.ToLower().Contains(compatibilityKeyword)))) ||
                    (fitment.CarGeneration != null &&
                        (fitment.CarGeneration.Name.ToLower().Contains(compatibilityKeyword) ||
                            (fitment.CarGeneration.MainCode != null && fitment.CarGeneration.MainCode.ToLower().Contains(compatibilityKeyword)))) ||
                    (fitment.BodyCode != null &&
                        (fitment.BodyCode.Code.ToLower().Contains(compatibilityKeyword) ||
                            (fitment.BodyCode.BodyTypeName != null && fitment.BodyCode.BodyTypeName.ToLower().Contains(compatibilityKeyword)))) ||
                    (fitment.EngineCode != null &&
                        (fitment.EngineCode.Code.ToLower().Contains(compatibilityKeyword) ||
                            (fitment.EngineCode.Name != null && fitment.EngineCode.Name.ToLower().Contains(compatibilityKeyword))))) ||
                (listing.PartCategory != null &&
                    (listing.PartCategory.Name.ToLower().Contains(compatibilityKeyword) ||
                        _context.EntityTranslations.Any(translation =>
                            translation.IsActive &&
                            translation.EntityName == nameof(PartCategory) &&
                            translation.EntityId == listing.PartCategoryId &&
                            translation.FieldName == "Name" &&
                            translation.Value.ToLower().Contains(compatibilityKeyword)))) ||
                (listing.PartSubCategory != null &&
                    (listing.PartSubCategory.Name.ToLower().Contains(compatibilityKeyword) ||
                        _context.EntityTranslations.Any(translation =>
                            translation.IsActive &&
                            translation.EntityName == nameof(PartSubCategory) &&
                            translation.EntityId == listing.PartSubCategoryId &&
                            translation.FieldName == "Name" &&
                            translation.Value.ToLower().Contains(compatibilityKeyword)))));
        }

        var sortUtcNow = DateTime.UtcNow;

        return query.SortBy switch
        {
            ListingSearchSortOption.Oldest => listings
                .OrderByDescending(listing =>
                    _context.ListingPromotions.Any(promotion =>
                        promotion.ListingId == listing.Id &&
                        promotion.IsActive &&
                        promotion.PromotionStatus == "Active" &&
                        promotion.StartsAt <= sortUtcNow &&
                        promotion.EndsAt > sortUtcNow &&
                        (promotion.PromotionPackage.MakesVip ||
                            promotion.PromotionPackage.MakesFeatured ||
                            promotion.PromotionPackage.HighlightsListing ||
                            promotion.PromotionPackage.MovesToTop)))
                .ThenBy(listing => listing.CreatedAt)
                .ThenBy(listing => listing.Id),
            ListingSearchSortOption.PriceLowToHigh => listings
                .OrderBy(listing => listing.Price)
                .ThenByDescending(listing => _context.ListingPromotions.Any(p => p.ListingId == listing.Id && p.IsActive && p.PromotionStatus == "Active" && p.StartsAt <= sortUtcNow && p.EndsAt > sortUtcNow && p.PromotionPackage.EnablesPremium))
                .ThenByDescending(listing => listing.CreatedAt)
                .ThenByDescending(listing => listing.Id),
            ListingSearchSortOption.PriceHighToLow => listings
                .OrderByDescending(listing => listing.Price)
                .ThenByDescending(listing => _context.ListingPromotions.Any(p => p.ListingId == listing.Id && p.IsActive && p.PromotionStatus == "Active" && p.StartsAt <= sortUtcNow && p.EndsAt > sortUtcNow && p.PromotionPackage.EnablesPremium))
                .ThenByDescending(listing => listing.CreatedAt)
                .ThenByDescending(listing => listing.Id),
            ListingSearchSortOption.VipFirst => listings
                .OrderByDescending(listing =>
                    _context.ListingPromotions.Any(promotion =>
                        promotion.ListingId == listing.Id &&
                        promotion.IsActive &&
                        promotion.PromotionStatus == "Active" &&
                        promotion.StartsAt <= sortUtcNow &&
                        promotion.EndsAt > sortUtcNow &&
                        promotion.PromotionPackage.MakesVip))
                .ThenByDescending(listing =>
                    _context.ListingPromotions.Any(promotion =>
                        promotion.ListingId == listing.Id &&
                        promotion.IsActive &&
                        promotion.PromotionStatus == "Active" &&
                        promotion.StartsAt <= sortUtcNow &&
                        promotion.EndsAt > sortUtcNow &&
                        (promotion.PromotionPackage.MakesFeatured ||
                            promotion.PromotionPackage.HighlightsListing ||
                            promotion.PromotionPackage.MovesToTop)))
                .ThenByDescending(listing => listing.CreatedAt)
                .ThenByDescending(listing => listing.Id),
            ListingSearchSortOption.FeaturedFirst => listings
                .OrderByDescending(listing =>
                    _context.ListingPromotions.Any(promotion =>
                        promotion.ListingId == listing.Id &&
                        promotion.IsActive &&
                        promotion.PromotionStatus == "Active" &&
                        promotion.StartsAt <= sortUtcNow &&
                        promotion.EndsAt > sortUtcNow &&
                        (promotion.PromotionPackage.MakesFeatured ||
                            promotion.PromotionPackage.HighlightsListing ||
                            promotion.PromotionPackage.MovesToTop)))
                .ThenByDescending(listing =>
                    _context.ListingPromotions.Any(promotion =>
                        promotion.ListingId == listing.Id &&
                        promotion.IsActive &&
                        promotion.PromotionStatus == "Active" &&
                        promotion.StartsAt <= sortUtcNow &&
                        promotion.EndsAt > sortUtcNow &&
                        promotion.PromotionPackage.MakesVip))
                .ThenByDescending(listing => listing.CreatedAt)
                .ThenByDescending(listing => listing.Id),
            ListingSearchSortOption.MostViewed => listings
                .OrderByDescending(listing =>
                    _context.ListingPromotions.Any(promotion =>
                        promotion.ListingId == listing.Id &&
                        promotion.IsActive &&
                        promotion.PromotionStatus == "Active" &&
                        promotion.StartsAt <= sortUtcNow &&
                        promotion.EndsAt > sortUtcNow &&
                        (promotion.PromotionPackage.MakesVip ||
                            promotion.PromotionPackage.MakesFeatured ||
                            promotion.PromotionPackage.HighlightsListing ||
                            promotion.PromotionPackage.MovesToTop)))
                .ThenByDescending(listing => listing.ViewCount)
                .ThenByDescending(listing => listing.CreatedAt)
                .ThenByDescending(listing => listing.Id),
            _ => listings
                .OrderByDescending(listing =>
                    _context.ListingPromotions.Any(p => p.ListingId == listing.Id && p.IsActive && p.PromotionStatus == "Active" && p.StartsAt <= sortUtcNow && p.EndsAt > sortUtcNow && p.PromotionPackage.EnablesPremium))
                .ThenByDescending(listing =>
                    _context.ListingPromotions.Any(promotion =>
                        promotion.ListingId == listing.Id &&
                        promotion.IsActive &&
                        promotion.PromotionStatus == "Active" &&
                        promotion.StartsAt <= sortUtcNow &&
                        promotion.EndsAt > sortUtcNow &&
                        !promotion.PromotionPackage.EnablesPremium &&
                        (promotion.PromotionPackage.EnablesVip || promotion.PromotionPackage.MakesVip)))
                .ThenByDescending(listing =>
                    _context.ListingPromotions.Any(p => p.ListingId == listing.Id && p.IsActive && p.PromotionStatus == "Active" && p.StartsAt <= sortUtcNow && p.EndsAt > sortUtcNow && !p.PromotionPackage.EnablesPremium && !p.PromotionPackage.EnablesVip && !p.PromotionPackage.MakesVip && (p.PromotionPackage.EnablesSearchBoost || p.PromotionPackage.MakesFeatured || p.PromotionPackage.HighlightsListing || p.PromotionPackage.MovesToTop)))
                .ThenByDescending(listing => listing.LastBumpedAt ?? listing.CreatedAt)
                .ThenByDescending(listing => listing.Id)
        };
    }

    private static string NormalizeCodeSearchTerm(string value)
    {
        var normalized = value.Trim().ToLowerInvariant();

        if (normalized.StartsWith("oem", StringComparison.Ordinal))
            normalized = normalized[3..];

        return normalized
            .Replace(" ", string.Empty, StringComparison.Ordinal)
            .Replace("-", string.Empty, StringComparison.Ordinal)
            .Replace(".", string.Empty, StringComparison.Ordinal)
            .Replace(",", string.Empty, StringComparison.Ordinal)
            .Replace(";", string.Empty, StringComparison.Ordinal)
            .Replace("/", string.Empty, StringComparison.Ordinal)
            .Replace("_", string.Empty, StringComparison.Ordinal);
    }

    public async Task<Listing?> GetDetailByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await DetailQuery()
            .FirstOrDefaultAsync(listing => listing.Id == id, cancellationToken);
    }

    public async Task<Listing?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        return await DetailQuery()
            .FirstOrDefaultAsync(listing => listing.Slug == slug, cancellationToken);
    }

    public async Task<List<Listing>> GetLatestActiveListingsAsync(int take, CancellationToken cancellationToken = default)
    {
        var utcNow = DateTime.UtcNow;

        return await ActiveListingsQuery()
            .OrderByDescending(listing =>
                _context.ListingPromotions.Any(p => p.ListingId == listing.Id && p.IsActive && p.PromotionStatus == "Active" && p.StartsAt <= utcNow && p.EndsAt > utcNow && p.PromotionPackage.EnablesPremium))
            .ThenByDescending(listing =>
                _context.ListingPromotions.Any(promotion =>
                    promotion.ListingId == listing.Id &&
                    promotion.IsActive &&
                    promotion.PromotionStatus == "Active" &&
                    promotion.StartsAt <= utcNow &&
                    promotion.EndsAt > utcNow &&
                    !promotion.PromotionPackage.EnablesPremium &&
                    (promotion.PromotionPackage.EnablesVip || promotion.PromotionPackage.MakesVip)))
            .ThenByDescending(listing =>
                _context.ListingPromotions.Any(p => p.ListingId == listing.Id && p.IsActive && p.PromotionStatus == "Active" && p.StartsAt <= utcNow && p.EndsAt > utcNow && !p.PromotionPackage.EnablesPremium && !p.PromotionPackage.EnablesVip && !p.PromotionPackage.MakesVip && (p.PromotionPackage.EnablesSearchBoost || p.PromotionPackage.MakesFeatured || p.PromotionPackage.HighlightsListing || p.PromotionPackage.MovesToTop)))
            .ThenByDescending(listing => listing.LastBumpedAt ?? listing.CreatedAt)
            .ThenByDescending(listing => listing.Id)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Listing>> GetFeaturedListingsAsync(int take, CancellationToken cancellationToken = default)
    {
        var utcNow = DateTime.UtcNow;

        return await ActiveListingsQuery()
            .Where(listing =>
                _context.ListingPromotions.Any(promotion =>
                    promotion.ListingId == listing.Id &&
                    promotion.IsActive &&
                    promotion.PromotionStatus == "Active" &&
                    promotion.StartsAt <= utcNow &&
                    promotion.EndsAt > utcNow &&
                    !promotion.PromotionPackage.EnablesPremium &&
                    !promotion.PromotionPackage.EnablesVip &&
                    !promotion.PromotionPackage.MakesVip &&
                    (promotion.PromotionPackage.MakesFeatured ||
                        promotion.PromotionPackage.HighlightsListing ||
                        promotion.PromotionPackage.MovesToTop)))
            .OrderByDescending(listing => listing.Id)
            .Take(Math.Min(Math.Max(take, 1), 64))
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Listing>> GetVipListingsAsync(int take, CancellationToken cancellationToken = default)
    {
        var utcNow = DateTime.UtcNow;

        return await ActiveListingsQuery()
            .Where(listing =>
                _context.ListingPromotions.Any(promotion =>
                    promotion.ListingId == listing.Id &&
                    promotion.IsActive &&
                    promotion.PromotionStatus == "Active" &&
                    promotion.StartsAt <= utcNow &&
                    promotion.EndsAt > utcNow &&
                    !promotion.PromotionPackage.EnablesPremium &&
                    (promotion.PromotionPackage.EnablesVip || promotion.PromotionPackage.MakesVip)))
            .OrderByDescending(listing => listing.Id)
            .Take(Math.Min(Math.Max(take, 1), 64))
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Listing>> GetPremiumListingsAsync(int take, CancellationToken cancellationToken = default)
    {
        var utcNow = DateTime.UtcNow;
        return await ActiveListingsQuery()
            .Where(listing => _context.ListingPromotions.Any(p => p.ListingId == listing.Id && p.IsActive && p.PromotionStatus == "Active" && p.StartsAt <= utcNow && p.EndsAt > utcNow && p.PromotionPackage.EnablesPremium))
            .OrderByDescending(listing => listing.Id)
            .Take(Math.Min(Math.Max(take, 1), 64))
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Listing>> GetListingsBySellerAsync(int sellerProfileId, int take, CancellationToken cancellationToken = default)
    {
        var utcNow = DateTime.UtcNow;

        return await ActiveListingsQuery()
            .Where(listing => listing.SellerProfileId == sellerProfileId)
            .OrderByDescending(listing =>
                _context.ListingPromotions.Any(promotion =>
                    promotion.ListingId == listing.Id &&
                    promotion.IsActive &&
                    promotion.PromotionStatus == "Active" &&
                    promotion.StartsAt <= utcNow &&
                    promotion.EndsAt > utcNow &&
                    (promotion.PromotionPackage.MakesVip ||
                        promotion.PromotionPackage.MakesFeatured ||
                        promotion.PromotionPackage.HighlightsListing ||
                        promotion.PromotionPackage.MovesToTop)))
            .ThenByDescending(listing => listing.CreatedAt)
            .ThenByDescending(listing => listing.Id)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> SlugExistsAsync(string slug, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        return await _context.Listings
            .AsNoTracking()
            .AnyAsync(listing => listing.Slug == slug && (!excludeId.HasValue || listing.Id != excludeId.Value), cancellationToken);
    }

    private IQueryable<Listing> DetailQuery()
    {
        return _context.Listings
            .AsNoTracking()
            .Include(listing => listing.Contact)
            .Include(listing => listing.Images)
            .Include(listing => listing.Currency)
            .Include(listing => listing.City)
            .Include(listing => listing.PartCategory)
            .Include(listing => listing.PartSubCategory)
            .Include(listing => listing.Brand)
            .Include(listing => listing.CarModel)
            .Include(listing => listing.CarGeneration)
            .Include(listing => listing.BodyCode)
            .Include(listing => listing.EngineCode)
            .Include(listing => listing.Fitments).ThenInclude(fitment => fitment.Brand)
            .Include(listing => listing.Fitments).ThenInclude(fitment => fitment.CarModel)
            .Include(listing => listing.Fitments).ThenInclude(fitment => fitment.CarGeneration)
            .Include(listing => listing.Fitments).ThenInclude(fitment => fitment.BodyCode)
            .Include(listing => listing.Fitments).ThenInclude(fitment => fitment.EngineCode)
            .Include(listing => listing.StatusHistories)
            .AsSplitQuery();
    }

    private IQueryable<Listing> ActiveListingsQuery()
    {
        var utcNow = DateTime.UtcNow;

        return GetQueryable()
            .Where(listing => listing.Status == ListingStatus.Approved &&
                (!listing.ExpiresAt.HasValue || listing.ExpiresAt > utcNow));
    }
}
