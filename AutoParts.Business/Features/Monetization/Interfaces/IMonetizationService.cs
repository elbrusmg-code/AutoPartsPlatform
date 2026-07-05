using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Monetization.Dtos;

namespace AutoParts.Business.Features.Monetization.Interfaces;

public interface IMonetizationService
{
    Task<ServiceResult<List<PromotionPackageDto>>> GetPromotionPackagesAsync(
        CancellationToken cancellationToken = default);

    Task<ServiceResult<ListingPromotionDto>> CreateListingPromotionAsync(
        CreateListingPromotionRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<ListingPromotionDto>>> GetListingPromotionsAsync(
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
