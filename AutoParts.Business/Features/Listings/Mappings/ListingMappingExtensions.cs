using AutoParts.Business.Features.Listings.Dtos;
using AutoParts.Core.Entities.Listings;
using AutoParts.Core.Enums;
using AutoParts.Data.Search.Listings;

namespace AutoParts.Business.Features.Listings.Mappings;

public static class ListingMappingExtensions
{
    public static ListingImageDto ToImageDto(this ListingImage image)
    {
        return new ListingImageDto
        {
            Id = image.Id,
            ImageUrl = image.Url,
            AltText = image.AltText,
            IsMain = image.IsMain,
            DisplayOrder = image.DisplayOrder
        };
    }

    public static ListingContactDto ToContactDto(this ListingContact contact)
    {
        return new ListingContactDto
        {
            ContactName = contact.ContactName,
            PhoneNumber = contact.PhoneNumber,
            WhatsAppNumber = contact.WhatsAppNumber,
            Email = contact.Email,
            ShowPhone = contact.ShowPhoneNumber,
            ShowWhatsApp = contact.AllowWhatsApp
        };
    }

    public static ListingSellerSummaryDto ToSellerSummaryDto(this Listing listing)
    {
        return new ListingSellerSummaryDto
        {
            SellerProfileId = listing.SellerProfileId
        };
    }

    public static ListingCardDto ToCardDto(this Listing listing)
    {
        var primaryFitment = listing.Fitments
            .OrderByDescending(fitment => fitment.IsPrimary)
            .ThenBy(fitment => fitment.Id)
            .FirstOrDefault();

        return new ListingCardDto
        {
            Id = listing.Id,
            Title = listing.Title,
            Slug = listing.Slug,
            PartName = listing.PartName,
            Price = listing.Price,
            CurrencyCode = listing.Currency?.Code,
            CurrencySymbol = listing.Currency?.Symbol,
            MainImageUrl = GetMainImageUrl(listing),
            BrandId = primaryFitment is null ? listing.BrandId : primaryFitment.BrandId,
            BrandName = primaryFitment is null ? listing.Brand?.Name : primaryFitment.Brand?.Name,
            CarModelId = primaryFitment is null ? listing.CarModelId : primaryFitment.CarModelId,
            CarModelName = primaryFitment is null ? listing.CarModel?.Name : primaryFitment.CarModel?.Name,
            CarGenerationId = primaryFitment is null ? listing.CarGenerationId : primaryFitment.CarGenerationId,
            CarGenerationName = primaryFitment is null ? listing.CarGeneration?.Name : primaryFitment.CarGeneration?.Name,
            BodyCodeId = primaryFitment is null ? listing.BodyCodeId : primaryFitment.BodyCodeId,
            BodyCode = primaryFitment is null ? listing.BodyCode?.Code : primaryFitment.BodyCode?.Code,
            EngineCodeId = primaryFitment is null ? listing.EngineCodeId : primaryFitment.EngineCodeId,
            EngineCode = primaryFitment is null ? listing.EngineCode?.Code : primaryFitment.EngineCode?.Code,
            YearFrom = primaryFitment is null ? listing.YearFrom : primaryFitment.YearFrom,
            YearTo = primaryFitment is null ? listing.YearTo : primaryFitment.YearTo,
            PartCategoryId = listing.PartCategoryId,
            PartCategoryName = listing.PartCategory?.Name,
            PartSubCategoryId = listing.PartSubCategoryId,
            PartSubCategoryName = listing.PartSubCategory?.Name,
            CityId = listing.CityId,
            CityName = listing.City?.Name,
            IsVip = listing.IsVip,
            IsFeatured = listing.IsFeatured,
            Status = listing.Status.ToString(),
            StatusLabel = GetStatusLabel(listing.Status),
            RejectionReason = listing.Status == ListingStatus.Rejected ? listing.RejectionReason : null,
            LastModeratedAt = GetLastModeratedAt(listing),
            IsPublic = IsPublic(listing),
            CanEdit = CanEdit(listing.Status),
            CanResubmit = CanResubmit(listing.Status),
            OemCode = listing.OemCode,
            AlternativeCode = listing.AlternativeCode,
            OemNumbers = SplitPartCodes(listing.OemCode),
            AlternativePartNumbers = SplitPartCodes(listing.AlternativeCode),
            ViewCount = listing.ViewCount,
            CreatedAt = listing.CreatedAt,
            LastBumpedAt = listing.LastBumpedAt,
            Seller = listing.SellerProfileId.HasValue ? listing.ToSellerSummaryDto() : null,
            SellerType = GetSellerType(listing),
            SellerDisplayName = listing.SellerProfileId.HasValue
                ? null
                : listing.Contact?.ContactName,
            SellerCityName = listing.City?.Name
        };
    }

    public static ListingDetailDto ToDetailDto(this Listing listing)
    {
        return new ListingDetailDto
        {
            Id = listing.Id,
            Title = listing.Title,
            Slug = listing.Slug,
            Description = listing.Description,
            PartName = listing.PartName,
            Price = listing.Price,
            CurrencyId = listing.CurrencyId,
            CurrencyCode = listing.Currency?.Code,
            CurrencySymbol = listing.Currency?.Symbol,
            BrandId = listing.BrandId,
            BrandName = listing.Brand?.Name,
            CarModelId = listing.CarModelId,
            CarModelName = listing.CarModel?.Name,
            CarGenerationId = listing.CarGenerationId,
            CarGenerationName = listing.CarGeneration?.Name,
            BodyCodeId = listing.BodyCodeId,
            BodyCode = listing.BodyCode?.Code,
            EngineCodeId = listing.EngineCodeId,
            EngineCode = listing.EngineCode?.Code,
            YearFrom = listing.YearFrom,
            YearTo = listing.YearTo,
            PartCategoryId = listing.PartCategoryId,
            PartCategoryName = listing.PartCategory?.Name,
            PartSubCategoryId = listing.PartSubCategoryId,
            PartSubCategoryName = listing.PartSubCategory?.Name,
            CityId = listing.CityId,
            CityName = listing.City?.Name,
            IsVip = listing.IsVip,
            IsFeatured = listing.IsFeatured,
            Status = listing.Status.ToString(),
            StatusLabel = GetStatusLabel(listing.Status),
            RejectionReason = listing.Status == ListingStatus.Rejected ? listing.RejectionReason : null,
            LastModeratedAt = GetLastModeratedAt(listing),
            IsPublic = IsPublic(listing),
            CanEdit = CanEdit(listing.Status),
            CanResubmit = CanResubmit(listing.Status),
            OemCode = listing.OemCode,
            AlternativeCode = listing.AlternativeCode,
            OemNumbers = SplitPartCodes(listing.OemCode),
            AlternativePartNumbers = SplitPartCodes(listing.AlternativeCode),
            Compatibilities = BuildCompatibilities(listing),
            ViewCount = listing.ViewCount,
            CreatedAt = listing.CreatedAt,
            LastBumpedAt = listing.LastBumpedAt,
            Seller = listing.SellerProfileId.HasValue ? listing.ToSellerSummaryDto() : null,
            Contact = listing.Contact?.ToContactDto(),
            SellerType = GetSellerType(listing),
            Images = listing.Images
                .OrderByDescending(image => image.IsMain)
                .ThenBy(image => image.DisplayOrder)
                .Select(image => image.ToImageDto())
                .ToList(),
            StatusHistory = listing.StatusHistories
                .OrderByDescending(history => history.ChangedAt)
                .ThenByDescending(history => history.Id)
                .Select(history => history.ToStatusHistoryDto())
                .ToList()
        };
    }

    public static ListingSearchQuery ToSearchQuery(this ListingSearchRequest request)
    {
        return new ListingSearchQuery
        {
            Keyword = request.Keyword,
            BrandId = request.BrandId,
            CarModelId = request.CarModelId,
            CarGenerationId = request.CarGenerationId,
            BodyCodeId = request.BodyCodeId,
            EngineCodeId = request.EngineCodeId,
            PartCategoryId = request.PartCategoryId,
            PartSubCategoryId = request.PartSubCategoryId,
            CityId = request.CityId,
            SellerProfileId = request.SellerProfileId,
            MinPrice = request.MinPrice,
            MaxPrice = request.MaxPrice,
            IsVip = request.IsVip,
            IsFeatured = request.IsFeatured,
            HasImages = request.HasImages,
            OemNumber = request.OemNumber,
            PartNumber = request.PartNumber,
            AlternativePartNumber = request.AlternativePartNumber,
            PartAliasKeyword = request.PartAliasKeyword,
            CompatibilityKeyword = request.CompatibilityKeyword,
            SortBy = request.SortBy,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }

    public static ListingSearchResponse ToSearchResponse(this ListingSearchResult result)
    {
        var totalPages = result.PageSize <= 0
            ? 0
            : (int)Math.Ceiling(result.TotalCount / (double)result.PageSize);

        return new ListingSearchResponse
        {
            Items = result.Items.Select(listing => listing.ToCardDto()).ToList(),
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize,
            TotalPages = totalPages,
            HasNextPage = result.Page < totalPages,
            HasPreviousPage = result.Page > 1
        };
    }

    public static Listing ToEntity(this CreateListingRequest request, string slug, bool isGuestListing = false)
    {
        return new Listing
        {
            OwnerUserId = isGuestListing ? null : request.UserId,
            SellerProfileId = isGuestListing ? null : request.SellerProfileId,
            Title = request.Title.Trim(),
            Slug = slug,
            Description = request.Description,
            PartName = request.PartName.Trim(),
            Price = request.Price.GetValueOrDefault(),
            CurrencyId = request.CurrencyId.GetValueOrDefault(),
            CityId = request.CityId,
            PartCategoryId = request.PartCategoryId,
            PartSubCategoryId = request.PartSubCategoryId,
            BrandId = request.BrandId,
            CarModelId = request.CarModelId,
            CarGenerationId = request.CarGenerationId,
            BodyCodeId = request.BodyCodeId,
            EngineCodeId = request.EngineCodeId,
            YearFrom = request.YearFrom,
            YearTo = request.YearTo,
            OemCode = NormalizeOptional(request.OemCode),
            AlternativeCode = NormalizeOptional(request.AlternativeCode),
            Status = ListingStatus.PendingApproval,
            IsGuestListing = isGuestListing
        };
    }

    public static void ApplyUpdate(this Listing listing, UpdateListingRequest request, string slug)
    {
        listing.Title = request.Title.Trim();
        listing.Slug = slug;
        listing.Description = request.Description;
        listing.PartName = request.PartName.Trim();
        listing.Price = request.Price.GetValueOrDefault();
        listing.CurrencyId = request.CurrencyId.GetValueOrDefault();
        listing.CityId = request.CityId;
        listing.PartCategoryId = request.PartCategoryId;
        listing.PartSubCategoryId = request.PartSubCategoryId;
        listing.BrandId = request.BrandId;
        listing.CarModelId = request.CarModelId;
        listing.CarGenerationId = request.CarGenerationId;
        listing.BodyCodeId = request.BodyCodeId;
        listing.EngineCodeId = request.EngineCodeId;
        listing.YearFrom = request.YearFrom;
        listing.YearTo = request.YearTo;
        listing.OemCode = NormalizeOptional(request.OemCode);
        listing.AlternativeCode = NormalizeOptional(request.AlternativeCode);
    }

    public static ListingContact ToContactEntity(this ListingContactInputDto contact, int listingId)
    {
        return new ListingContact
        {
            ListingId = listingId,
            ContactName = contact.ContactName?.Trim() ?? string.Empty,
            PhoneNumber = contact.PhoneNumber?.Trim() ?? string.Empty,
            WhatsAppNumber = contact.WhatsAppNumber?.Trim(),
            Email = contact.Email?.Trim(),
            ShowPhoneNumber = contact.ShowPhone,
            AllowWhatsApp = contact.ShowWhatsApp
        };
    }

    public static ListingImage ToImageEntity(this ListingImageInputDto image, int listingId)
    {
        return new ListingImage
        {
            ListingId = listingId,
            Url = image.ImageUrl.Trim(),
            AltText = image.AltText,
            IsMain = image.IsMain,
            DisplayOrder = image.DisplayOrder
        };
    }

    public static ListingMutationResultDto ToMutationResultDto(this Listing listing)
    {
        return new ListingMutationResultDto
        {
            Id = listing.Id,
            Slug = listing.Slug
        };
    }

    public static ListingStatusHistoryDto ToStatusHistoryDto(this ListingStatusHistory history)
    {
        return new ListingStatusHistoryDto
        {
            Id = history.Id,
            ListingId = history.ListingId,
            OldStatus = history.OldStatus.ToString(),
            NewStatus = history.NewStatus.ToString(),
            Reason = history.Reason,
            Note = null,
            ChangedByUserId = history.ChangedByUserId,
            ChangedAt = history.ChangedAt
        };
    }

    public static ListingStatusChangeResultDto ToStatusChangeResultDto(this Listing listing, DateTime changedAt)
    {
        return new ListingStatusChangeResultDto
        {
            ListingId = listing.Id,
            Status = listing.Status.ToString(),
            ChangedAt = changedAt
        };
    }

    private static string? GetMainImageUrl(Listing listing)
    {
        return listing.Images
            .OrderByDescending(image => image.IsMain)
            .ThenBy(image => image.DisplayOrder)
            .Select(image => image.Url)
            .FirstOrDefault();
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static bool IsPublic(Listing listing)
    {
        return listing.Status == ListingStatus.Approved &&
            (!listing.ExpiresAt.HasValue || listing.ExpiresAt > DateTime.UtcNow);
    }

    private static bool CanEdit(ListingStatus status)
    {
        return status is ListingStatus.Draft
            or ListingStatus.PendingApproval
            or ListingStatus.Approved
            or ListingStatus.Rejected
            or ListingStatus.Expired;
    }

    private static bool CanResubmit(ListingStatus status)
    {
        return status is ListingStatus.Draft or ListingStatus.Rejected or ListingStatus.Expired;
    }

    private static DateTime? GetLastModeratedAt(Listing listing)
    {
        return listing.Status switch
        {
            ListingStatus.Approved => listing.ApprovedAt,
            ListingStatus.Rejected => listing.RejectedAt,
            _ => listing.StatusHistories
                .OrderByDescending(history => history.ChangedAt)
                .Select(history => (DateTime?)history.ChangedAt)
                .FirstOrDefault()
        };
    }

    private static string GetStatusLabel(ListingStatus status)
    {
        return status switch
        {
            ListingStatus.Draft => "Qaralama",
            ListingStatus.PendingApproval => "Yoxlamadadır",
            ListingStatus.Approved => "Yayındadır",
            ListingStatus.Rejected => "Rədd edilib",
            ListingStatus.Expired => "Vaxtı bitib",
            ListingStatus.Blocked => "Bloklanıb",
            ListingStatus.Deleted => "Silinib",
            _ => status.ToString()
        };
    }

    private static string GetSellerType(Listing listing)
    {
        if (listing.SellerProfileId.HasValue)
            return "Store";

        return listing.IsGuestListing ? "Guest" : "Individual";
    }

    private static List<string> SplitPartCodes(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return new List<string>();
        }

        return value
            .Split(new[] { ',', ';', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static List<ListingCompatibilityDto> BuildCompatibilities(Listing listing)
    {
        var fitments = listing.Fitments
            .Where(HasCompatibilityData)
            .OrderByDescending(fitment => fitment.IsPrimary)
            .ThenBy(fitment => fitment.Id)
            .Select(fitment => new ListingCompatibilityDto
            {
                BrandId = fitment.BrandId,
                BrandName = fitment.Brand?.Name,
                CarModelId = fitment.CarModelId,
                CarModelName = fitment.CarModel?.Name,
                CarGenerationId = fitment.CarGenerationId,
                CarGenerationName = fitment.CarGeneration?.Name,
                BodyCodeId = fitment.BodyCodeId,
                BodyCode = fitment.BodyCode?.Code,
                EngineCodeId = fitment.EngineCodeId,
                EngineCode = fitment.EngineCode?.Code,
                YearFrom = fitment.YearFrom,
                YearTo = fitment.YearTo
            })
            .ToList();

        if (fitments.Count > 0)
            return fitments;

        if (!listing.BrandId.HasValue &&
            !listing.CarModelId.HasValue &&
            !listing.CarGenerationId.HasValue &&
            !listing.BodyCodeId.HasValue &&
            !listing.EngineCodeId.HasValue &&
            !listing.YearFrom.HasValue &&
            !listing.YearTo.HasValue)
        {
            return new List<ListingCompatibilityDto>();
        }

        return new List<ListingCompatibilityDto>
        {
            new()
            {
                BrandId = listing.BrandId,
                BrandName = listing.Brand?.Name,
                CarModelId = listing.CarModelId,
                CarModelName = listing.CarModel?.Name,
                CarGenerationId = listing.CarGenerationId,
                CarGenerationName = listing.CarGeneration?.Name,
                BodyCodeId = listing.BodyCodeId,
                BodyCode = listing.BodyCode?.Code,
                EngineCodeId = listing.EngineCodeId,
                EngineCode = listing.EngineCode?.Code,
                YearFrom = listing.YearFrom,
                YearTo = listing.YearTo
            }
        };
    }

    private static bool HasCompatibilityData(ListingFitment fitment)
    {
        return fitment.BrandId.HasValue ||
            fitment.CarModelId.HasValue ||
            fitment.CarGenerationId.HasValue ||
            fitment.BodyCodeId.HasValue ||
            fitment.EngineCodeId.HasValue ||
            fitment.YearFrom.HasValue ||
            fitment.YearTo.HasValue;
    }
}
