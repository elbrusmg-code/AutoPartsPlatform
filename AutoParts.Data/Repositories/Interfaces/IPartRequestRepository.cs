using AutoParts.Core.Entities.Requests;
using AutoParts.Data.Search.PartRequests;

namespace AutoParts.Data.Repositories.Interfaces;

public interface IPartRequestRepository
{
    IQueryable<PartRequest> GetQueryable();

    Task<PartRequest?> GetDetailByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<List<PartRequest>> GetOpenRequestsAsync(int take, CancellationToken cancellationToken = default);

    Task<List<PartRequest>> SearchPublicRequestsAsync(
        PartRequestPublicQuery query,
        CancellationToken cancellationToken = default);

    Task<PartRequest?> GetPublicDetailByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<List<PartRequest>> GetRequestsByUserAsync(int userId, int take, CancellationToken cancellationToken = default);

    Task<List<SellerOffer>> GetOffersByRequestAsync(int partRequestId, CancellationToken cancellationToken = default);

    Task<SellerOffer?> GetOfferDetailAsync(int offerId, CancellationToken cancellationToken = default);

    Task<bool> SellerHasOfferForRequestAsync(int sellerProfileId, int partRequestId, CancellationToken cancellationToken = default);
}
