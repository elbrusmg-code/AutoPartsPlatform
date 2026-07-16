using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Monetization.Dtos;

namespace AutoParts.Business.Features.Monetization.Interfaces;

public interface IPromotionShopService
{
    Task<ServiceResult<PromotionShopDto>> GetShopAsync(int userId, CancellationToken ct = default);
    Task<ServiceResult<PromotionShopPackageDto>> GetPackageAsync(int userId, string packageCode, CancellationToken ct = default);
    Task<ServiceResult<PromotionEntitlementsDto>> GetEntitlementsAsync(int userId, CancellationToken ct = default);
    Task<ServiceResult<List<PromotionListingOptionDto>>> GetListingOptionsAsync(int userId, CancellationToken ct = default);
    Task<ServiceResult<PromotionEntitlementsDto>> RemoveAutoBumpListingAsync(int userId, int subscriptionId, int listingId, CancellationToken ct = default);
    Task<ServiceResult<PromotionShopActivationDto>> ActivateAsync(int userId, ActivatePromotionShopRequest request, CancellationToken ct = default);
}
