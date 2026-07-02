using AutoParts.Business.Common.Localization;
using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.PartRequests.Dtos;
using AutoParts.Business.Features.PartRequests.Interfaces;
using AutoParts.Business.Features.PartRequests.Mappings;
using AutoParts.Core.Entities.Requests;
using AutoParts.Core.Entities.Sellers;
using AutoParts.Core.Enums;
using AutoParts.Data.Repositories.Interfaces;
using AutoParts.Data.UnitOfWork.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Business.Features.PartRequests.Services;

public class PartRequestService : IPartRequestService
{
    private readonly IPartRequestRepository _partRequestRepository;
    private readonly ISellerRepository _sellerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBusinessLocalizer _localizer;

    public PartRequestService(
        IPartRequestRepository partRequestRepository,
        ISellerRepository sellerRepository,
        IUnitOfWork unitOfWork,
        IBusinessLocalizer localizer)
    {
        _partRequestRepository = partRequestRepository;
        _sellerRepository = sellerRepository;
        _unitOfWork = unitOfWork;
        _localizer = localizer;
    }

    public async Task<ServiceResult<List<PartRequestCardDto>>> GetOpenRequestsAsync(
        int take = 20,
        CancellationToken cancellationToken = default)
    {
        var requests = await _partRequestRepository.GetOpenRequestsAsync(
            NormalizeTake(take),
            cancellationToken);

        return ServiceResult<List<PartRequestCardDto>>.Success(
            requests.Select(request => request.ToCardDto()).ToList(),
            _localizer["PartRequests.Loaded"]);
    }

    public async Task<ServiceResult<List<PublicPartRequestCardDto>>> GetPublicOpenRequestsAsync(
        PublicPartRequestQueryRequest request,
        CancellationToken cancellationToken = default)
    {
        request ??= new PublicPartRequestQueryRequest();
        request.Query = NormalizeOptional(request.Query);
        request.OemCode = NormalizeOptional(request.OemCode);
        request.AlternativeCode = NormalizeOptional(request.AlternativeCode);
        request.Page = request.Page < 1 ? 1 : request.Page;
        request.Take = NormalizeTake(request.Take);

        var requests = await _partRequestRepository.SearchPublicRequestsAsync(
            request.ToSearchQuery(),
            cancellationToken);

        return ServiceResult<List<PublicPartRequestCardDto>>.Success(
            requests.Select(item => item.ToPublicCardDto()).ToList(),
            _localizer["PartRequests.Loaded"]);
    }

    public async Task<ServiceResult<List<PartRequestCardDto>>> GetUserRequestsAsync(
        int userId,
        int take = 20,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
            return ServiceResult<List<PartRequestCardDto>>.Failure(_localizer["PartRequests.InvalidOwner"]);

        var requests = await _partRequestRepository.GetRequestsByUserAsync(
            userId,
            NormalizeTake(take),
            cancellationToken);

        return ServiceResult<List<PartRequestCardDto>>.Success(
            requests.Select(request => request.ToCardDto()).ToList(),
            _localizer["PartRequests.Loaded"]);
    }

    public async Task<ServiceResult<PartRequestDetailDto>> GetDetailAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var request = await _partRequestRepository.GetDetailByIdAsync(id, cancellationToken);

        if (request is null)
            return ServiceResult<PartRequestDetailDto>.Failure(_localizer["PartRequests.NotFound"]);

        return ServiceResult<PartRequestDetailDto>.Success(
            request.ToDetailDto(),
            _localizer["PartRequests.DetailLoaded"]);
    }

    public async Task<ServiceResult<PublicPartRequestDetailDto>> GetPublicDetailAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var request = await _partRequestRepository.GetPublicDetailByIdAsync(id, cancellationToken);

        if (request is null)
            return ServiceResult<PublicPartRequestDetailDto>.Failure(_localizer["PartRequests.NotFound"]);

        return ServiceResult<PublicPartRequestDetailDto>.Success(
            request.ToPublicDetailDto(),
            _localizer["PartRequests.DetailLoaded"]);
    }

    public async Task<ServiceResult<PartRequestDetailDto>> GetOwnedDetailAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
            return ServiceResult<PartRequestDetailDto>.Failure(_localizer["PartRequests.NotFound"]);

        var request = await _partRequestRepository.GetDetailByIdAsync(id, cancellationToken);

        // Return the same "not found" result for missing and non-owned requests
        // so ownership is enforced without leaking whether the request exists.
        if (request is null || !IsRequestOwner(request, userId))
            return ServiceResult<PartRequestDetailDto>.Failure(_localizer["PartRequests.NotFound"]);

        return ServiceResult<PartRequestDetailDto>.Success(
            request.ToDetailDto(),
            _localizer["PartRequests.DetailLoaded"]);
    }

    public async Task<ServiceResult<PartRequestDetailDto>> AcceptOfferAsync(
        int partRequestId,
        int offerId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (partRequestId <= 0 || offerId <= 0 || userId <= 0)
            return ServiceResult<PartRequestDetailDto>.Failure(_localizer["PartRequests.NotFound"]);

        var request = await LoadTrackedPartRequestDetailAsync(partRequestId, cancellationToken);
        if (request is null || !IsRequestOwner(request, userId))
            return ServiceResult<PartRequestDetailDto>.Failure(_localizer["PartRequests.NotFound"]);

        if (!CanReceiveSellerOffers(request))
            return ServiceResult<PartRequestDetailDto>.Failure(_localizer["PartRequests.InvalidStatus"]);

        var offer = request.Offers.FirstOrDefault(item => item.Id == offerId);
        if (offer is null)
            return ServiceResult<PartRequestDetailDto>.Failure(_localizer["SellerOffers.NotFound"]);

        if (offer.Status != SellerOfferStatus.Pending ||
            request.Offers.Any(item => item.Id != offer.Id && item.Status == SellerOfferStatus.Accepted))
        {
            return ServiceResult<PartRequestDetailDto>.Failure(_localizer["PartRequests.InvalidStatus"]);
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var oldStatus = request.Status;
            offer.Status = SellerOfferStatus.Accepted;

            foreach (var otherOffer in request.Offers.Where(item =>
                item.Id != offer.Id && item.Status == SellerOfferStatus.Pending))
            {
                otherOffer.Status = SellerOfferStatus.Rejected;
            }

            request.Status = PartRequestStatus.Closed;

            await _unitOfWork.Repository<PartRequestStatusHistory>().AddAsync(
                CreateStatusHistory(
                    request.Id,
                    oldStatus,
                    PartRequestStatus.Closed,
                    userId,
                    "Offer accepted."),
                cancellationToken);

            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ServiceResult<PartRequestDetailDto>.Success(
                request.ToDetailDto(),
                _localizer["SellerOffers.Accepted"]);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return ServiceResult<PartRequestDetailDto>.Failure(_localizer["Common.UnexpectedError"]);
        }
    }

    public async Task<ServiceResult<PartRequestDetailDto>> RejectOfferAsync(
        int partRequestId,
        int offerId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (partRequestId <= 0 || offerId <= 0 || userId <= 0)
            return ServiceResult<PartRequestDetailDto>.Failure(_localizer["PartRequests.NotFound"]);

        var request = await LoadTrackedPartRequestDetailAsync(partRequestId, cancellationToken);
        if (request is null || !IsRequestOwner(request, userId))
            return ServiceResult<PartRequestDetailDto>.Failure(_localizer["PartRequests.NotFound"]);

        if (!CanReceiveSellerOffers(request))
            return ServiceResult<PartRequestDetailDto>.Failure(_localizer["PartRequests.InvalidStatus"]);

        var offer = request.Offers.FirstOrDefault(item => item.Id == offerId);
        if (offer is null)
            return ServiceResult<PartRequestDetailDto>.Failure(_localizer["SellerOffers.NotFound"]);

        if (offer.Status != SellerOfferStatus.Pending)
            return ServiceResult<PartRequestDetailDto>.Failure(_localizer["PartRequests.InvalidStatus"]);

        try
        {
            offer.Status = SellerOfferStatus.Rejected;
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ServiceResult<PartRequestDetailDto>.Success(
                request.ToDetailDto(),
                _localizer["SellerOffers.Rejected"]);
        }
        catch
        {
            return ServiceResult<PartRequestDetailDto>.Failure(_localizer["Common.UnexpectedError"]);
        }
    }

    public async Task<ServiceResult<PartRequestMutationResultDto>> CreateAsync(
        CreatePartRequestRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationErrors = ValidateCreateRequest(request);
        if (validationErrors.Count > 0)
            return ServiceResult<PartRequestMutationResultDto>.Failure(validationErrors);

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var entity = request.ToEntity();

            await _unitOfWork.Repository<PartRequest>().AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var images = NormalizeImages(request.Images)
                .Select((image, index) => image.ToImageEntity(entity.Id, index == 0))
                .ToList();

            if (images.Count > 0)
                await _unitOfWork.Repository<PartRequestImage>().AddRangeAsync(images, cancellationToken);

            await _unitOfWork.Repository<PartRequestStatusHistory>().AddAsync(
                CreateStatusHistory(entity.Id, entity.Status, entity.Status, request.UserId, null),
                cancellationToken);

            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ServiceResult<PartRequestMutationResultDto>.Success(
                entity.ToMutationResultDto(),
                _localizer["PartRequests.Created"]);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return ServiceResult<PartRequestMutationResultDto>.Failure(_localizer["Common.UnexpectedError"]);
        }
    }

    public async Task<ServiceResult<PartRequestMutationResultDto>> UpdateAsync(
        int id,
        UpdatePartRequestRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
            return ServiceResult<PartRequestMutationResultDto>.Failure(_localizer["Common.ValidationFailed"]);

        var entity = await LoadTrackedPartRequestAsync(id, cancellationToken);

        if (entity is null)
            return ServiceResult<PartRequestMutationResultDto>.Failure(_localizer["PartRequests.NotFound"]);

        if (!IsRequestOwner(entity, request.UserId))
            return ServiceResult<PartRequestMutationResultDto>.Failure(_localizer["PartRequests.InvalidOwner"]);

        var validationErrors = ValidateUpdateRequest(request);
        if (validationErrors.Count > 0)
            return ServiceResult<PartRequestMutationResultDto>.Failure(validationErrors);

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            entity.ApplyUpdate(request);
            _unitOfWork.Repository<PartRequest>().Update(entity);

            await ReplacePartRequestImagesAsync(entity, request.Images, cancellationToken);

            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ServiceResult<PartRequestMutationResultDto>.Success(
                entity.ToMutationResultDto(),
                _localizer["PartRequests.Updated"]);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return ServiceResult<PartRequestMutationResultDto>.Failure(_localizer["Common.UnexpectedError"]);
        }
    }

    public async Task<ServiceResult<bool>> DeleteAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.Repository<PartRequest>()
            .GetByIdAsync(id, cancellationToken);

        if (entity is null)
            return ServiceResult<bool>.Failure(_localizer["PartRequests.NotFound"]);

        if (!IsRequestOwner(entity, userId))
            return ServiceResult<bool>.Failure(_localizer["PartRequests.InvalidOwner"]);

        try
        {
            _unitOfWork.Repository<PartRequest>().Remove(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ServiceResult<bool>.Success(true, _localizer["PartRequests.Deleted"]);
        }
        catch
        {
            return ServiceResult<bool>.Failure(_localizer["Common.UnexpectedError"]);
        }
    }

    public async Task<ServiceResult<PartRequestMutationResultDto>> ChangeStatusAsync(
        int id,
        ChangePartRequestStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request is null || request.UserId <= 0 || !Enum.IsDefined(typeof(PartRequestStatus), request.NewStatus))
            return ServiceResult<PartRequestMutationResultDto>.Failure(_localizer["PartRequests.InvalidStatus"]);

        var entity = await _unitOfWork.Repository<PartRequest>()
            .GetByIdAsync(id, cancellationToken);

        if (entity is null)
            return ServiceResult<PartRequestMutationResultDto>.Failure(_localizer["PartRequests.NotFound"]);

        if (!IsRequestOwner(entity, request.UserId))
            return ServiceResult<PartRequestMutationResultDto>.Failure(_localizer["PartRequests.InvalidOwner"]);

        try
        {
            var oldStatus = entity.Status;
            entity.Status = request.NewStatus;
            _unitOfWork.Repository<PartRequest>().Update(entity);

            await _unitOfWork.Repository<PartRequestStatusHistory>().AddAsync(
                CreateStatusHistory(entity.Id, oldStatus, request.NewStatus, request.UserId, request.Reason),
                cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ServiceResult<PartRequestMutationResultDto>.Success(
                entity.ToMutationResultDto(),
                _localizer["PartRequests.StatusChanged"]);
        }
        catch
        {
            return ServiceResult<PartRequestMutationResultDto>.Failure(_localizer["Common.UnexpectedError"]);
        }
    }

    public async Task<ServiceResult<List<PartRequestStatusHistoryDto>>> GetStatusHistoryAsync(
        int partRequestId,
        CancellationToken cancellationToken = default)
    {
        if (!await PartRequestExistsAsync(partRequestId, cancellationToken))
            return ServiceResult<List<PartRequestStatusHistoryDto>>.Failure(_localizer["PartRequests.NotFound"]);

        var history = await _unitOfWork.Repository<PartRequestStatusHistory>()
            .Query()
            .AsNoTracking()
            .Where(item => item.PartRequestId == partRequestId)
            .OrderByDescending(item => item.ChangedAt)
            .ThenByDescending(item => item.Id)
            .ToListAsync(cancellationToken);

        return ServiceResult<List<PartRequestStatusHistoryDto>>.Success(
            history.Select(item => item.ToStatusHistoryDto()).ToList(),
            _localizer["PartRequests.StatusHistoryLoaded"]);
    }

    public async Task<ServiceResult<List<SellerOfferCardDto>>> GetOffersByRequestAsync(
        int partRequestId,
        CancellationToken cancellationToken = default)
    {
        if (!await PartRequestExistsAsync(partRequestId, cancellationToken))
            return ServiceResult<List<SellerOfferCardDto>>.Failure(_localizer["PartRequests.NotFound"]);

        var offers = await _partRequestRepository.GetOffersByRequestAsync(
            partRequestId,
            cancellationToken);

        return ServiceResult<List<SellerOfferCardDto>>.Success(
            offers.Select(offer => offer.ToCardDto()).ToList(),
            _localizer["SellerOffers.Loaded"]);
    }

    public async Task<ServiceResult<SellerOfferDetailDto>> GetOfferDetailAsync(
        int offerId,
        CancellationToken cancellationToken = default)
    {
        var offer = await _partRequestRepository.GetOfferDetailAsync(offerId, cancellationToken);

        if (offer is null)
            return ServiceResult<SellerOfferDetailDto>.Failure(_localizer["SellerOffers.NotFound"]);

        return ServiceResult<SellerOfferDetailDto>.Success(
            offer.ToDetailDto(),
            _localizer["SellerOffers.DetailLoaded"]);
    }

    public async Task<ServiceResult<SellerOfferMutationResultDto>> CreateOfferAsync(
        CreateSellerOfferRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationErrors = ValidateCreateOfferRequest(request);
        if (validationErrors.Count > 0)
            return ServiceResult<SellerOfferMutationResultDto>.Failure(validationErrors);

        var partRequest = await _partRequestRepository.GetDetailByIdAsync(request.PartRequestId, cancellationToken);
        if (partRequest is null)
            return ServiceResult<SellerOfferMutationResultDto>.Failure(_localizer["PartRequests.NotFound"]);

        if (!CanReceiveSellerOffers(partRequest))
            return ServiceResult<SellerOfferMutationResultDto>.Failure(_localizer["PartRequests.InvalidStatus"]);

        if (IsRequestOwner(partRequest, request.UserId))
            return ServiceResult<SellerOfferMutationResultDto>.Failure(_localizer["PartRequests.InvalidOwner"]);

        var sellerValidation = await ValidateSellerOwnerAsync(
            request.SellerProfileId,
            request.UserId,
            cancellationToken);

        if (!sellerValidation.Succeeded)
            return ServiceResult<SellerOfferMutationResultDto>.Failure(sellerValidation.Errors);

        if (await _partRequestRepository.SellerHasOfferForRequestAsync(
            request.SellerProfileId,
            request.PartRequestId,
            cancellationToken))
        {
            return ServiceResult<SellerOfferMutationResultDto>.Failure(_localizer["SellerOffers.AlreadyExists"]);
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var offer = request.ToEntity();
            offer.Title = partRequest.PartName;

            await _unitOfWork.Repository<SellerOffer>().AddAsync(offer, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var images = NormalizeImages(request.Images)
                .Select((image, index) => image.ToImageEntity(offer.Id, index == 0))
                .ToList();

            if (images.Count > 0)
                await _unitOfWork.Repository<SellerOfferImage>().AddRangeAsync(images, cancellationToken);

            if (partRequest.Status == PartRequestStatus.Open)
            {
                var trackedPartRequest = await _unitOfWork.Repository<PartRequest>()
                    .GetByIdAsync(partRequest.Id, cancellationToken);

                if (trackedPartRequest is not null)
                {
                    trackedPartRequest.Status = PartRequestStatus.OfferReceived;
                    _unitOfWork.Repository<PartRequest>().Update(trackedPartRequest);

                    await _unitOfWork.Repository<PartRequestStatusHistory>().AddAsync(
                        CreateStatusHistory(
                            trackedPartRequest.Id,
                            PartRequestStatus.Open,
                            PartRequestStatus.OfferReceived,
                            request.UserId,
                            null),
                        cancellationToken);
                }
            }

            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ServiceResult<SellerOfferMutationResultDto>.Success(
                offer.ToMutationResultDto(),
                _localizer["SellerOffers.Created"]);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return ServiceResult<SellerOfferMutationResultDto>.Failure(_localizer["Common.UnexpectedError"]);
        }
    }

    public async Task<ServiceResult<SellerOfferMutationResultDto>> UpdateOfferAsync(
        int offerId,
        UpdateSellerOfferRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
            return ServiceResult<SellerOfferMutationResultDto>.Failure(_localizer["Common.ValidationFailed"]);

        var offer = await LoadTrackedOfferAsync(offerId, cancellationToken);

        if (offer is null)
            return ServiceResult<SellerOfferMutationResultDto>.Failure(_localizer["SellerOffers.NotFound"]);

        var sellerValidation = await ValidateSellerOwnerAsync(
            offer.SellerProfileId,
            request.UserId,
            cancellationToken);

        if (!sellerValidation.Succeeded)
            return ServiceResult<SellerOfferMutationResultDto>.Failure(sellerValidation.Errors);

        var validationErrors = ValidateUpdateOfferRequest(request);
        if (validationErrors.Count > 0)
            return ServiceResult<SellerOfferMutationResultDto>.Failure(validationErrors);

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            offer.ApplyUpdate(request);
            _unitOfWork.Repository<SellerOffer>().Update(offer);

            await ReplaceSellerOfferImagesAsync(offer, request.Images, cancellationToken);

            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ServiceResult<SellerOfferMutationResultDto>.Success(
                offer.ToMutationResultDto(),
                _localizer["SellerOffers.Updated"]);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return ServiceResult<SellerOfferMutationResultDto>.Failure(_localizer["Common.UnexpectedError"]);
        }
    }

    public async Task<ServiceResult<SellerOfferMutationResultDto>> ChangeOfferStatusAsync(
        int offerId,
        ChangeSellerOfferStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request is null || request.UserId <= 0 || !Enum.IsDefined(typeof(SellerOfferStatus), request.NewStatus))
            return ServiceResult<SellerOfferMutationResultDto>.Failure(_localizer["PartRequests.InvalidStatus"]);

        var offer = await _unitOfWork.Repository<SellerOffer>()
            .GetByIdAsync(offerId, cancellationToken);

        if (offer is null)
            return ServiceResult<SellerOfferMutationResultDto>.Failure(_localizer["SellerOffers.NotFound"]);

        var sellerValidation = await ValidateSellerOwnerAsync(
            offer.SellerProfileId,
            request.UserId,
            cancellationToken);

        if (!sellerValidation.Succeeded)
            return ServiceResult<SellerOfferMutationResultDto>.Failure(sellerValidation.Errors);

        try
        {
            offer.Status = request.NewStatus;
            _unitOfWork.Repository<SellerOffer>().Update(offer);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ServiceResult<SellerOfferMutationResultDto>.Success(
                offer.ToMutationResultDto(),
                _localizer["SellerOffers.StatusChanged"]);
        }
        catch
        {
            return ServiceResult<SellerOfferMutationResultDto>.Failure(_localizer["Common.UnexpectedError"]);
        }
    }

    private async Task<PartRequest?> LoadTrackedPartRequestAsync(
        int id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
            return null;

        return await _unitOfWork.Repository<PartRequest>()
            .Query()
            .Include(request => request.Images)
            .FirstOrDefaultAsync(request => request.Id == id, cancellationToken);
    }

    private async Task<PartRequest?> LoadTrackedPartRequestDetailAsync(
        int id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
            return null;

        return await _unitOfWork.Repository<PartRequest>()
            .Query()
            .Include(request => request.Images)
            .Include(request => request.Offers)
                .ThenInclude(offer => offer.Images)
            .Include(request => request.Offers)
                .ThenInclude(offer => offer.SellerProfile)
                    .ThenInclude(seller => seller.City)
            .Include(request => request.Offers)
                .ThenInclude(offer => offer.Currency)
            .Include(request => request.City)
            .Include(request => request.Brand)
            .Include(request => request.CarModel)
            .Include(request => request.CarGeneration)
            .Include(request => request.BodyCode)
            .Include(request => request.EngineCode)
            .Include(request => request.PartCategory)
            .Include(request => request.PartSubCategory)
            .Include(request => request.Currency)
            .AsSplitQuery()
            .FirstOrDefaultAsync(request => request.Id == id, cancellationToken);
    }

    private async Task<SellerOffer?> LoadTrackedOfferAsync(
        int id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
            return null;

        return await _unitOfWork.Repository<SellerOffer>()
            .Query()
            .Include(offer => offer.Images)
            .FirstOrDefaultAsync(offer => offer.Id == id, cancellationToken);
    }

    private async Task<bool> PartRequestExistsAsync(
        int partRequestId,
        CancellationToken cancellationToken)
    {
        if (partRequestId <= 0)
            return false;

        return await _partRequestRepository.GetQueryable()
            .AnyAsync(request => request.Id == partRequestId, cancellationToken);
    }

    private async Task<ServiceResult<SellerProfile>> ValidateSellerOwnerAsync(
        int sellerProfileId,
        int userId,
        CancellationToken cancellationToken)
    {
        if (sellerProfileId <= 0)
            return ServiceResult<SellerProfile>.Failure(_localizer["SellerOffers.SellerNotFound"]);

        var seller = await _sellerRepository.GetQueryable()
            .FirstOrDefaultAsync(item => item.Id == sellerProfileId, cancellationToken);

        if (seller is null)
            return ServiceResult<SellerProfile>.Failure(_localizer["SellerOffers.SellerNotFound"]);

        if (userId <= 0 || seller.OwnerUserId != userId)
            return ServiceResult<SellerProfile>.Failure(_localizer["SellerOffers.InvalidOwner"]);

        if (!seller.IsActive || seller.Status != ModerationStatus.Approved)
            return ServiceResult<SellerProfile>.Failure(_localizer["SellerOffers.InvalidOwner"]);

        return ServiceResult<SellerProfile>.Success(seller);
    }

    private async Task ReplacePartRequestImagesAsync(
        PartRequest request,
        IEnumerable<PartRequestImageInputDto>? imageInputs,
        CancellationToken cancellationToken)
    {
        if (request.Images.Count > 0)
            _unitOfWork.Repository<PartRequestImage>().RemoveRange(request.Images);

        var images = NormalizeImages(imageInputs)
            .Select((image, index) => image.ToImageEntity(request.Id, index == 0))
            .ToList();

        if (images.Count > 0)
            await _unitOfWork.Repository<PartRequestImage>().AddRangeAsync(images, cancellationToken);
    }

    private async Task ReplaceSellerOfferImagesAsync(
        SellerOffer offer,
        IEnumerable<SellerOfferImageInputDto>? imageInputs,
        CancellationToken cancellationToken)
    {
        if (offer.Images.Count > 0)
            _unitOfWork.Repository<SellerOfferImage>().RemoveRange(offer.Images);

        var images = NormalizeImages(imageInputs)
            .Select((image, index) => image.ToImageEntity(offer.Id, index == 0))
            .ToList();

        if (images.Count > 0)
            await _unitOfWork.Repository<SellerOfferImage>().AddRangeAsync(images, cancellationToken);
    }

    private List<string> ValidateCreateRequest(CreatePartRequestRequest? request)
    {
        if (request is null)
            return new List<string> { _localizer["Common.ValidationFailed"] };

        return ValidatePartRequest(
            request.UserId,
            request.Title,
            request.PartName,
            request.CityId,
            request.ContactName,
            request.PhoneNumber,
            request.WhatsAppNumber,
            request.Email,
            requireOwner: false);
    }

    private List<string> ValidateUpdateRequest(UpdatePartRequestRequest? request)
    {
        if (request is null)
            return new List<string> { _localizer["Common.ValidationFailed"] };

        return ValidatePartRequest(
            request.UserId,
            request.Title,
            request.PartName,
            request.CityId,
            request.ContactName,
            request.PhoneNumber,
            request.WhatsAppNumber,
            request.Email,
            requireOwner: true);
    }

    private List<string> ValidatePartRequest(
        int userId,
        string? title,
        string? partName,
        int cityId,
        string? contactName,
        string? phoneNumber,
        string? whatsAppNumber,
        string? email,
        bool requireOwner)
    {
        var errors = new List<string>();

        if (requireOwner && userId <= 0)
            errors.Add(_localizer["PartRequests.InvalidOwner"]);

        if (string.IsNullOrWhiteSpace(title))
            errors.Add(_localizer["PartRequests.TitleRequired"]);

        if (string.IsNullOrWhiteSpace(partName))
            errors.Add(_localizer["PartRequests.PartNameRequired"]);

        if (cityId <= 0)
            errors.Add(_localizer["PartRequests.CityRequired"]);

        if (string.IsNullOrWhiteSpace(contactName))
            errors.Add(_localizer["PartRequests.ContactRequired"]);

        if (!HasContactInformation(phoneNumber, whatsAppNumber, email))
            errors.Add(_localizer["PartRequests.ContactRequired"]);

        return errors;
    }

    private List<string> ValidateCreateOfferRequest(CreateSellerOfferRequest? request)
    {
        if (request is null)
            return new List<string> { _localizer["Common.ValidationFailed"] };

        var errors = ValidateOfferPrice(request.Price, request.CurrencyId);

        if (request.UserId <= 0)
            errors.Add(_localizer["SellerOffers.InvalidOwner"]);

        if (request.PartRequestId <= 0)
            errors.Add(_localizer["PartRequests.NotFound"]);

        if (request.SellerProfileId <= 0)
            errors.Add(_localizer["SellerOffers.SellerNotFound"]);

        return errors;
    }

    private List<string> ValidateUpdateOfferRequest(UpdateSellerOfferRequest? request)
    {
        if (request is null)
            return new List<string> { _localizer["Common.ValidationFailed"] };

        var errors = ValidateOfferPrice(request.Price, request.CurrencyId);

        if (request.UserId <= 0)
            errors.Add(_localizer["SellerOffers.InvalidOwner"]);

        return errors;
    }

    private List<string> ValidateOfferPrice(decimal? price, int? currencyId)
    {
        var errors = new List<string>();

        if (!price.HasValue ||
            price.Value < 0 ||
            !currencyId.HasValue ||
            currencyId.Value <= 0)
        {
            errors.Add(_localizer["SellerOffers.PriceInvalid"]);
        }

        return errors;
    }

    private static bool HasContactInformation(
        string? phoneNumber,
        string? whatsAppNumber,
        string? email)
    {
        return !string.IsNullOrWhiteSpace(phoneNumber) ||
            !string.IsNullOrWhiteSpace(whatsAppNumber) ||
            !string.IsNullOrWhiteSpace(email);
    }

    private static bool IsRequestOwner(PartRequest request, int userId)
    {
        return userId > 0 && request.UserId == userId;
    }

    private static bool CanReceiveSellerOffers(PartRequest request)
    {
        return request.Status is PartRequestStatus.Open or PartRequestStatus.OfferReceived;
    }

    private static PartRequestStatusHistory CreateStatusHistory(
        int partRequestId,
        PartRequestStatus oldStatus,
        PartRequestStatus newStatus,
        int? changedByUserId,
        string? reason)
    {
        return new PartRequestStatusHistory
        {
            PartRequestId = partRequestId,
            OldStatus = oldStatus,
            NewStatus = newStatus,
            ChangedByUserId = changedByUserId,
            Reason = reason?.Trim(),
            ChangedAt = DateTime.UtcNow
        };
    }

    private static List<PartRequestImageInputDto> NormalizeImages(
        IEnumerable<PartRequestImageInputDto>? images)
    {
        return images?
            .Where(image => image is not null && !string.IsNullOrWhiteSpace(image.ImageUrl))
            .OrderBy(image => image.DisplayOrder)
            .ToList() ?? new List<PartRequestImageInputDto>();
    }

    private static List<SellerOfferImageInputDto> NormalizeImages(
        IEnumerable<SellerOfferImageInputDto>? images)
    {
        return images?
            .Where(image => image is not null && !string.IsNullOrWhiteSpace(image.ImageUrl))
            .OrderBy(image => image.DisplayOrder)
            .ToList() ?? new List<SellerOfferImageInputDto>();
    }

    private static int NormalizeTake(int take)
    {
        if (take < 1)
            return 20;

        return take > 50 ? 50 : take;
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
