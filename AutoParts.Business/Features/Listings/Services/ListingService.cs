using AutoParts.Business.Common;
using AutoParts.Business.Common.Localization;
using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Listings.Dtos;
using AutoParts.Business.Features.Listings.Interfaces;
using AutoParts.Business.Features.Listings.Mappings;
using AutoParts.Core.Entities.Identity;
using AutoParts.Core.Entities.Listings;
using AutoParts.Core.Entities.Promotions;
using AutoParts.Core.Entities.Sellers;
using AutoParts.Core.Enums;
using AutoParts.Data.Repositories.Interfaces;
using AutoParts.Data.UnitOfWork.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Business.Features.Listings.Services;

public class ListingService : IListingService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IListingRepository _listingRepository;
    private readonly ISellerRepository _sellerRepository;
    private readonly IAdminRepository _adminRepository;
    private readonly ListingSlugService _slugService;
    private readonly IBusinessLocalizer _localizer;

    public ListingService(
        IUnitOfWork unitOfWork,
        IListingRepository listingRepository,
        ISellerRepository sellerRepository,
        IAdminRepository adminRepository,
        ListingSlugService slugService,
        IBusinessLocalizer localizer)
    {
        _unitOfWork = unitOfWork;
        _listingRepository = listingRepository;
        _sellerRepository = sellerRepository;
        _adminRepository = adminRepository;
        _slugService = slugService;
        _localizer = localizer;
    }

    public async Task<ServiceResult<ListingStatusChangeResultDto>> ChangeStatusAsync(
        int listingId,
        ChangeListingStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        if (listingId <= 0 || request is null || request.UserId <= 0)
            return ServiceResult<ListingStatusChangeResultDto>.Failure(_localizer["Listings.InvalidStatus"]);

        if (!Enum.IsDefined(typeof(ListingStatus), request.NewStatus))
            return ServiceResult<ListingStatusChangeResultDto>.Failure(_localizer["Listings.InvalidStatus"]);

        var listing = await _listingRepository.GetDetailByIdAsync(listingId, cancellationToken);

        if (listing is null)
            return ServiceResult<ListingStatusChangeResultDto>.Failure(_localizer["Listings.NotFound"]);

        if (!IsOwner(listing, request.UserId))
            return ServiceResult<ListingStatusChangeResultDto>.Failure(_localizer["Listings.InvalidOwner"]);

        if (!IsAllowedStatusTransition(listing.Status, request.NewStatus))
            return ServiceResult<ListingStatusChangeResultDto>.Failure(_localizer["Listings.InvalidStatus"]);

        if (RequiresStatusReason(request.NewStatus) && string.IsNullOrWhiteSpace(request.Reason))
            return ServiceResult<ListingStatusChangeResultDto>.Failure(_localizer["Listings.StatusReasonRequired"]);

        try
        {
            var oldStatus = listing.Status;
            var changedAt = DateTime.UtcNow;

            listing.Status = request.NewStatus;
            _unitOfWork.Repository<Listing>().Update(listing);

            await _unitOfWork.Repository<ListingStatusHistory>().AddAsync(new ListingStatusHistory
            {
                ListingId = listing.Id,
                OldStatus = oldStatus,
                NewStatus = request.NewStatus,
                Reason = request.Reason?.Trim(),
                ChangedByUserId = request.UserId,
                ChangedAt = changedAt
            }, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ServiceResult<ListingStatusChangeResultDto>.Success(
                listing.ToStatusChangeResultDto(changedAt),
                _localizer["Listings.StatusChanged"]);
        }
        catch
        {
            return ServiceResult<ListingStatusChangeResultDto>.Failure(_localizer["Listings.StatusChangeFailed"]);
        }
    }

    public async Task<ServiceResult<List<ListingStatusHistoryDto>>> GetStatusHistoryAsync(
        int listingId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (listingId <= 0 || userId <= 0)
            return ServiceResult<List<ListingStatusHistoryDto>>.Failure(_localizer["Listings.NotFound"]);

        var listingExists = await _unitOfWork.Repository<Listing>()
            .Query()
            .AsNoTracking()
            .AnyAsync(
                listing => listing.Id == listingId && listing.OwnerUserId == userId,
                cancellationToken);

        if (!listingExists)
            return ServiceResult<List<ListingStatusHistoryDto>>.Failure(_localizer["Listings.NotFound"]);

        var history = await _unitOfWork.Repository<ListingStatusHistory>()
            .Query()
            .AsNoTracking()
            .Where(item => item.ListingId == listingId)
            .OrderByDescending(item => item.ChangedAt)
            .ThenByDescending(item => item.Id)
            .ToListAsync(cancellationToken);

        return ServiceResult<List<ListingStatusHistoryDto>>.Success(
            history.Select(item => item.ToStatusHistoryDto()).ToList(),
            _localizer["Listings.StatusHistoryLoaded"]);
    }

    public async Task<ServiceResult<ListingStatusChangeResultDto>> ResubmitAsync(
        int listingId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (listingId <= 0 || userId <= 0)
            return ServiceResult<ListingStatusChangeResultDto>.Failure(_localizer["Listings.NotFound"]);

        var listing = await _listingRepository.GetDetailByIdAsync(listingId, cancellationToken);

        if (listing is null)
            return ServiceResult<ListingStatusChangeResultDto>.Failure(_localizer["Listings.NotFound"]);

        if (!IsOwner(listing, userId))
            return ServiceResult<ListingStatusChangeResultDto>.Failure(_localizer["Listings.InvalidOwner"]);

        if (!CanResubmit(listing.Status))
            return ServiceResult<ListingStatusChangeResultDto>.Failure(_localizer["Listings.InvalidStatus"]);

        try
        {
            var oldStatus = listing.Status;
            var changedAt = DateTime.UtcNow;

            MarkListingResubmitted(listing, userId, changedAt);

            await _unitOfWork.Repository<ListingStatusHistory>().AddAsync(
                CreateStatusHistory(
                    listing.Id,
                    oldStatus,
                    ListingStatus.PendingApproval,
                    userId,
                    "Owner resubmitted listing",
                    changedAt),
                cancellationToken);

            _unitOfWork.Repository<Listing>().Update(listing);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ServiceResult<ListingStatusChangeResultDto>.Success(
                listing.ToStatusChangeResultDto(changedAt),
                _localizer["Listings.StatusChanged"]);
        }
        catch
        {
            return ServiceResult<ListingStatusChangeResultDto>.Failure(_localizer["Listings.StatusChangeFailed"]);
        }
    }

    public async Task<ServiceResult<FavoriteStatusDto>> AddFavoriteAsync(
        int listingId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (listingId <= 0 || userId <= 0)
            return ServiceResult<FavoriteStatusDto>.Failure(_localizer["Listings.NotFound"]);

        var listing = await _listingRepository.GetDetailByIdAsync(listingId, cancellationToken);
        if (listing is null)
            return ServiceResult<FavoriteStatusDto>.Failure(_localizer["Listings.NotFound"]);

        var alreadyExists = await _unitOfWork.Repository<ListingFavorite>()
            .Query()
            .AsNoTracking()
            .AnyAsync(
                favorite => favorite.ListingId == listingId && favorite.UserId == userId,
                cancellationToken);

        if (alreadyExists)
        {
            return ServiceResult<FavoriteStatusDto>.Success(
                CreateFavoriteStatus(listingId, userId, isFavorite: true),
                _localizer["Listings.AlreadyFavorited"]);
        }

        await _unitOfWork.Repository<ListingFavorite>().AddAsync(new ListingFavorite
        {
            ListingId = listingId,
            UserId = userId
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<FavoriteStatusDto>.Success(
            CreateFavoriteStatus(listingId, userId, isFavorite: true),
            _localizer["Listings.FavoriteAdded"]);
    }

    public async Task<ServiceResult<bool>> RemoveFavoriteAsync(
        int listingId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (listingId <= 0 || userId <= 0)
            return ServiceResult<bool>.Failure(_localizer["Listings.FavoriteNotFound"]);

        var favorite = await _unitOfWork.Repository<ListingFavorite>()
            .Query()
            .FirstOrDefaultAsync(
                favorite => favorite.ListingId == listingId && favorite.UserId == userId,
                cancellationToken);

        if (favorite is null)
            return ServiceResult<bool>.Failure(_localizer["Listings.FavoriteNotFound"]);

        _unitOfWork.Repository<ListingFavorite>().Remove(favorite);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<bool>.Success(true, _localizer["Listings.FavoriteRemoved"]);
    }

    public async Task<ServiceResult<FavoriteStatusDto>> IsFavoriteAsync(
        int listingId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (listingId <= 0 || userId <= 0)
        {
            return ServiceResult<FavoriteStatusDto>.Success(
                CreateFavoriteStatus(listingId, userId, isFavorite: false),
                _localizer["Listings.FavoriteStatusLoaded"]);
        }

        var isFavorite = await _unitOfWork.Repository<ListingFavorite>()
            .Query()
            .AsNoTracking()
            .AnyAsync(
                favorite => favorite.ListingId == listingId && favorite.UserId == userId,
                cancellationToken);

        return ServiceResult<FavoriteStatusDto>.Success(
            CreateFavoriteStatus(listingId, userId, isFavorite),
            _localizer["Listings.FavoriteStatusLoaded"]);
    }

    public async Task<ServiceResult<List<ListingCardDto>>> GetUserFavoritesAsync(
        int userId,
        int take = 20,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
        {
            return ServiceResult<List<ListingCardDto>>.Success(
                new List<ListingCardDto>(),
                _localizer["Listings.UserFavoritesLoaded"]);
        }

        take = NormalizeFavoritesTake(take);

        var favorites = await _unitOfWork.Repository<ListingFavorite>()
            .Query()
            .AsNoTracking()
            .Where(favorite => favorite.UserId == userId)
            .OrderByDescending(favorite => favorite.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);

        var listingIds = favorites
            .Select(favorite => favorite.ListingId)
            .Distinct()
            .ToList();

        if (listingIds.Count == 0)
        {
            return ServiceResult<List<ListingCardDto>>.Success(
                new List<ListingCardDto>(),
                _localizer["Listings.UserFavoritesLoaded"]);
        }

        var listingsById = await _listingRepository.GetQueryable()
            .Where(listing => listingIds.Contains(listing.Id))
            .ToDictionaryAsync(listing => listing.Id, cancellationToken);

        var listings = listingIds
            .Where(listingsById.ContainsKey)
            .Select(listingId => listingsById[listingId])
            .ToList();

        var cards = listings.Select(listing => listing.ToCardDto()).ToList();
        await EnrichSellerSummariesAsync(cards, listings, cancellationToken);
        await EnrichPromotionSummariesAsync(cards, listings, includePending: false, cancellationToken);

        return ServiceResult<List<ListingCardDto>>.Success(
            cards,
            _localizer["Listings.UserFavoritesLoaded"]);
    }

    public async Task<ServiceResult<List<ListingCardDto>>> GetUserListingsAsync(
        int userId,
        int take = 20,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
        {
            return ServiceResult<List<ListingCardDto>>.Success(
                new List<ListingCardDto>(),
                _localizer["Listings.UserListingsLoaded"]);
        }

        take = NormalizeUserListingsTake(take);

        var listings = await _listingRepository.GetQueryable()
            .Where(listing => listing.OwnerUserId == userId)
            .OrderByDescending(listing => listing.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);

        var cards = listings.Select(listing => listing.ToCardDto()).ToList();
        await EnrichSellerSummariesAsync(cards, listings, cancellationToken);
        await EnrichPromotionSummariesAsync(cards, listings, includePending: true, cancellationToken);

        return ServiceResult<List<ListingCardDto>>.Success(
            cards,
            _localizer["Listings.UserListingsLoaded"]);
    }

    public async Task<ServiceResult<ListingDetailDto>> GetUserListingDetailAsync(
        int listingId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (listingId <= 0 || userId <= 0)
            return ServiceResult<ListingDetailDto>.Failure(_localizer["Listings.NotFound"]);

        var listing = await _listingRepository.GetDetailByIdAsync(listingId, cancellationToken);

        if (listing is null)
            return ServiceResult<ListingDetailDto>.Failure(_localizer["Listings.NotFound"]);

        if (!IsOwner(listing, userId))
            return ServiceResult<ListingDetailDto>.Failure(_localizer["Listings.InvalidOwner"]);

        var detail = listing.ToDetailDto();
        await EnrichSellerSummaryAsync(detail, listing.SellerProfileId, cancellationToken);
        await EnrichPromotionSummaryAsync(detail, listing.Id, includePending: true, cancellationToken);

        return ServiceResult<ListingDetailDto>.Success(
            detail,
            _localizer["Listings.DetailLoaded"]);
    }

    public async Task<ServiceResult<bool>> TrackViewAsync(
        TrackListingViewRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request is null || request.ListingId <= 0)
            return ServiceResult<bool>.Failure(_localizer["Listings.NotFound"]);

        var listing = await _unitOfWork.Repository<Listing>()
            .GetByIdAsync(request.ListingId, cancellationToken);

        if (listing is null)
            return ServiceResult<bool>.Failure(_localizer["Listings.NotFound"]);

        await _unitOfWork.Repository<ListingView>().AddAsync(new ListingView
        {
            ListingId = request.ListingId,
            UserId = request.UserId,
            IpAddress = request.IpAddress,
            UserAgent = request.UserAgent,
            ViewedAt = DateTime.UtcNow
        }, cancellationToken);

        listing.ViewCount++;
        _unitOfWork.Repository<Listing>().Update(listing);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<bool>.Success(true, _localizer["Listings.ViewTracked"]);
    }

    public async Task<ServiceResult<ListingMutationResultDto>> CreateAsync(
        CreateListingRequest request,
        CancellationToken cancellationToken = default)
    {
        return await CreateInternalAsync(request, isGuestListing: false, cancellationToken);
    }

    public async Task<ServiceResult<ListingMutationResultDto>> CreateGuestAsync(
        CreateListingRequest request,
        CancellationToken cancellationToken = default)
    {
        return await CreateInternalAsync(request, isGuestListing: true, cancellationToken);
    }

    private async Task<ServiceResult<ListingMutationResultDto>> CreateInternalAsync(
        CreateListingRequest request,
        bool isGuestListing,
        CancellationToken cancellationToken = default)
    {
        if (isGuestListing)
        {
            request.UserId = 0;
            request.SellerProfileId = null;
        }

        var validationErrors = await ValidateCreateRequestAsync(request, isGuestListing, cancellationToken);
        if (validationErrors.Count > 0)
            return ServiceResult<ListingMutationResultDto>.Failure(validationErrors);

        if (request.SellerProfileId.HasValue &&
            !await SellerExistsAsync(request.SellerProfileId.Value, cancellationToken))
        {
            return ServiceResult<ListingMutationResultDto>.Failure(_localizer["Listings.SellerNotFound"]);
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var slug = await _slugService.GenerateUniqueSlugAsync(
                string.IsNullOrWhiteSpace(request.Slug) ? request.Title : request.Slug,
                cancellationToken: cancellationToken);

            var listing = request.ToEntity(slug, isGuestListing);
            await ReplaceFitmentsAsync(listing, request.Fitments, cancellationToken);

            await _unitOfWork.Repository<Listing>().AddAsync(listing, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _unitOfWork.Repository<ListingContact>().AddAsync(
                request.Contact.ToContactEntity(listing.Id),
                cancellationToken);

            var images = NormalizeImages(request.Images)
                .Select(image => image.ToImageEntity(listing.Id))
                .ToList();

            if (images.Count > 0)
                await _unitOfWork.Repository<ListingImage>().AddRangeAsync(images, cancellationToken);

            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ServiceResult<ListingMutationResultDto>.Success(
                listing.ToMutationResultDto(),
                _localizer["Listings.Created"]);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return ServiceResult<ListingMutationResultDto>.Failure(_localizer["Listings.CreateFailed"]);
        }
    }

    public async Task<ServiceResult<ListingMutationResultDto>> UpdateAsync(
        int id,
        UpdateListingRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
            return ServiceResult<ListingMutationResultDto>.Failure(_localizer["Common.ValidationFailed"]);

        var listing = await _listingRepository.GetDetailByIdAsync(id, cancellationToken);

        if (listing is null)
            return ServiceResult<ListingMutationResultDto>.Failure(_localizer["Listings.NotFound"]);

        if (!IsOwner(listing, request.UserId))
            return ServiceResult<ListingMutationResultDto>.Failure(_localizer["Listings.InvalidOwner"]);

        var validationErrors = await ValidateUpdateRequestAsync(request, cancellationToken);
        if (validationErrors.Count > 0)
            return ServiceResult<ListingMutationResultDto>.Failure(validationErrors);

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var slug = await _slugService.GenerateUniqueSlugAsync(
                string.IsNullOrWhiteSpace(request.Slug) ? request.Title : request.Slug,
                id,
                cancellationToken);

            listing.ApplyUpdate(request, slug);
            await ReplaceFitmentsAsync(listing, request.Fitments, cancellationToken);
            var oldStatus = listing.Status;
            var changedAt = DateTime.UtcNow;
            var shouldResubmit = CanResubmit(listing.Status);

            if (shouldResubmit)
                MarkListingResubmitted(listing, request.UserId, changedAt);

            _unitOfWork.Repository<Listing>().Update(listing);

            if (listing.Contact is null)
            {
                await _unitOfWork.Repository<ListingContact>().AddAsync(
                    request.Contact.ToContactEntity(listing.Id),
                    cancellationToken);
            }
            else
            {
                ApplyContactUpdate(listing.Contact, request.Contact);
                _unitOfWork.Repository<ListingContact>().Update(listing.Contact);
            }

            if (listing.Images.Count > 0)
                _unitOfWork.Repository<ListingImage>().RemoveRange(listing.Images);

            var images = NormalizeImages(request.Images)
                .Select(image => image.ToImageEntity(listing.Id))
                .ToList();

            if (images.Count > 0)
                await _unitOfWork.Repository<ListingImage>().AddRangeAsync(images, cancellationToken);

            if (shouldResubmit)
            {
                await _unitOfWork.Repository<ListingStatusHistory>().AddAsync(
                    CreateStatusHistory(
                        listing.Id,
                        oldStatus,
                        ListingStatus.PendingApproval,
                        request.UserId,
                        "Owner edited and resubmitted listing",
                        changedAt),
                    cancellationToken);
            }

            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ServiceResult<ListingMutationResultDto>.Success(
                listing.ToMutationResultDto(),
                _localizer["Listings.Updated"]);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return ServiceResult<ListingMutationResultDto>.Failure(_localizer["Listings.UpdateFailed"]);
        }
    }

    private async Task ReplaceFitmentsAsync(
        Listing listing,
        IEnumerable<ListingFitmentInputDto>? requestedFitments,
        CancellationToken cancellationToken)
    {
        var hasCompatibilityData = listing.BrandId.HasValue ||
            listing.CarModelId.HasValue ||
            listing.CarGenerationId.HasValue ||
            listing.BodyCodeId.HasValue ||
            listing.EngineCodeId.HasValue ||
            listing.YearFrom.HasValue ||
            listing.YearTo.HasValue;
        var primaryFitment = listing.Fitments
            .OrderByDescending(fitment => fitment.IsPrimary)
            .ThenBy(fitment => fitment.Id)
            .FirstOrDefault();

        if (primaryFitment is null && !hasCompatibilityData)
        {
            await ReplaceAdditionalFitmentsAsync(listing, requestedFitments, null, cancellationToken);
            return;
        }

        if (primaryFitment is null)
        {
            primaryFitment = new ListingFitment
            {
                ListingId = listing.Id,
                IsPrimary = true
            };
            listing.Fitments.Add(primaryFitment);
        }

        primaryFitment.BrandId = listing.BrandId;
        primaryFitment.CarModelId = listing.CarModelId;
        primaryFitment.CarGenerationId = listing.CarGenerationId;
        primaryFitment.BodyCodeId = listing.BodyCodeId;
        primaryFitment.EngineCodeId = listing.EngineCodeId;
        primaryFitment.YearFrom = listing.YearFrom;
        primaryFitment.YearTo = listing.YearTo;
        primaryFitment.IsPrimary = true;

        await ReplaceAdditionalFitmentsAsync(listing, requestedFitments, primaryFitment, cancellationToken);

        // Detail reads are no-tracking and load both legacy and fitment vehicle navigations.
        // Keep only fitment foreign keys on update so EF does not attach duplicate catalog instances.
        foreach (var fitment in listing.Fitments)
        {
            fitment.Brand = null;
            fitment.CarModel = null;
            fitment.CarGeneration = null;
            fitment.BodyCode = null;
            fitment.EngineCode = null;
        }
    }

    private async Task ReplaceAdditionalFitmentsAsync(
        Listing listing,
        IEnumerable<ListingFitmentInputDto>? requestedFitments,
        ListingFitment? primaryFitment,
        CancellationToken cancellationToken)
    {
        var existingExtras = listing.Fitments
            .Where(fitment => fitment != primaryFitment)
            .ToList();

        foreach (var fitment in existingExtras)
        {
            fitment.Brand = null;
            fitment.CarModel = null;
            fitment.CarGeneration = null;
            fitment.BodyCode = null;
            fitment.EngineCode = null;
            listing.Fitments.Remove(fitment);
        }

        if (listing.Id > 0)
        {
            var trackedExtras = await _unitOfWork.Repository<ListingFitment>()
                .Query()
                .Where(fitment => fitment.ListingId == listing.Id && !fitment.IsPrimary)
                .ToListAsync(cancellationToken);

            if (trackedExtras.Count > 0)
                _unitOfWork.Repository<ListingFitment>().RemoveRange(trackedExtras);
        }

        var primaryKey = primaryFitment is null ? null : ToFitmentKey(primaryFitment);
        var uniqueFitments = (requestedFitments ?? Enumerable.Empty<ListingFitmentInputDto>())
            .Where(HasFitmentData)
            .GroupBy(ToFitmentKey)
            .Select(group => group.First())
            .Where(fitment => primaryKey is null || ToFitmentKey(fitment) != primaryKey)
            .Select(fitment => new ListingFitment
            {
                ListingId = listing.Id,
                BrandId = fitment.BrandId,
                CarModelId = fitment.CarModelId,
                CarGenerationId = fitment.CarGenerationId,
                BodyCodeId = fitment.BodyCodeId,
                EngineCodeId = fitment.EngineCodeId,
                YearFrom = fitment.YearFrom,
                YearTo = fitment.YearTo,
                IsPrimary = false
            });

        foreach (var fitment in uniqueFitments)
            listing.Fitments.Add(fitment);
    }

    private static bool HasFitmentData(ListingFitmentInputDto fitment)
    {
        return fitment.BrandId.HasValue || fitment.CarModelId.HasValue ||
            fitment.CarGenerationId.HasValue || fitment.BodyCodeId.HasValue ||
            fitment.EngineCodeId.HasValue || fitment.YearFrom.HasValue || fitment.YearTo.HasValue;
    }

    private static string ToFitmentKey(ListingFitmentInputDto fitment) =>
        $"{fitment.BrandId}|{fitment.CarModelId}|{fitment.CarGenerationId}|{fitment.BodyCodeId}|{fitment.EngineCodeId}|{fitment.YearFrom}|{fitment.YearTo}";

    private static string ToFitmentKey(ListingFitment fitment) =>
        $"{fitment.BrandId}|{fitment.CarModelId}|{fitment.CarGenerationId}|{fitment.BodyCodeId}|{fitment.EngineCodeId}|{fitment.YearFrom}|{fitment.YearTo}";

    public async Task<ServiceResult<bool>> DeleteAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var listing = await _listingRepository.GetDetailByIdAsync(id, cancellationToken);

        if (listing is null)
            return ServiceResult<bool>.Failure(_localizer["Listings.NotFound"]);

        if (!IsOwner(listing, userId))
            return ServiceResult<bool>.Failure(_localizer["Listings.InvalidOwner"]);

        try
        {
            _unitOfWork.Repository<Listing>().Remove(listing);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ServiceResult<bool>.Success(true, _localizer["Listings.Deleted"]);
        }
        catch
        {
            return ServiceResult<bool>.Failure(_localizer["Listings.DeleteFailed"]);
        }
    }

    public async Task<ServiceResult<ListingSearchResponse>> SearchAsync(
        ListingSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        request ??= new ListingSearchRequest();

        if (request.MinPrice.HasValue &&
            request.MaxPrice.HasValue &&
            request.MinPrice.Value > request.MaxPrice.Value)
        {
            return ServiceResult<ListingSearchResponse>.Failure(_localizer["Listings.InvalidSearch"]);
        }

        NormalizeSearchRequest(request);

        var searchResult = await _listingRepository.SearchAsync(
            CreatePublicSearchQuery(request),
            cancellationToken);

        var response = searchResult.ToSearchResponse();
        await EnrichSellerSummariesAsync(response.Items, searchResult.Items, cancellationToken);
        await EnrichIndividualSellerSummariesAsync(response.Items, searchResult.Items, cancellationToken);
        await EnrichPromotionSummariesAsync(response.Items, searchResult.Items, includePending: false, cancellationToken);

        return ServiceResult<ListingSearchResponse>.Success(
            response,
            _localizer["Listings.SearchCompleted"]);
    }

    public async Task<ServiceResult<List<ListingCardDto>>> GetLatestAsync(
        int take = 12,
        CancellationToken cancellationToken = default)
    {
        var listings = await _listingRepository.GetLatestActiveListingsAsync(
            NormalizeTake(take),
            cancellationToken);

        var cards = listings.Select(listing => listing.ToCardDto()).ToList();
        await EnrichSellerSummariesAsync(cards, listings, cancellationToken);
        await EnrichIndividualSellerSummariesAsync(cards, listings, cancellationToken);
        await EnrichPromotionSummariesAsync(cards, listings, includePending: false, cancellationToken);

        return ServiceResult<List<ListingCardDto>>.Success(
            cards,
            _localizer["Listings.LatestLoaded"]);
    }

    public async Task<ServiceResult<List<ListingCardDto>>> GetFeaturedAsync(
        int take = 12,
        CancellationToken cancellationToken = default)
    {
        var normalizedTake = NormalizeTake(take);
        var listings = await _listingRepository.GetFeaturedListingsAsync(
            64,
            cancellationToken);

        var cards = listings.Select(listing => listing.ToCardDto()).ToList();
        await EnrichSellerSummariesAsync(cards, listings, cancellationToken);
        await EnrichIndividualSellerSummariesAsync(cards, listings, cancellationToken);
        await EnrichPromotionSummariesAsync(cards, listings, includePending: false, cancellationToken);
        cards = RotatePromoted(cards, normalizedTake);

        return ServiceResult<List<ListingCardDto>>.Success(
            cards,
            _localizer["Listings.FeaturedLoaded"]);
    }

    public async Task<ServiceResult<List<ListingCardDto>>> GetVipAsync(
        int take = 12,
        CancellationToken cancellationToken = default)
    {
        var normalizedTake = NormalizeTake(take);
        var listings = await _listingRepository.GetVipListingsAsync(
            64,
            cancellationToken);

        var cards = listings.Select(listing => listing.ToCardDto()).ToList();
        await EnrichSellerSummariesAsync(cards, listings, cancellationToken);
        await EnrichIndividualSellerSummariesAsync(cards, listings, cancellationToken);
        await EnrichPromotionSummariesAsync(cards, listings, includePending: false, cancellationToken);
        cards = RotatePromoted(cards, normalizedTake);

        return ServiceResult<List<ListingCardDto>>.Success(
            cards,
            _localizer["Listings.VipLoaded"]);
    }

    public async Task<ServiceResult<List<ListingCardDto>>> GetPremiumAsync(int take = 8, CancellationToken cancellationToken = default)
    {
        var normalizedTake = NormalizeTake(take);
        var listings = await _listingRepository.GetPremiumListingsAsync(64, cancellationToken);
        var cards = listings.Select(x => x.ToCardDto()).ToList();
        await EnrichSellerSummariesAsync(cards, listings, cancellationToken);
        await EnrichIndividualSellerSummariesAsync(cards, listings, cancellationToken);
        await EnrichPromotionSummariesAsync(cards, listings, false, cancellationToken);
        return ServiceResult<List<ListingCardDto>>.Success(RotatePromoted(cards, normalizedTake));
    }

    public async Task<ServiceResult<PromotedListingBlocksDto>> GetPromotedBlocksAsync(int take = 8, CancellationToken cancellationToken = default)
    {
        var premium = await GetPremiumAsync(take, cancellationToken);
        var vip = await GetVipAsync(take, cancellationToken);
        var featured = await GetFeaturedAsync(take, cancellationToken);
        return ServiceResult<PromotedListingBlocksDto>.Success(new PromotedListingBlocksDto
        {
            PremiumListings = premium.Data ?? [], VipListings = vip.Data ?? [], FeaturedListings = featured.Data ?? [],
            RotationBucket = DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 1800
        });
    }

    private static List<ListingCardDto> RotatePromoted(IEnumerable<ListingCardDto> cards, int take)
    {
        var bucket = DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 1800;
        return cards.DistinctBy(x => x.Id).OrderBy(x => unchecked((uint)(x.Id * 1103515245L + bucket * 2654435761L))).Take(take).ToList();
    }

    public async Task<ServiceResult<List<ListingCardDto>>> GetRelatedAsync(
        int listingId,
        int take = 6,
        CancellationToken cancellationToken = default)
    {
        if (listingId <= 0)
            return ServiceResult<List<ListingCardDto>>.Failure(_localizer["Listings.NotFound"]);

        var listing = await _listingRepository.GetDetailByIdAsync(listingId, cancellationToken);
        if (listing is null || !IsPublicListing(listing))
            return ServiceResult<List<ListingCardDto>>.Failure(_localizer["Listings.NotFound"]);

        take = NormalizeRelatedTake(take);
        var utcNow = DateTime.UtcNow;
        var activePromotions = _unitOfWork.Repository<ListingPromotion>().Query();

        var related = await _listingRepository.GetQueryable()
            .Include(item => item.Contact)
            .Where(item => item.Id != listing.Id &&
                item.Status == ListingStatus.Approved &&
                (!item.ExpiresAt.HasValue || item.ExpiresAt > utcNow))
            .Where(item =>
                (listing.PartSubCategoryId.HasValue && item.PartSubCategoryId == listing.PartSubCategoryId) ||
                (listing.PartCategoryId.HasValue && item.PartCategoryId == listing.PartCategoryId) ||
                (listing.BrandId.HasValue && item.BrandId == listing.BrandId) ||
                (listing.CarModelId.HasValue && item.CarModelId == listing.CarModelId) ||
                (listing.CityId.HasValue && item.CityId == listing.CityId))
            .OrderByDescending(item => listing.PartSubCategoryId.HasValue && item.PartSubCategoryId == listing.PartSubCategoryId)
            .ThenByDescending(item => listing.PartCategoryId.HasValue && item.PartCategoryId == listing.PartCategoryId)
            .ThenByDescending(item => listing.BrandId.HasValue && item.BrandId == listing.BrandId)
            .ThenByDescending(item => listing.CarModelId.HasValue && item.CarModelId == listing.CarModelId)
            .ThenByDescending(item =>
                activePromotions.Any(promotion =>
                    promotion.ListingId == item.Id &&
                    promotion.IsActive &&
                    promotion.PromotionStatus == "Active" &&
                    promotion.StartsAt <= utcNow &&
                    promotion.EndsAt > utcNow &&
                    (promotion.PromotionPackage.MakesVip ||
                        promotion.PromotionPackage.MakesFeatured ||
                        promotion.PromotionPackage.HighlightsListing ||
                        promotion.PromotionPackage.MovesToTop)))
            .ThenByDescending(item => item.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);

        var cards = related.Select(item => item.ToCardDto()).ToList();
        await EnrichSellerSummariesAsync(cards, related, cancellationToken);
        await EnrichIndividualSellerSummariesAsync(cards, related, cancellationToken);
        await EnrichPromotionSummariesAsync(cards, related, includePending: false, cancellationToken);

        return ServiceResult<List<ListingCardDto>>.Success(cards, _localizer["Listings.SearchCompleted"]);
    }

    public async Task<ServiceResult<List<ListingCardDto>>> GetSameSellerAsync(
        int listingId,
        int take = 6,
        CancellationToken cancellationToken = default)
    {
        if (listingId <= 0)
            return ServiceResult<List<ListingCardDto>>.Failure(_localizer["Listings.NotFound"]);

        var listing = await _listingRepository.GetDetailByIdAsync(listingId, cancellationToken);
        if (listing is null || !IsPublicListing(listing))
            return ServiceResult<List<ListingCardDto>>.Failure(_localizer["Listings.NotFound"]);

        take = NormalizeRelatedTake(take);
        var utcNow = DateTime.UtcNow;
        var activePromotions = _unitOfWork.Repository<ListingPromotion>().Query();
        var query = _listingRepository.GetQueryable()
            .Include(item => item.Contact)
            .Where(item => item.Id != listing.Id &&
                item.Status == ListingStatus.Approved &&
                (!item.ExpiresAt.HasValue || item.ExpiresAt > utcNow));

        if (listing.SellerProfileId.HasValue)
        {
            var sellerProfileId = listing.SellerProfileId.Value;
            query = query.Where(item => item.SellerProfileId == sellerProfileId);
        }
        else if (!listing.IsGuestListing && listing.OwnerUserId.HasValue)
        {
            var ownerUserId = listing.OwnerUserId.Value;
            query = query.Where(item =>
                item.OwnerUserId == ownerUserId &&
                !item.SellerProfileId.HasValue &&
                !item.IsGuestListing);
        }
        else
        {
            return ServiceResult<List<ListingCardDto>>.Success(new List<ListingCardDto>(), _localizer["Listings.SearchCompleted"]);
        }

        var sameSeller = await query
            .OrderByDescending(item =>
                activePromotions.Any(promotion =>
                    promotion.ListingId == item.Id &&
                    promotion.IsActive &&
                    promotion.PromotionStatus == "Active" &&
                    promotion.StartsAt <= utcNow &&
                    promotion.EndsAt > utcNow &&
                    (promotion.PromotionPackage.MakesVip ||
                        promotion.PromotionPackage.MakesFeatured ||
                        promotion.PromotionPackage.HighlightsListing ||
                        promotion.PromotionPackage.MovesToTop)))
            .ThenByDescending(item => item.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);

        var cards = sameSeller.Select(item => item.ToCardDto()).ToList();
        await EnrichSellerSummariesAsync(cards, sameSeller, cancellationToken);
        await EnrichIndividualSellerSummariesAsync(cards, sameSeller, cancellationToken);
        await EnrichPromotionSummariesAsync(cards, sameSeller, includePending: false, cancellationToken);

        return ServiceResult<List<ListingCardDto>>.Success(cards, _localizer["Listings.SearchCompleted"]);
    }

    public async Task<ServiceResult<ListingDetailDto>> GetDetailAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var listing = await _listingRepository.GetDetailByIdAsync(id, cancellationToken);

        if (listing is null || !IsPublicListing(listing))
            return ServiceResult<ListingDetailDto>.Failure(_localizer["Listings.NotFound"]);

        var detail = listing.ToDetailDto();
        ApplyPublicContactMetadata(detail, listing, null);
        SanitizePublicDetail(detail);
        await EnrichSellerSummaryAsync(detail, listing.SellerProfileId, cancellationToken);
        await EnrichIndividualSellerDetailAsync(detail, listing, cancellationToken);
        await EnrichPromotionSummaryAsync(detail, listing.Id, includePending: false, cancellationToken);

        return ServiceResult<ListingDetailDto>.Success(
            detail,
            _localizer["Listings.DetailLoaded"]);
    }

    public async Task<ServiceResult<ListingDetailDto>> GetDetailBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(slug))
            return ServiceResult<ListingDetailDto>.Failure(_localizer["Listings.NotFound"]);

        var listing = await _listingRepository.GetBySlugAsync(slug.Trim(), cancellationToken);

        if (listing is null || !IsPublicListing(listing))
            return ServiceResult<ListingDetailDto>.Failure(_localizer["Listings.NotFound"]);

        var detail = listing.ToDetailDto();
        ApplyPublicContactMetadata(detail, listing, null);
        SanitizePublicDetail(detail);
        await EnrichSellerSummaryAsync(detail, listing.SellerProfileId, cancellationToken);
        await EnrichIndividualSellerDetailAsync(detail, listing, cancellationToken);
        await EnrichPromotionSummaryAsync(detail, listing.Id, includePending: false, cancellationToken);

        return ServiceResult<ListingDetailDto>.Success(
            detail,
            _localizer["Listings.DetailLoaded"]);
    }

    private static int NormalizeTake(int take)
    {
        if (take < 1)
            return 12;

        return take > 50 ? 50 : take;
    }

    private static int NormalizeFavoritesTake(int take)
    {
        if (take < 1)
            return 20;

        return take > 50 ? 50 : take;
    }

    private static int NormalizeUserListingsTake(int take)
    {
        if (take < 1)
            return 20;

        return take > 100 ? 100 : take;
    }

    private static int NormalizeRelatedTake(int take)
    {
        if (take < 1)
            return 6;

        return take > 12 ? 12 : take;
    }

    private static void SanitizePublicDetail(ListingDetailDto detail)
    {
        detail.StatusHistory = new List<ListingStatusHistoryDto>();
    }

    private static FavoriteStatusDto CreateFavoriteStatus(int listingId, int userId, bool isFavorite)
    {
        return new FavoriteStatusDto
        {
            ListingId = listingId,
            UserId = userId,
            IsFavorite = isFavorite
        };
    }

    private static bool IsAllowedStatusTransition(ListingStatus oldStatus, ListingStatus newStatus)
    {
        if (oldStatus == newStatus)
            return true;

        return oldStatus switch
        {
            ListingStatus.Draft => newStatus is ListingStatus.PendingApproval or ListingStatus.Deleted,
            ListingStatus.PendingApproval => newStatus is ListingStatus.Draft or ListingStatus.Deleted,
            ListingStatus.Approved => newStatus is ListingStatus.Expired or ListingStatus.Deleted,
            ListingStatus.Expired => newStatus is ListingStatus.PendingApproval or ListingStatus.Deleted,
            _ => false
        };
    }

    private static bool RequiresStatusReason(ListingStatus status)
    {
        return status is ListingStatus.Rejected or ListingStatus.Blocked or ListingStatus.Deleted;
    }

    private static void NormalizeSearchRequest(ListingSearchRequest request)
    {
        if (request.Page < 1)
            request.Page = 1;

        if (request.PageSize < 1)
            request.PageSize = 20;

        if (request.PageSize > 100)
            request.PageSize = 100;
    }

    private static AutoParts.Data.Search.Listings.ListingSearchQuery CreatePublicSearchQuery(ListingSearchRequest request)
    {
        var query = request.ToSearchQuery();
        query.StatusCode = ListingStatus.Approved.ToString();
        return query;
    }

    private static bool IsPublicListing(Listing listing)
    {
        return listing.Status == ListingStatus.Approved &&
            (!listing.ExpiresAt.HasValue || listing.ExpiresAt > DateTime.UtcNow);
    }

    private static bool CanResubmit(ListingStatus status)
    {
        return status is ListingStatus.Draft or ListingStatus.Rejected or ListingStatus.Expired;
    }

    private static void MarkListingResubmitted(Listing listing, int userId, DateTime changedAt)
    {
        listing.Status = ListingStatus.PendingApproval;
        listing.RejectionReason = null;
        listing.RejectedAt = null;
        listing.RejectedByUserId = null;
        listing.UpdatedAt = changedAt;
        listing.UpdatedByUserId = userId;
    }

    private static ListingStatusHistory CreateStatusHistory(
        int listingId,
        ListingStatus oldStatus,
        ListingStatus newStatus,
        int? changedByUserId,
        string? reason,
        DateTime changedAt)
    {
        return new ListingStatusHistory
        {
            ListingId = listingId,
            OldStatus = oldStatus,
            NewStatus = newStatus,
            Reason = reason?.Trim(),
            ChangedByUserId = changedByUserId,
            ChangedAt = changedAt
        };
    }

    private async Task<List<string>> ValidateCreateRequestAsync(
        CreateListingRequest? request,
        bool isGuestListing = false,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
            return new List<string> { _localizer["Listings.CreateFailed"] };

        var errors = ValidateCommonRequest(
            request.Title,
            request.PartName,
            request.Price,
            request.CurrencyId,
            request.PartCategoryId,
            request.CityId,
            request.Contact);
        ValidateFitments(errors, request.BrandId, request.CarModelId, request.CarGenerationId,
            request.BodyCodeId, request.EngineCodeId, request.YearFrom, request.YearTo, request.Fitments);

        if (!isGuestListing && request.UserId <= 0)
            errors.Add(_localizer["Listings.InvalidOwner"]);

        if (isGuestListing &&
            (string.IsNullOrWhiteSpace(request.Contact?.ContactName) ||
                string.IsNullOrWhiteSpace(request.Contact?.PhoneNumber)))
        {
            errors.Add(_localizer["Listings.ContactRequired"]);
        }

        await AddBlockedKeywordErrorsAsync(errors, request.Title, request.Description, cancellationToken);

        return errors;
    }

    private async Task<List<string>> ValidateUpdateRequestAsync(
        UpdateListingRequest? request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
            return new List<string> { _localizer["Listings.UpdateFailed"] };

        var errors = ValidateCommonRequest(
            request.Title,
            request.PartName,
            request.Price,
            request.CurrencyId,
            request.PartCategoryId,
            request.CityId,
            request.Contact);
        ValidateFitments(errors, request.BrandId, request.CarModelId, request.CarGenerationId,
            request.BodyCodeId, request.EngineCodeId, request.YearFrom, request.YearTo, request.Fitments);

        if (request.UserId <= 0)
            errors.Add(_localizer["Listings.InvalidOwner"]);

        await AddBlockedKeywordErrorsAsync(errors, request.Title, request.Description, cancellationToken);

        return errors;
    }

    private List<string> ValidateCommonRequest(
        string? title,
        string? partName,
        decimal? price,
        int? currencyId,
        int partCategoryId,
        int cityId,
        ListingContactInputDto? contact)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(title))
            errors.Add(_localizer["Listings.TitleRequired"]);

        if (string.IsNullOrWhiteSpace(partName))
            errors.Add(_localizer["Listings.PartNameRequired"]);

        if (!price.HasValue || price.Value < 0 || !currencyId.HasValue || currencyId.Value <= 0)
            errors.Add(_localizer["Listings.PriceInvalid"]);

        if (cityId <= 0)
            errors.Add(_localizer["Listings.CityRequired"]);

        if (partCategoryId <= 0)
            errors.Add(_localizer["Listings.CategoryRequired"]);

        if (!HasContactInformation(contact))
            errors.Add(_localizer["Listings.ContactRequired"]);

        return errors;
    }

    private static void ValidateFitments(
        List<string> errors,
        int? brandId,
        int? carModelId,
        int? carGenerationId,
        int? bodyCodeId,
        int? engineCodeId,
        int? yearFrom,
        int? yearTo,
        IEnumerable<ListingFitmentInputDto>? fitments)
    {
        if (yearFrom.HasValue && yearTo.HasValue && yearFrom > yearTo)
            errors.Add("Başlanğıc ili son ildən böyük ola bilməz");

        var additionalFitments = fitments?.ToList() ?? new List<ListingFitmentInputDto>();
        if (additionalFitments.Count > 0 &&
            !brandId.HasValue && !carModelId.HasValue && !carGenerationId.HasValue &&
            !bodyCodeId.HasValue && !engineCodeId.HasValue && !yearFrom.HasValue && !yearTo.HasValue)
        {
            errors.Add("Əsas uyğun avtomobil məlumatı qeyd olunmalıdır");
        }

        foreach (var fitment in additionalFitments)
        {
            if (!HasFitmentData(fitment))
                errors.Add("Əlavə uyğun avtomobil sətrində avtomobil məlumatı qeyd olunmalıdır");

            if (fitment.YearFrom.HasValue && fitment.YearTo.HasValue && fitment.YearFrom > fitment.YearTo)
                errors.Add("Əlavə uyğunluqda başlanğıc ili son ildən böyük ola bilməz");
        }
    }

    private static bool HasContactInformation(ListingContactInputDto? contact)
    {
        return contact is not null &&
            (!string.IsNullOrWhiteSpace(contact.PhoneNumber) ||
                !string.IsNullOrWhiteSpace(contact.WhatsAppNumber) ||
                !string.IsNullOrWhiteSpace(contact.Email));
    }

    private async Task AddBlockedKeywordErrorsAsync(
        List<string> errors,
        string? title,
        string? description,
        CancellationToken cancellationToken)
    {
        var text = string.Join(
            ' ',
            new[] { title, description }
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .Select(value => value!.Trim()));

        if (string.IsNullOrWhiteSpace(text))
            return;

        var normalizedText = text.ToUpperInvariant();
        var keywords = await _adminRepository.GetActiveBlockedKeywordsAsync("listing", cancellationToken);
        var matchedKeyword = keywords.FirstOrDefault(keyword =>
        {
            var normalizedKeyword = !string.IsNullOrWhiteSpace(keyword.NormalizedKeyword)
                ? keyword.NormalizedKeyword
                : keyword.Keyword;

            return !string.IsNullOrWhiteSpace(normalizedKeyword) &&
                normalizedText.Contains(normalizedKeyword.Trim().ToUpperInvariant(), StringComparison.Ordinal);
        });

        if (matchedKeyword is not null)
            errors.Add(string.Format(_localizer["Listings.BlockedKeywordFound"], matchedKeyword.Keyword));
    }

    private async Task<bool> SellerExistsAsync(int sellerProfileId, CancellationToken cancellationToken)
    {
        return await _sellerRepository.GetQueryable()
            .AnyAsync(seller => seller.Id == sellerProfileId, cancellationToken);
    }

    private static bool IsOwner(Listing listing, int userId)
    {
        return userId > 0 && listing.OwnerUserId == userId;
    }

    private static string ResolveIndividualSellerDisplayName(Listing listing, AppUser user)
    {
        return !string.IsNullOrWhiteSpace(listing.Contact?.ContactName)
            ? listing.Contact.ContactName.Trim()
            : !string.IsNullOrWhiteSpace(user.FullName)
                ? user.FullName.Trim()
                : "Satıcı";
    }

    private static List<ListingImageInputDto> NormalizeImages(IEnumerable<ListingImageInputDto> images)
    {
        var normalizedImages = images
            .Where(image => !string.IsNullOrWhiteSpace(image.ImageUrl))
            .OrderBy(image => image.DisplayOrder)
            .ToList();

        if (normalizedImages.Count == 0)
            return normalizedImages;

        var mainImageAssigned = false;

        foreach (var image in normalizedImages)
        {
            if (!mainImageAssigned && image.IsMain)
            {
                mainImageAssigned = true;
                continue;
            }

            image.IsMain = false;
        }

        if (!mainImageAssigned)
            normalizedImages[0].IsMain = true;

        return normalizedImages;
    }

    private static void ApplyContactUpdate(ListingContact contact, ListingContactInputDto input)
    {
        contact.ContactName = input.ContactName?.Trim() ?? string.Empty;
        contact.PhoneNumber = input.PhoneNumber?.Trim() ?? string.Empty;
        contact.WhatsAppNumber = input.WhatsAppNumber?.Trim();
        contact.Email = input.Email?.Trim();
        contact.ShowPhoneNumber = input.ShowPhone;
        contact.AllowWhatsApp = input.ShowWhatsApp;
    }

    private async Task EnrichSellerSummariesAsync(
        IReadOnlyList<ListingCardDto> cards,
        IReadOnlyList<Listing> listings,
        CancellationToken cancellationToken)
    {
        var sellerProfileIds = listings
            .Select(listing => listing.SellerProfileId)
            .Where(sellerProfileId => sellerProfileId.HasValue)
            .Select(sellerProfileId => sellerProfileId!.Value)
            .Distinct()
            .ToList();

        if (sellerProfileIds.Count == 0)
            return;

        var sellers = await _sellerRepository.GetQueryable()
            .Where(seller => sellerProfileIds.Contains(seller.Id))
            .ToDictionaryAsync(seller => seller.Id, cancellationToken);
        var now = DateTime.UtcNow;
        var storeBenefits = await _unitOfWork.Repository<SellerSubscription>().Query().AsNoTracking()
            .Where(x => sellerProfileIds.Contains(x.SellerProfileId) && x.Status == "Active" && x.StartsAt <= now && x.EndsAt > now && x.StoreBadgeEnabled)
            .OrderByDescending(x => x.DisplayPrioritySnapshot).ToListAsync(cancellationToken);

        for (var index = 0; index < cards.Count && index < listings.Count; index++)
        {
            var sellerProfileId = listings[index].SellerProfileId;

            if (!sellerProfileId.HasValue ||
                !sellers.TryGetValue(sellerProfileId.Value, out var seller))
            {
                continue;
            }

            var summary = cards[index].Seller ??= new ListingSellerSummaryDto();
            ApplySellerSummary(summary, seller);
            if (storeBenefits.Any(x => x.SellerProfileId == seller.Id)) { summary.IsStorePremium = true; summary.StoreBadgeLabel = "Premium mağaza"; }
            cards[index].SellerDisplayName = seller.Name;
            cards[index].SellerCityName = seller.City?.Name ?? cards[index].CityName;
        }
    }

    private async Task EnrichIndividualSellerSummariesAsync(
        IReadOnlyList<ListingCardDto> cards,
        IReadOnlyList<Listing> listings,
        CancellationToken cancellationToken)
    {
        var ownerUserIds = listings
            .Where(listing => !listing.SellerProfileId.HasValue &&
                !listing.IsGuestListing &&
                listing.OwnerUserId.HasValue)
            .Select(listing => listing.OwnerUserId!.Value)
            .Distinct()
            .ToList();

        if (ownerUserIds.Count == 0)
            return;

        var users = await _unitOfWork.Repository<AppUser>()
            .Query()
            .AsNoTracking()
            .Where(user => ownerUserIds.Contains(user.Id))
            .ToDictionaryAsync(user => user.Id, cancellationToken);

        for (var index = 0; index < cards.Count && index < listings.Count; index++)
        {
            var listing = listings[index];
            if (listing.SellerProfileId.HasValue ||
                listing.IsGuestListing ||
                !listing.OwnerUserId.HasValue ||
                !users.TryGetValue(listing.OwnerUserId.Value, out var user))
            {
                continue;
            }

            var displayName = ResolveIndividualSellerDisplayName(listing, user);
            cards[index].SellerDisplayName = displayName;
            cards[index].SellerCityName = listing.City?.Name;
            cards[index].IndividualSellerSlug = PublicIndividualSellerSlug.Create(user.Id, displayName);
        }
    }

    private async Task EnrichSellerSummaryAsync(
        ListingDetailDto detail,
        int? sellerProfileId,
        CancellationToken cancellationToken)
    {
        if (!sellerProfileId.HasValue)
            return;

        var seller = await _sellerRepository.GetQueryable()
            .FirstOrDefaultAsync(sellerProfile => sellerProfile.Id == sellerProfileId.Value, cancellationToken);

        if (seller is null)
            return;

        var summary = detail.Seller ??= new ListingSellerSummaryDto();
        ApplySellerSummary(summary, seller);
        var now = DateTime.UtcNow;
        if (await _unitOfWork.Repository<SellerSubscription>().Query().AsNoTracking().AnyAsync(x => x.SellerProfileId == seller.Id && x.Status == "Active" && x.StartsAt <= now && x.EndsAt > now && x.StoreBadgeEnabled, cancellationToken)) { summary.IsStorePremium = true; summary.StoreBadgeLabel = "Premium mağaza"; }
        ApplyPublicSellerContactMetadata(detail, seller);
    }

    private async Task EnrichIndividualSellerDetailAsync(
        ListingDetailDto detail,
        Listing listing,
        CancellationToken cancellationToken)
    {
        if (listing.SellerProfileId.HasValue ||
            listing.IsGuestListing ||
            !listing.OwnerUserId.HasValue)
        {
            return;
        }

        var user = await _unitOfWork.Repository<AppUser>()
            .Query()
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == listing.OwnerUserId.Value, cancellationToken);

        if (user is null)
            return;

        var displayName = ResolveIndividualSellerDisplayName(listing, user);
        detail.SellerDisplayName = displayName;
        detail.SellerCityName = detail.CityName;
        detail.IndividualSellerSlug = PublicIndividualSellerSlug.Create(user.Id, displayName);
    }

    private static void ApplyPublicContactMetadata(
        ListingDetailDto detail,
        Listing listing,
        SellerProfile? seller)
    {
        detail.SellerType = listing.SellerProfileId.HasValue
            ? "Store"
            : listing.IsGuestListing
                ? "Guest"
                : "Individual";
        detail.SellerDisplayName = detail.SellerType == "Store"
            ? detail.Seller?.SellerName
            : listing.Contact?.ContactName;
        detail.SellerCityName = detail.SellerType == "Store"
            ? seller?.City?.Name ?? detail.CityName
            : detail.CityName;
        detail.SellerSlug = detail.Seller?.SellerSlug;
        detail.SellerLogoUrl = detail.Seller?.SellerLogoUrl;
        detail.IsVerifiedSeller = detail.Seller?.IsVerified == true;

        if (listing.Contact is not null)
        {
            detail.ContactName = listing.Contact.ContactName;
            detail.ContactPhone = listing.Contact.ShowPhoneNumber
                ? NormalizePublicPhone(listing.Contact.PhoneNumber)
                : null;
            detail.ContactPhoneMasked = listing.Contact.ShowPhoneNumber
                ? MaskPhone(listing.Contact.PhoneNumber)
                : null;
            detail.WhatsappNumber = listing.Contact.AllowWhatsApp
                ? NormalizePublicPhone(listing.Contact.WhatsAppNumber) ?? detail.ContactPhone
                : null;
            detail.CanRevealPhone = listing.Contact.ShowPhoneNumber &&
                !string.IsNullOrWhiteSpace(listing.Contact.PhoneNumber);
            detail.CanOpenWhatsapp = listing.Contact.AllowWhatsApp &&
                (!string.IsNullOrWhiteSpace(listing.Contact.WhatsAppNumber) ||
                    !string.IsNullOrWhiteSpace(listing.Contact.PhoneNumber));
        }

        if (detail.Contact is not null)
        {
            detail.Contact = null;
        }
    }

    private static void ApplyPublicSellerContactMetadata(
        ListingDetailDto detail,
        SellerProfile seller)
    {
        detail.SellerDisplayName = seller.Name;
        detail.SellerCityName = seller.City?.Name ?? detail.CityName;
        detail.SellerSlug = seller.Slug;
        detail.SellerLogoUrl = seller.LogoUrl;
        detail.SellerLatitude = seller.Latitude;
        detail.SellerLongitude = seller.Longitude;
        detail.IsVerifiedSeller = seller.IsVerified;

        detail.ContactPhone ??= NormalizePublicPhone(seller.PhoneNumber);
        detail.ContactPhoneMasked ??= MaskPhone(seller.PhoneNumber);
        detail.WhatsappNumber ??= NormalizePublicPhone(seller.WhatsAppNumber) ?? detail.ContactPhone;
        detail.CanRevealPhone = detail.CanRevealPhone || !string.IsNullOrWhiteSpace(seller.PhoneNumber);
        detail.CanOpenWhatsapp = detail.CanOpenWhatsapp ||
            !string.IsNullOrWhiteSpace(seller.WhatsAppNumber) ||
            !string.IsNullOrWhiteSpace(seller.PhoneNumber);
    }

    private static string? NormalizePublicPhone(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static string? MaskPhone(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        var trimmed = value.Trim();
        var visibleDigits = 2;
        var digitCount = trimmed.Count(char.IsDigit);
        var seenDigits = 0;

        var chars = trimmed.Select(character =>
        {
            if (!char.IsDigit(character))
                return character;

            seenDigits++;
            return seenDigits <= visibleDigits || seenDigits > digitCount - visibleDigits
                ? character
                : '*';
        });

        return new string(chars.ToArray());
    }

    private async Task EnrichPromotionSummariesAsync(
        IReadOnlyList<ListingCardDto> cards,
        IReadOnlyList<Listing> listings,
        bool includePending,
        CancellationToken cancellationToken)
    {
        var listingIds = listings
            .Select(listing => listing.Id)
            .Distinct()
            .ToList();

        if (listingIds.Count == 0)
            return;

        var promotions = await GetPromotionSummariesByListingIdsAsync(
            listingIds,
            includePending,
            cancellationToken);

        for (var index = 0; index < cards.Count && index < listings.Count; index++)
        {
            var card = cards[index];
            card.CanPromote = IsPublicListing(listings[index]);

            if (!promotions.TryGetValue(listings[index].Id, out var listingPromotions))
                continue;

            ApplyPromotionSummary(card, listingPromotions);
        }
    }

    private async Task EnrichPromotionSummaryAsync(
        ListingDetailDto detail,
        int listingId,
        bool includePending,
        CancellationToken cancellationToken)
    {
        detail.CanPromote = detail.IsPublic;

        var promotions = await GetPromotionSummariesByListingIdsAsync(
            new[] { listingId },
            includePending,
            cancellationToken);

        if (promotions.TryGetValue(listingId, out var listingPromotions))
            ApplyPromotionSummary(detail, listingPromotions);
    }

    private async Task<Dictionary<int, List<ListingPromotionSummaryDto>>> GetPromotionSummariesByListingIdsAsync(
        IEnumerable<int> listingIds,
        bool includePending,
        CancellationToken cancellationToken)
    {
        var ids = listingIds.Distinct().ToArray();
        if (ids.Length == 0)
            return new Dictionary<int, List<ListingPromotionSummaryDto>>();

        var utcNow = DateTime.UtcNow;

        var promotions = await _unitOfWork.Repository<ListingPromotion>()
            .Query()
            .AsNoTracking()
            .Include(promotion => promotion.PromotionPackage)
            .Where(promotion => ids.Contains(promotion.ListingId))
            .Where(promotion =>
                (promotion.IsActive &&
                    promotion.PromotionStatus == "Active" &&
                    promotion.StartsAt <= utcNow &&
                    promotion.EndsAt > utcNow) ||
                (includePending && promotion.PromotionStatus == "Pending"))
            .OrderByDescending(promotion => promotion.IsActive)
            .ThenByDescending(promotion => promotion.CreatedAt)
            .ToListAsync(cancellationToken);

        var paymentIds = promotions
            .Select(promotion => promotion.PaymentTransactionId)
            .Where(paymentId => paymentId.HasValue)
            .Select(paymentId => paymentId!.Value)
            .Distinct()
            .ToArray();

        var paymentStatuses = paymentIds.Length == 0
            ? new Dictionary<int, string>()
            : await _unitOfWork.Repository<AutoParts.Core.Entities.Payments.PaymentTransaction>()
                .Query()
                .AsNoTracking()
                .Where(payment => paymentIds.Contains(payment.Id))
                .ToDictionaryAsync(
                    payment => payment.Id,
                    payment => payment.StatusCode,
                    cancellationToken);

        return promotions
            .Select(promotion => new
            {
                promotion.ListingId,
                Summary = new ListingPromotionSummaryDto
                {
                    Id = promotion.Id,
                    Type = ResolvePromotionType(promotion.PromotionPackage),
                    PackageName = promotion.PromotionPackage?.Name,
                    Status = ResolvePromotionStatus(
                        promotion,
                        promotion.PaymentTransactionId.HasValue &&
                            paymentStatuses.TryGetValue(promotion.PaymentTransactionId.Value, out var status)
                                ? status
                                : null,
                        utcNow),
                    StartsAt = promotion.IsActive ? promotion.StartsAt : null,
                    EndsAt = promotion.IsActive ? promotion.EndsAt : null
                }
            })
            .GroupBy(item => item.ListingId)
            .ToDictionary(
                group => group.Key,
                group => group.Select(item => item.Summary).ToList());
    }

    private static void ApplyPromotionSummary(
        ListingCardDto card,
        IReadOnlyList<ListingPromotionSummaryDto> promotions)
    {
        card.ActivePromotions = promotions.ToList();
        card.ActivePromotionTypes = card.ActivePromotions
            .Where(promotion => promotion.Status.Equals("Active", StringComparison.OrdinalIgnoreCase))
            .Select(promotion => promotion.Type)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        card.IsVip = card.ActivePromotionTypes.Contains("VIP");
        card.IsPremium = card.ActivePromotionTypes.Contains("Premium");
        card.IsFeatured = card.ActivePromotionTypes.Any(type =>
            type is "Featured" or "Homepage" or "SearchBoost");
    }

    private static void ApplyPromotionSummary(
        ListingDetailDto detail,
        IReadOnlyList<ListingPromotionSummaryDto> promotions)
    {
        detail.ActivePromotions = promotions.ToList();
        detail.ActivePromotionTypes = detail.ActivePromotions
            .Where(promotion => promotion.Status.Equals("Active", StringComparison.OrdinalIgnoreCase))
            .Select(promotion => promotion.Type)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        detail.IsVip = detail.ActivePromotionTypes.Contains("VIP");
        detail.IsPremium = detail.ActivePromotionTypes.Contains("Premium");
        detail.IsFeatured = detail.ActivePromotionTypes.Any(type =>
            type is "Featured" or "Homepage" or "SearchBoost");
    }

    private static void ApplySellerSummary(ListingSellerSummaryDto summary, SellerProfile seller)
    {
        summary.SellerProfileId = seller.Id;
        summary.SellerName = seller.Name;
        summary.SellerSlug = seller.Slug;
        summary.SellerLogoUrl = seller.LogoUrl;
        summary.SellerTypeName = seller.SellerProfileType?.Name;
        summary.IsVerified = seller.IsVerified;
    }

    private static string ResolvePromotionType(PromotionPackage? package)
    {
        if (package is null)
            return "Featured";

        if (package.EnablesPremium)
            return "Premium";

        if (package.EnablesVip || package.MakesVip)
            return "VIP";

        if (package.MakesFeatured && package.Code.Contains("home", StringComparison.OrdinalIgnoreCase))
            return "Homepage";

        if (package.EnablesSearchBoost || package.MovesToTop)
            return "SearchBoost";

        if (package.MakesFeatured || package.HighlightsListing)
            return "Featured";

        return "Featured";
    }

    private static string ResolvePromotionStatus(
        ListingPromotion promotion,
        string? paymentStatus,
        DateTime utcNow)
    {
        if (promotion.IsActive &&
            promotion.PromotionStatus == "Active" &&
            promotion.StartsAt <= utcNow &&
            promotion.EndsAt > utcNow)
            return "Active";

        if (promotion.IsActive &&
            promotion.PromotionStatus == "Active" &&
            promotion.EndsAt <= utcNow)
            return "Expired";

        return paymentStatus?.Trim().ToLowerInvariant() switch
        {
            "failed" => "Rejected",
            "cancelled" => "Cancelled",
            "refunded" => "Cancelled",
            _ => promotion.PromotionStatus
        };
    }
}
