using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Listings.Dtos;

namespace AutoParts.Business.Features.Listings.Interfaces;

public interface IListingService
{
    Task<ServiceResult<ListingStatusChangeResultDto>> ChangeStatusAsync(
        int listingId,
        ChangeListingStatusRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<ListingStatusHistoryDto>>> GetStatusHistoryAsync(
        int listingId,
        int userId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<ListingStatusChangeResultDto>> ResubmitAsync(
        int listingId,
        int userId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<FavoriteStatusDto>> AddFavoriteAsync(
        int listingId,
        int userId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> RemoveFavoriteAsync(
        int listingId,
        int userId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<FavoriteStatusDto>> IsFavoriteAsync(
        int listingId,
        int userId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<ListingCardDto>>> GetUserFavoritesAsync(
        int userId,
        int take = 20,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<ListingCardDto>>> GetUserListingsAsync(
        int userId,
        int take = 20,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<ListingDetailDto>> GetUserListingDetailAsync(
        int listingId,
        int userId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> TrackViewAsync(
        TrackListingViewRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<ListingMutationResultDto>> CreateAsync(
        CreateListingRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<ListingMutationResultDto>> CreateGuestAsync(
        CreateListingRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<ListingMutationResultDto>> UpdateAsync(
        int id,
        UpdateListingRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> DeleteAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<ListingSearchResponse>> SearchAsync(
        ListingSearchRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<ListingCardDto>>> GetLatestAsync(
        int take = 12,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<ListingCardDto>>> GetFeaturedAsync(
        int take = 12,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<ListingCardDto>>> GetVipAsync(
        int take = 12,
        CancellationToken cancellationToken = default);
    Task<ServiceResult<List<ListingCardDto>>> GetPremiumAsync(int take = 8, CancellationToken cancellationToken = default);
    Task<ServiceResult<PromotedListingBlocksDto>> GetPromotedBlocksAsync(int take = 8, CancellationToken cancellationToken = default);

    Task<ServiceResult<List<ListingCardDto>>> GetRelatedAsync(
        int listingId,
        int take = 6,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<ListingCardDto>>> GetSameSellerAsync(
        int listingId,
        int take = 6,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<ListingDetailDto>> GetDetailAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<ListingDetailDto>> GetDetailBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default);
}
