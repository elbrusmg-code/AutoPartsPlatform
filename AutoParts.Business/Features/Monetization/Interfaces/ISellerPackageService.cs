using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Monetization.Dtos;

namespace AutoParts.Business.Features.Monetization.Interfaces;

public interface ISellerPackageService
{
    Task<ServiceResult<SellerPackageSubscriptionDto>> ActivateAsync(ActivateSellerPackageRequest request, CancellationToken ct = default);
    Task<ServiceResult<List<SellerPackageSubscriptionDto>>> GetAdminAsync(CancellationToken ct = default);
    Task<ServiceResult<SellerPackageSubscriptionDto>> GetAsync(int id, CancellationToken ct = default);
    Task<ServiceResult<SellerPackageSubscriptionDto>> ChangeStatusAsync(int id, string operation, SellerPackageActionRequest request, CancellationToken ct = default);
    Task<ServiceResult<List<SellerPackageSubscriptionDto>>> GetMineAsync(int userId, CancellationToken ct = default);
}
