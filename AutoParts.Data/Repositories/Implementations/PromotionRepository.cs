using AutoParts.Core.Entities.Promotions;
using AutoParts.Data.Context;
using AutoParts.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Data.Repositories.Implementations;

public class PromotionRepository : IPromotionRepository
{
    private readonly AutoPartsDbContext _context;

    public PromotionRepository(AutoPartsDbContext context)
    {
        _context = context;
    }

    public async Task<List<PromotionPackage>> GetActivePackagesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.PromotionPackages
            .AsNoTracking()
            .Where(package => package.IsActive)
            .OrderBy(package => package.DisplayOrder)
            .ThenBy(package => package.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<ListingPromotion?> GetActiveListingPromotionAsync(int listingId, CancellationToken cancellationToken = default)
    {
        var utcNow = DateTime.UtcNow;

        return await _context.ListingPromotions
            .AsNoTracking()
            .Include(promotion => promotion.PromotionPackage)
            .Include(promotion => promotion.Listing)
            .FirstOrDefaultAsync(
                promotion => promotion.ListingId == listingId &&
                    promotion.IsActive &&
                    promotion.StartsAt <= utcNow &&
                    promotion.EndsAt > utcNow,
                cancellationToken);
    }

    public async Task<SellerSubscription?> GetActiveSellerSubscriptionAsync(int sellerProfileId, CancellationToken cancellationToken = default)
    {
        var utcNow = DateTime.UtcNow;

        return await _context.SellerSubscriptions
            .AsNoTracking()
            .Include(subscription => subscription.PromotionPackage)
            .Include(subscription => subscription.SellerProfile)
            .FirstOrDefaultAsync(
                subscription => subscription.SellerProfileId == sellerProfileId &&
                    subscription.IsActive &&
                    subscription.StartsAt <= utcNow &&
                    subscription.EndsAt > utcNow,
                cancellationToken);
    }

    public async Task<List<AdCampaign>> GetActiveCampaignsByPlacementCodeAsync(string placementCode, CancellationToken cancellationToken = default)
    {
        var utcNow = DateTime.UtcNow;

        return await _context.AdCampaigns
            .AsNoTracking()
            .Include(campaign => campaign.AdPlacement)
            .Where(campaign => campaign.IsActive &&
                campaign.AdPlacement.IsActive &&
                campaign.AdPlacement.Code == placementCode &&
                campaign.StartsAt <= utcNow &&
                campaign.EndsAt > utcNow)
            .OrderByDescending(campaign => campaign.Priority)
            .ThenByDescending(campaign => campaign.StartsAt)
            .ToListAsync(cancellationToken);
    }

}
