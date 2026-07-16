using AutoParts.Core.Entities.Sellers;
using AutoParts.Core.Enums;
using AutoParts.Data.Context;
using AutoParts.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Data.Repositories.Implementations;

public class SellerRepository : ISellerRepository
{
    private readonly AutoPartsDbContext _context;

    public SellerRepository(AutoPartsDbContext context)
    {
        _context = context;
    }

    public IQueryable<SellerProfile> GetQueryable()
    {
        return _context.SellerProfiles
            .AsNoTracking()
            .Include(seller => seller.SellerProfileType)
            .Include(seller => seller.City);
    }

    public async Task<SellerProfile?> GetDetailByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await DetailQuery()
            .FirstOrDefaultAsync(seller => seller.Id == id, cancellationToken);
    }

    public async Task<SellerProfile?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        return await DetailQuery()
            .FirstOrDefaultAsync(seller => seller.Slug == slug, cancellationToken);
    }

    public async Task<SellerProfile?> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await DetailQuery()
            .FirstOrDefaultAsync(seller => seller.OwnerUserId == userId, cancellationToken);
    }

    public async Task<List<SellerProfile>> GetLatestVerifiedSellersAsync(int take, CancellationToken cancellationToken = default)
    {
        return await GetQueryable()
            .Where(seller => seller.IsActive && seller.IsVerified && seller.Status == ModerationStatus.Approved)
            .OrderByDescending(seller => _context.SellerSubscriptions.Any(s => s.SellerProfileId == seller.Id && s.Status == "Active" && s.StartsAt <= DateTime.UtcNow && s.EndsAt > DateTime.UtcNow && s.StorePriorityBoostEnabled))
            .ThenByDescending(seller => _context.SellerSubscriptions.Where(s => s.SellerProfileId == seller.Id && s.Status == "Active" && s.StartsAt <= DateTime.UtcNow && s.EndsAt > DateTime.UtcNow).Max(s => (int?)s.DisplayPrioritySnapshot) ?? 0)
            .ThenByDescending(seller => seller.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<SellerBranch>> GetBranchesBySellerAsync(int sellerProfileId, CancellationToken cancellationToken = default)
    {
        return await _context.SellerBranches
            .AsNoTracking()
            .Include(branch => branch.City)
            .Where(branch => branch.SellerProfileId == sellerProfileId && branch.IsActive)
            .OrderByDescending(branch => branch.IsMain)
            .ThenBy(branch => branch.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<SellerBrand>> GetBrandsBySellerAsync(int sellerProfileId, CancellationToken cancellationToken = default)
    {
        return await _context.SellerBrands
            .AsNoTracking()
            .Include(sellerBrand => sellerBrand.Brand)
            .Where(sellerBrand => sellerBrand.SellerProfileId == sellerProfileId)
            .OrderBy(sellerBrand => sellerBrand.Brand.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> SlugExistsAsync(string slug, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        return await _context.SellerProfiles
            .AsNoTracking()
            .AnyAsync(seller => seller.Slug == slug && (!excludeId.HasValue || seller.Id != excludeId.Value), cancellationToken);
    }

    private IQueryable<SellerProfile> DetailQuery()
    {
        return _context.SellerProfiles
            .AsNoTracking()
            .Include(seller => seller.SellerProfileType)
            .Include(seller => seller.City)
            .Include(seller => seller.Branches)
                .ThenInclude(branch => branch.City)
            .Include(seller => seller.WorkingHours)
            .Include(seller => seller.Brands)
                .ThenInclude(sellerBrand => sellerBrand.Brand)
            .Include(seller => seller.StatusHistories)
            .AsSplitQuery();
    }
}
