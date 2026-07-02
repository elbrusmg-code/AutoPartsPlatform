using AutoParts.Core.Entities.Requests;
using AutoParts.Core.Enums;
using AutoParts.Data.Context;
using AutoParts.Data.Repositories.Interfaces;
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
        var utcNow = DateTime.UtcNow;

        return await GetQueryable()
            .Where(request => (request.Status == PartRequestStatus.Open ||
                    request.Status == PartRequestStatus.OfferReceived) &&
                (!request.ExpiresAt.HasValue || request.ExpiresAt > utcNow))
            .OrderByDescending(request => request.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);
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
}
