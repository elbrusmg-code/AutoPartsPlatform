using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.PartRequests.Dtos;

namespace AutoParts.Business.Features.PartRequests.Interfaces;

public interface IPartRequestService
{
    Task<ServiceResult<List<PartRequestCardDto>>> GetOpenRequestsAsync(
        int take = 20,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<PublicPartRequestCardDto>>> GetPublicOpenRequestsAsync(
        PublicPartRequestQueryRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<PartRequestCardDto>>> GetUserRequestsAsync(
        int userId,
        int take = 20,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<PartRequestDetailDto>> GetDetailAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<PublicPartRequestDetailDto>> GetPublicDetailAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<PartRequestDetailDto>> GetOwnedDetailAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<PartRequestDetailDto>> AcceptOfferAsync(
        int partRequestId,
        int offerId,
        int userId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<PartRequestDetailDto>> RejectOfferAsync(
        int partRequestId,
        int offerId,
        int userId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<PartRequestMutationResultDto>> CreateAsync(
        CreatePartRequestRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<PartRequestMutationResultDto>> UpdateAsync(
        int id,
        UpdatePartRequestRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> DeleteAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<PartRequestMutationResultDto>> ChangeStatusAsync(
        int id,
        ChangePartRequestStatusRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<PartRequestStatusHistoryDto>>> GetStatusHistoryAsync(
        int partRequestId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<List<SellerOfferCardDto>>> GetOffersByRequestAsync(
        int partRequestId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<SellerOfferDetailDto>> GetOfferDetailAsync(
        int offerId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<SellerOfferMutationResultDto>> CreateOfferAsync(
        CreateSellerOfferRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<SellerOfferMutationResultDto>> UpdateOfferAsync(
        int offerId,
        UpdateSellerOfferRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<SellerOfferMutationResultDto>> ChangeOfferStatusAsync(
        int offerId,
        ChangeSellerOfferStatusRequest request,
        CancellationToken cancellationToken = default);
}
