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
            BrandId = listing.BrandId,
            BrandName = listing.Brand?.Name,
            CarModelId = listing.CarModelId,
            CarModelName = listing.CarModel?.Name,
            PartCategoryId = listing.PartCategoryId,
            PartCategoryName = listing.PartCategory?.Name,
            PartSubCategoryId = listing.PartSubCategoryId,
            PartSubCategoryName = listing.PartSubCategory?.Name,
            CityId = listing.CityId,
            CityName = listing.City?.Name,
            IsVip = listing.IsVip,
            IsFeatured = listing.IsFeatured,
            ViewCount = listing.ViewCount,
            CreatedAt = listing.CreatedAt,
            Seller = listing.SellerProfileId.HasValue ? listing.ToSellerSummaryDto() : null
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
            PartCategoryId = listing.PartCategoryId,
            PartCategoryName = listing.PartCategory?.Name,
            PartSubCategoryId = listing.PartSubCategoryId,
            PartSubCategoryName = listing.PartSubCategory?.Name,
            CityId = listing.CityId,
            CityName = listing.City?.Name,
            IsVip = listing.IsVip,
            IsFeatured = listing.IsFeatured,
            Status = listing.Status.ToString(),
            ViewCount = listing.ViewCount,
            CreatedAt = listing.CreatedAt,
            Seller = listing.SellerProfileId.HasValue ? listing.ToSellerSummaryDto() : null,
            Contact = listing.Contact?.ToContactDto(),
            Images = listing.Images
                .OrderByDescending(image => image.IsMain)
                .ThenBy(image => image.DisplayOrder)
                .Select(image => image.ToImageDto())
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
            AlternativePartNumber = request.AlternativePartNumber,
            PartAliasKeyword = request.PartAliasKeyword,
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
}
