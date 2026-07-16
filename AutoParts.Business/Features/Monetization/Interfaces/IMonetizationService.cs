using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Monetization.Dtos;

namespace AutoParts.Business.Features.Monetization.Interfaces;

public interface IMonetizationService
{
    Task<ServiceResult<List<PromotionPackageDto>>> GetPromotionPackagesAsync(
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<PromotionPackageDto>>> GetAdminPromotionPackagesAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<PromotionPackageDto>> GetAdminPromotionPackageAsync(int id, CancellationToken cancellationToken = default);
    Task<ServiceResult<PromotionPackageDto>> CreatePromotionPackageAsync(UpsertPromotionPackageRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<PromotionPackageDto>> UpdatePromotionPackageAsync(int id, UpsertPromotionPackageRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<PromotionPackageDto>> ChangePromotionPackageStatusAsync(int id, ChangePromotionPackageStatusRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<PromotionPackagePlanDto>> SavePromotionPackagePlanAsync(int packageId,int? planId,UpsertPromotionPackagePlanRequest request,CancellationToken cancellationToken=default);
    Task<ServiceResult<PromotionPackagePlanDto>> ArchivePromotionPackagePlanAsync(int packageId,int planId,int adminUserId,CancellationToken cancellationToken=default);
    Task<ServiceResult<PromotionCreditsDto>> GetMyPromotionCreditsAsync(int userId, CancellationToken cancellationToken = default);
    Task<ServiceResult<ManualBumpResultDto>> ManualBumpListingAsync(int listingId, int userId, string idempotencyKey, CancellationToken cancellationToken = default);
    Task<ServiceResult<PromotionCreditGrantResultDto>> GrantPromotionCreditsAsync(AdminGrantPromotionCreditsRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<ListingPromotionDto>> CreateListingPromotionAsync(
        CreateListingPromotionRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Gets all promotions for a specific listing belonging to the calling user.</summary>
    Task<ServiceResult<List<ListingPromotionDto>>> GetMyListingPromotionsAsync(
        int listingId,
        int userId,
        CancellationToken cancellationToken = default);

    /// <summary>Owner can cancel a pending or active promotion on their own listing.</summary>
    Task<ServiceResult<ListingPromotionDto>> CancelListingPromotionAsync(
        int promotionId,
        int userId,
        CancellationToken cancellationToken = default);

    /// <summary>Admin listing promotions with optional filters.</summary>
    Task<ServiceResult<List<ListingPromotionDto>>> GetListingPromotionsAsync(
        string? status = null,
        string? type = null,
        int? listingId = null,
        int take = 100,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<ListingPromotionDto>> ApproveListingPromotionAsync(
        int promotionId,
        int adminUserId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<ListingPromotionDto>> RejectListingPromotionAsync(
        int promotionId,
        RejectListingPromotionRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Admin can cancel any active or pending promotion.</summary>
    Task<ServiceResult<ListingPromotionDto>> CancelAdminListingPromotionAsync(
        int promotionId,
        int adminUserId,
        CancellationToken cancellationToken = default);

    /// <summary>Mark all promotions whose EndsAt has passed as Expired. Run via background job.</summary>
    Task<ServiceResult<int>> MarkExpiredPromotionsAsync(
        CancellationToken cancellationToken = default);

    Task<ServiceResult<SellerSubscriptionDto>> CreateSellerSubscriptionAsync(
        CreateSellerSubscriptionRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<AdPlacementDto>>> GetAdPlacementsAsync(
        CancellationToken cancellationToken = default);

    Task<ServiceResult<AdCampaignDto>> CreateAdCampaignAsync(
        CreateAdCampaignRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<PaymentProviderDto>>> GetPaymentProvidersAsync(
        CancellationToken cancellationToken = default);

    Task<ServiceResult<PaymentTransactionMutationResultDto>> CreatePaymentTransactionAsync(
        CreatePaymentTransactionRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<PaymentTransactionDto>> GetPaymentTransactionAsync(
        string transactionNumber,
        int? userId = null,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<PaymentTransactionDto>>> GetLatestPaymentTransactionsAsync(
        int take = 50,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<PaymentTransactionDto>> ChangePaymentStatusAsync(
        string transactionNumber,
        ChangePaymentStatusRequest request,
        CancellationToken cancellationToken = default);
}
