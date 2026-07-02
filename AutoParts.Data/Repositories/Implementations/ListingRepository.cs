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
            listings = listings.Where(listing =>
                listing.Title.Contains(keyword) ||
                listing.PartName.Contains(keyword) ||
                (listing.Description != null && listing.Description.Contains(keyword)) ||
                listing.Slug.Contains(keyword) ||
                (listing.ConditionName != null && listing.ConditionName.Contains(keyword)) ||
                (listing.OemCode != null && listing.OemCode.Contains(keyword)) ||
                (listing.AlternativeCode != null && listing.AlternativeCode.Contains(keyword)) ||
                (listing.Brand != null && listing.Brand.Name.Contains(keyword)) ||
                (listing.CarModel != null &&
                    (listing.CarModel.Name.Contains(keyword) ||
                        (listing.CarModel.DisplayName != null && listing.CarModel.DisplayName.Contains(keyword)))) ||
                (listing.CarGeneration != null &&
                    (listing.CarGeneration.Name.Contains(keyword) ||
                        (listing.CarGeneration.MainCode != null && listing.CarGeneration.MainCode.Contains(keyword)))) ||
                (listing.BodyCode != null &&
                    (listing.BodyCode.Code.Contains(keyword) ||
                        (listing.BodyCode.BodyTypeName != null && listing.BodyCode.BodyTypeName.Contains(keyword)))) ||
                (listing.EngineCode != null &&
                    (listing.EngineCode.Code.Contains(keyword) ||
                        (listing.EngineCode.Name != null && listing.EngineCode.Name.Contains(keyword)))) ||
                (listing.PartCategory != null &&
                    (listing.PartCategory.Name.Contains(keyword) ||
                        _context.EntityTranslations.Any(translation =>
                            translation.IsActive &&
                            translation.EntityName == nameof(PartCategory) &&
                            translation.EntityId == listing.PartCategoryId &&
                            translation.FieldName == "Name" &&
                            translation.Value.ToLower().Contains(normalizedKeyword)) ||
                        listing.PartCategory.Aliases.Any(alias =>
                            alias.IsActive &&
                            (alias.NormalizedKeyword.Contains(normalizedKeyword) ||
                                alias.Keyword.Contains(keyword))))) ||
                (listing.PartSubCategory != null &&
                    (listing.PartSubCategory.Name.Contains(keyword) ||
                        _context.EntityTranslations.Any(translation =>
                            translation.IsActive &&
                            translation.EntityName == nameof(PartSubCategory) &&
                            translation.EntityId == listing.PartSubCategoryId &&
                            translation.FieldName == "Name" &&
                            translation.Value.ToLower().Contains(normalizedKeyword)) ||
                        listing.PartSubCategory.Aliases.Any(alias =>
                            alias.IsActive &&
                            (alias.NormalizedKeyword.Contains(normalizedKeyword) ||
                                alias.Keyword.Contains(keyword))))));
        }

        if (query.BrandId.HasValue)
            listings = listings.Where(listing => listing.BrandId == query.BrandId.Value);

        if (query.CarModelId.HasValue)
            listings = listings.Where(listing => listing.CarModelId == query.CarModelId.Value);

        if (query.CarGenerationId.HasValue)
            listings = listings.Where(listing => listing.CarGenerationId == query.CarGenerationId.Value);

        if (query.BodyCodeId.HasValue)
            listings = listings.Where(listing => listing.BodyCodeId == query.BodyCodeId.Value);

        if (query.EngineCodeId.HasValue)
            listings = listings.Where(listing => listing.EngineCodeId == query.EngineCodeId.Value);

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
        }

        // Listing currently has ListingStatus, but no separate moderation status property.
        if (!string.IsNullOrWhiteSpace(query.ModerationStatusCode))
        {
        }

        if (query.IsVip.HasValue)
            listings = listings.Where(listing => listing.IsVip == query.IsVip.Value);

        if (query.IsFeatured.HasValue)
            listings = listings.Where(listing => listing.IsFeatured == query.IsFeatured.Value);

        if (query.HasImages == true)
            listings = listings.Where(listing => listing.Images.Any());

        if (!string.IsNullOrWhiteSpace(query.OemNumber))
        {
            var oemNumber = query.OemNumber.Trim();
            listings = listings.Where(listing => listing.OemCode != null && listing.OemCode.Contains(oemNumber));
        }

        if (!string.IsNullOrWhiteSpace(query.PartNumber))
        {
            var partNumber = query.PartNumber.Trim();
            listings = listings.Where(listing =>
                (listing.OemCode != null && listing.OemCode.Contains(partNumber)) ||
                (listing.AlternativeCode != null && listing.AlternativeCode.Contains(partNumber)) ||
                listing.PartName.Contains(partNumber));
        }

        if (!string.IsNullOrWhiteSpace(query.AlternativePartNumber))
        {
            var alternativePartNumber = query.AlternativePartNumber.Trim();
            listings = listings.Where(listing => listing.AlternativeCode != null && listing.AlternativeCode.Contains(alternativePartNumber));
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
            var compatibilityKeyword = query.CompatibilityKeyword.Trim();
            listings = listings.Where(listing =>
                (listing.Brand != null && listing.Brand.Name.Contains(compatibilityKeyword)) ||
                (listing.CarModel != null &&
                    (listing.CarModel.Name.Contains(compatibilityKeyword) ||
                        (listing.CarModel.DisplayName != null && listing.CarModel.DisplayName.Contains(compatibilityKeyword)))) ||
                (listing.CarGeneration != null &&
                    (listing.CarGeneration.Name.Contains(compatibilityKeyword) ||
                        (listing.CarGeneration.MainCode != null && listing.CarGeneration.MainCode.Contains(compatibilityKeyword)))) ||
                (listing.BodyCode != null &&
                    (listing.BodyCode.Code.Contains(compatibilityKeyword) ||
                        (listing.BodyCode.BodyTypeName != null && listing.BodyCode.BodyTypeName.Contains(compatibilityKeyword)))) ||
                (listing.EngineCode != null &&
                    (listing.EngineCode.Code.Contains(compatibilityKeyword) ||
                        (listing.EngineCode.Name != null && listing.EngineCode.Name.Contains(compatibilityKeyword)))) ||
                (listing.PartCategory != null &&
                    (listing.PartCategory.Name.Contains(compatibilityKeyword) ||
                        _context.EntityTranslations.Any(translation =>
                            translation.IsActive &&
                            translation.EntityName == nameof(PartCategory) &&
                            translation.EntityId == listing.PartCategoryId &&
                            translation.FieldName == "Name" &&
                            translation.Value.Contains(compatibilityKeyword)))) ||
                (listing.PartSubCategory != null &&
                    (listing.PartSubCategory.Name.Contains(compatibilityKeyword) ||
                        _context.EntityTranslations.Any(translation =>
                            translation.IsActive &&
                            translation.EntityName == nameof(PartSubCategory) &&
                            translation.EntityId == listing.PartSubCategoryId &&
                            translation.FieldName == "Name" &&
                            translation.Value.Contains(compatibilityKeyword)))));
        }

        return query.SortBy switch
        {
            ListingSearchSortOption.Oldest => listings
                .OrderBy(listing => listing.CreatedAt)
                .ThenBy(listing => listing.Id),
            ListingSearchSortOption.PriceLowToHigh => listings
                .OrderBy(listing => listing.Price)
                .ThenByDescending(listing => listing.CreatedAt)
                .ThenByDescending(listing => listing.Id),
            ListingSearchSortOption.PriceHighToLow => listings
                .OrderByDescending(listing => listing.Price)
                .ThenByDescending(listing => listing.CreatedAt)
                .ThenByDescending(listing => listing.Id),
            ListingSearchSortOption.VipFirst => listings
                .OrderByDescending(listing => listing.IsVip)
                .ThenByDescending(listing => listing.CreatedAt)
                .ThenByDescending(listing => listing.Id),
            ListingSearchSortOption.FeaturedFirst => listings
                .OrderByDescending(listing => listing.IsFeatured)
                .ThenByDescending(listing => listing.CreatedAt)
                .ThenByDescending(listing => listing.Id),
            ListingSearchSortOption.MostViewed => listings
                .OrderByDescending(listing => listing.ViewCount)
                .ThenByDescending(listing => listing.CreatedAt)
                .ThenByDescending(listing => listing.Id),
            _ => listings
                .OrderByDescending(listing => listing.CreatedAt)
                .ThenByDescending(listing => listing.Id)
        };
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
        return await ActiveListingsQuery()
            .OrderByDescending(listing => listing.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Listing>> GetFeaturedListingsAsync(int take, CancellationToken cancellationToken = default)
    {
        return await ActiveListingsQuery()
            .Where(listing => listing.IsFeatured)
            .OrderByDescending(listing => listing.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Listing>> GetVipListingsAsync(int take, CancellationToken cancellationToken = default)
    {
        return await ActiveListingsQuery()
            .Where(listing => listing.IsVip)
            .OrderByDescending(listing => listing.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Listing>> GetListingsBySellerAsync(int sellerProfileId, int take, CancellationToken cancellationToken = default)
    {
        return await ActiveListingsQuery()
            .Where(listing => listing.SellerProfileId == sellerProfileId)
            .OrderByDescending(listing => listing.CreatedAt)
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
