using AutoParts.Core.Entities.Requests;
using AutoParts.Core.Entities.Parts;
using AutoParts.Core.Enums;
using AutoParts.Data.Context;
using AutoParts.Data.Repositories.Interfaces;
using AutoParts.Data.Search.PartRequests;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Data.Repositories.Implementations;

public class PartRequestRepository : IPartRequestRepository
{
    private readonly AutoPartsDbContext _context;

    public PartRequestRepository(AutoPartsDbContext context)
    {
        _context = context;
    }

    public IQueryable<PartRequest> GetQueryable()
    {
        return _context.PartRequests
            .AsNoTracking()
            .Include(request => request.Images)
            .Include(request => request.Offers)
            .Include(request => request.City)
            .Include(request => request.Brand)
            .Include(request => request.CarModel)
            .Include(request => request.CarGeneration)
            .Include(request => request.PartCategory)
            .Include(request => request.PartSubCategory)
            .Include(request => request.Currency);
    }

    public async Task<PartRequest?> GetDetailByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await DetailQuery()
            .FirstOrDefaultAsync(request => request.Id == id, cancellationToken);
    }

    public async Task<List<PartRequest>> GetOpenRequestsAsync(int take, CancellationToken cancellationToken = default)
    {
        return await PublicVisibilityQuery(GetQueryable())
            .OrderByDescending(request => request.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<PartRequest>> SearchPublicRequestsAsync(
        PartRequestPublicQuery query,
        CancellationToken cancellationToken = default)
    {
        query ??= new PartRequestPublicQuery();

        var requests = ApplyPublicFilters(PublicVisibilityQuery(GetQueryable()), query);
        var page = query.Page < 1 ? 1 : query.Page;
        var take = query.Take < 1 ? 20 : query.Take > 50 ? 50 : query.Take;

        return await requests
            .OrderByDescending(request => request.CreatedAt)
            .ThenByDescending(request => request.Id)
            .Skip((page - 1) * take)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<PartRequest?> GetPublicDetailByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await PublicVisibilityQuery(DetailQuery())
            .FirstOrDefaultAsync(request => request.Id == id, cancellationToken);
    }

    public async Task<List<PartRequest>> GetRequestsByUserAsync(int userId, int take, CancellationToken cancellationToken = default)
    {
        return await GetQueryable()
            .Where(request => request.UserId == userId)
            .OrderByDescending(request => request.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<SellerOffer>> GetOffersByRequestAsync(int partRequestId, CancellationToken cancellationToken = default)
    {
        return await _context.SellerOffers
            .AsNoTracking()
            .Include(offer => offer.SellerProfile)
                .ThenInclude(seller => seller.City)
            .Include(offer => offer.Currency)
            .Include(offer => offer.Images)
            .AsSplitQuery()
            .Where(offer => offer.PartRequestId == partRequestId)
            .OrderByDescending(offer => offer.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<SellerOffer?> GetOfferDetailAsync(int offerId, CancellationToken cancellationToken = default)
    {
        return await _context.SellerOffers
            .AsNoTracking()
            .Include(offer => offer.PartRequest)
            .Include(offer => offer.SellerProfile)
            .Include(offer => offer.Currency)
            .Include(offer => offer.Images)
            .AsSplitQuery()
            .FirstOrDefaultAsync(offer => offer.Id == offerId, cancellationToken);
    }

    public async Task<bool> SellerHasOfferForRequestAsync(int sellerProfileId, int partRequestId, CancellationToken cancellationToken = default)
    {
        return await _context.SellerOffers
            .AsNoTracking()
            .AnyAsync(offer => offer.SellerProfileId == sellerProfileId && offer.PartRequestId == partRequestId, cancellationToken);
    }

    private IQueryable<PartRequest> DetailQuery()
    {
        return _context.PartRequests
            .AsNoTracking()
            .Include(request => request.Images)
            .Include(request => request.Offers)
                .ThenInclude(offer => offer.Images)
            .Include(request => request.Offers)
                .ThenInclude(offer => offer.SellerProfile)
                    .ThenInclude(seller => seller.City)
            .Include(request => request.Offers)
                .ThenInclude(offer => offer.Currency)
            .Include(request => request.City)
            .Include(request => request.Brand)
            .Include(request => request.CarModel)
            .Include(request => request.CarGeneration)
            .Include(request => request.BodyCode)
            .Include(request => request.EngineCode)
            .Include(request => request.PartCategory)
            .Include(request => request.PartSubCategory)
            .Include(request => request.Currency)
            .Include(request => request.StatusHistories)
            .AsSplitQuery();
    }

    private static IQueryable<PartRequest> PublicVisibilityQuery(IQueryable<PartRequest> requests)
    {
        var utcNow = DateTime.UtcNow;

        return requests.Where(request =>
            (request.Status == PartRequestStatus.Open ||
                request.Status == PartRequestStatus.OfferReceived) &&
            (!request.ExpiresAt.HasValue || request.ExpiresAt > utcNow));
    }

    private IQueryable<PartRequest> ApplyPublicFilters(
        IQueryable<PartRequest> requests,
        PartRequestPublicQuery query)
    {
        if (query.Status.HasValue)
        {
            if (query.Status is not (PartRequestStatus.Open or PartRequestStatus.OfferReceived))
                return requests.Where(request => false);

            requests = requests.Where(request => request.Status == query.Status);
        }

        if (query.BrandId.HasValue)
            requests = requests.Where(request => request.BrandId == query.BrandId.Value);

        if (query.CarModelId.HasValue)
            requests = requests.Where(request => request.CarModelId == query.CarModelId.Value);

        if (query.CarGenerationId.HasValue)
            requests = requests.Where(request => request.CarGenerationId == query.CarGenerationId.Value);

        if (query.PartCategoryId.HasValue)
            requests = requests.Where(request => request.PartCategoryId == query.PartCategoryId.Value);

        if (query.PartSubCategoryId.HasValue)
            requests = requests.Where(request => request.PartSubCategoryId == query.PartSubCategoryId.Value);

        if (query.CityId.HasValue)
            requests = requests.Where(request => request.CityId == query.CityId.Value);

        if (!string.IsNullOrWhiteSpace(query.OemCode))
        {
            var oemCode = query.OemCode.Trim();
            requests = requests.Where(request => request.OemCode != null && request.OemCode.Contains(oemCode));
        }

        if (!string.IsNullOrWhiteSpace(query.AlternativeCode))
        {
            var alternativeCode = query.AlternativeCode.Trim();
            requests = requests.Where(request =>
                request.AlternativeCode != null && request.AlternativeCode.Contains(alternativeCode));
        }

        if (!string.IsNullOrWhiteSpace(query.Query))
            requests = ApplyKeywordFilter(requests, query.Query);

        return requests;
    }

    private IQueryable<PartRequest> ApplyKeywordFilter(IQueryable<PartRequest> requests, string keyword)
    {
        var normalizedKeyword = keyword.Trim().ToLowerInvariant();

        return requests.Where(request =>
            request.PartName.ToLower().Contains(normalizedKeyword) ||
            (request.Description != null && request.Description.ToLower().Contains(normalizedKeyword)) ||
            (request.OemCode != null && request.OemCode.ToLower().Contains(normalizedKeyword)) ||
            (request.AlternativeCode != null && request.AlternativeCode.ToLower().Contains(normalizedKeyword)) ||
            (request.PartCategory != null && request.PartCategory.Name.ToLower().Contains(normalizedKeyword)) ||
            (request.PartSubCategory != null && request.PartSubCategory.Name.ToLower().Contains(normalizedKeyword)) ||
            _context.EntityTranslations.Any(translation =>
                translation.IsActive &&
                translation.EntityName == nameof(PartCategory) &&
                translation.EntityId == request.PartCategoryId &&
                translation.FieldName == "Name" &&
                translation.Value.ToLower().Contains(normalizedKeyword)) ||
            _context.EntityTranslations.Any(translation =>
                translation.IsActive &&
                translation.EntityName == nameof(PartSubCategory) &&
                translation.EntityId == request.PartSubCategoryId &&
                translation.FieldName == "Name" &&
                translation.Value.ToLower().Contains(normalizedKeyword)) ||
            (request.Brand != null && request.Brand.Name.ToLower().Contains(normalizedKeyword)) ||
            (request.CarModel != null && request.CarModel.Name.ToLower().Contains(normalizedKeyword)) ||
            (request.City != null && request.City.Name.ToLower().Contains(normalizedKeyword)) ||
            _context.PartAliases.Any(alias =>
                alias.IsActive &&
                alias.NormalizedKeyword.Contains(normalizedKeyword) &&
                ((alias.PartCategoryId.HasValue && alias.PartCategoryId == request.PartCategoryId) ||
                    (alias.PartSubCategoryId.HasValue && alias.PartSubCategoryId == request.PartSubCategoryId))));
    }
}
