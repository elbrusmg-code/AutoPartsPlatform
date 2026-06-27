using AutoParts.Core.Entities.Sellers;

namespace AutoParts.Data.Repositories.Interfaces;

public interface ISellerRepository
{
    IQueryable<SellerProfile> GetQueryable();

    Task<SellerProfile?> GetDetailByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<SellerProfile?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);

    Task<SellerProfile?> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default);

    Task<List<SellerProfile>> GetLatestVerifiedSellersAsync(int take, CancellationToken cancellationToken = default);

    Task<List<SellerBranch>> GetBranchesBySellerAsync(int sellerProfileId, CancellationToken cancellationToken = default);

    Task<List<SellerBrand>> GetBrandsBySellerAsync(int sellerProfileId, CancellationToken cancellationToken = default);

    Task<bool> SlugExistsAsync(string slug, int? excludeId = null, CancellationToken cancellationToken = default);
}
