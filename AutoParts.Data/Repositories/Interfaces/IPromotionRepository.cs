using AutoParts.Core.Entities.Promotions;

namespace AutoParts.Data.Repositories.Interfaces;

public interface IPromotionRepository
{
    Task<List<PromotionPackage>> GetActivePackagesAsync(CancellationToken cancellationToken = default);

    Task<ListingPromotion?> GetActiveListingPromotionAsync(int listingId, CancellationToken cancellationToken = default);

    Task<SellerSubscription?> GetActiveSellerSubscriptionAsync(int sellerProfileId, CancellationToken cancellationToken = default);

    Task<List<AdCampaign>> GetActiveCampaignsByPlacementCodeAsync(string placementCode, CancellationToken cancellationToken = default);
}
