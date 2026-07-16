using AutoParts.Core.Entities.Listings;
using AutoParts.Data.Search.Listings;

namespace AutoParts.Data.Repositories.Interfaces;

public interface IListingRepository
{
    IQueryable<Listing> GetQueryable();

    Task<ListingSearchResult> SearchAsync(
        ListingSearchQuery query,
        CancellationToken cancellationToken = default);

    IQueryable<Listing> BuildSearchQuery(ListingSearchQuery query);

    Task<Listing?> GetDetailByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Listing?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);

    Task<List<Listing>> GetLatestActiveListingsAsync(int take, CancellationToken cancellationToken = default);

    Task<List<Listing>> GetFeaturedListingsAsync(int take, CancellationToken cancellationToken = default);

    Task<List<Listing>> GetVipListingsAsync(int take, CancellationToken cancellationToken = default);
    Task<List<Listing>> GetPremiumListingsAsync(int take, CancellationToken cancellationToken = default);

    Task<List<Listing>> GetListingsBySellerAsync(int sellerProfileId, int take, CancellationToken cancellationToken = default);

    Task<bool> SlugExistsAsync(string slug, int? excludeId = null, CancellationToken cancellationToken = default);
}
