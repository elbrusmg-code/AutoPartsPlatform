using AutoParts.Business.Features.PartRequests.Dtos;
using AutoParts.Core.Entities.Requests;
using AutoParts.Core.Enums;

namespace AutoParts.Business.Features.PartRequests.Mappings;

public static class PartRequestMappingExtensions
{
    public static PartRequestImageDto ToImageDto(this PartRequestImage image)
    {
        return new PartRequestImageDto
        {
            Id = image.Id,
            ImageUrl = image.Url,
            AltText = image.AltText,
            DisplayOrder = image.DisplayOrder
        };
    }

    public static PartRequestCardDto ToCardDto(this PartRequest request)
    {
        return new PartRequestCardDto
        {
            Id = request.Id,
            UserId = request.UserId.GetValueOrDefault(),
            Title = request.PartName,
            PartName = request.PartName,
            Description = request.Description,
            BrandId = request.BrandId,
            BrandName = request.Brand?.Name,
            CarModelId = request.CarModelId,
            CarModelName = request.CarModel?.Name,
            OemCode = request.OemCode,
            AlternativeCode = request.AlternativeCode,
            PartCategoryId = request.PartCategoryId,
            PartCategoryName = request.PartCategory?.Name,
            CityId = request.CityId,
            CityName = request.City?.Name,
            MaxBudget = request.MaxBudget,
            CurrencyId = request.CurrencyId,
            CurrencyCode = request.Currency?.Code,
            CurrencySymbol = request.Currency?.Symbol,
            Status = request.Status.ToString(),
            OfferCount = request.Offers.Count,
            CreatedAt = request.CreatedAt,
            Images = request.Images
                .OrderBy(image => image.DisplayOrder)
                .Select(image => image.ToImageDto())
                .ToList()
        };
    }

    public static PublicPartRequestCardDto ToPublicCardDto(this PartRequest request)
    {
        return new PublicPartRequestCardDto
        {
            Id = request.Id,
            Title = request.PartName,
            PartName = request.PartName,
            Description = request.Description,
            Status = request.Status.ToString(),
            CityId = request.CityId,
            CityName = request.City?.Name,
            BrandId = request.BrandId,
            BrandName = request.Brand?.Name,
            CarModelId = request.CarModelId,
            CarModelName = request.CarModel?.Name,
            CarGenerationId = request.CarGenerationId,
            CarGenerationName = request.CarGeneration?.Name,
            PartCategoryId = request.PartCategoryId,
            PartCategoryName = request.PartCategory?.Name,
            CategoryName = request.PartCategory?.Name,
            PartSubCategoryId = request.PartSubCategoryId,
            PartSubCategoryName = request.PartSubCategory?.Name,
            SubCategoryName = request.PartSubCategory?.Name,
            OemCode = request.OemCode,
            AlternativeCode = request.AlternativeCode,
            BudgetMax = request.MaxBudget,
            MaxBudget = request.MaxBudget,
            CurrencyId = request.CurrencyId,
            CurrencyCode = request.Currency?.Code,
            CurrencySymbol = request.Currency?.Symbol,
            Images = request.Images
                .OrderBy(image => image.DisplayOrder)
                .Select(image => image.ToImageDto())
                .ToList(),
            OffersCount = request.Offers.Count,
            OfferCount = request.Offers.Count,
            CreatedAt = request.CreatedAt,
            IsGuestRequest = request.IsGuestRequest
        };
    }

    public static PublicPartRequestDetailDto ToPublicDetailDto(this PartRequest request)
    {
        var card = request.ToPublicCardDto();

        return new PublicPartRequestDetailDto
        {
            Id = card.Id,
            Title = card.Title,
            PartName = card.PartName,
            Description = card.Description,
            Status = card.Status,
            CityId = card.CityId,
            CityName = card.CityName,
            BrandId = card.BrandId,
            BrandName = card.BrandName,
            CarModelId = card.CarModelId,
            CarModelName = card.CarModelName,
            CarGenerationId = card.CarGenerationId,
            CarGenerationName = card.CarGenerationName,
            PartCategoryId = card.PartCategoryId,
            PartCategoryName = card.PartCategoryName,
            CategoryName = card.CategoryName,
            PartSubCategoryId = card.PartSubCategoryId,
            PartSubCategoryName = card.PartSubCategoryName,
            SubCategoryName = card.SubCategoryName,
            OemCode = card.OemCode,
            AlternativeCode = card.AlternativeCode,
            BudgetMin = card.BudgetMin,
            BudgetMax = card.BudgetMax,
            MaxBudget = card.MaxBudget,
            CurrencyId = card.CurrencyId,
            CurrencyCode = card.CurrencyCode,
            CurrencySymbol = card.CurrencySymbol,
            Images = card.Images,
            OffersCount = card.OffersCount,
            OfferCount = card.OfferCount,
            CreatedAt = card.CreatedAt,
            IsGuestRequest = card.IsGuestRequest,
            BodyCodeId = request.BodyCodeId,
            BodyCode = request.BodyCode?.Code,
            EngineCodeId = request.EngineCodeId,
            EngineCode = request.EngineCode?.Code,
            ContactPreview = CreateContactPreview(request)
        };
    }

    public static PartRequestDetailDto ToDetailDto(this PartRequest request)
    {
        return new PartRequestDetailDto
        {
            Id = request.Id,
            UserId = request.UserId.GetValueOrDefault(),
            Title = request.PartName,
            PartName = request.PartName,
            Description = request.Description,
            BrandId = request.BrandId,
            BrandName = request.Brand?.Name,
            CarModelId = request.CarModelId,
            CarModelName = request.CarModel?.Name,
            CarGenerationId = request.CarGenerationId,
            CarGenerationName = request.CarGeneration?.Name,
            BodyCodeId = request.BodyCodeId,
            BodyCode = request.BodyCode?.Code,
            EngineCodeId = request.EngineCodeId,
            EngineCode = request.EngineCode?.Code,
            OemCode = request.OemCode,
            AlternativeCode = request.AlternativeCode,
            PartCategoryId = request.PartCategoryId,
            PartCategoryName = request.PartCategory?.Name,
            PartSubCategoryId = request.PartSubCategoryId,
            PartSubCategoryName = request.PartSubCategory?.Name,
            CityId = request.CityId,
            CityName = request.City?.Name,
            MaxBudget = request.MaxBudget,
            CurrencyId = request.CurrencyId,
            CurrencyCode = request.Currency?.Code,
            CurrencySymbol = request.Currency?.Symbol,
            ContactName = request.ContactName,
            PhoneNumber = request.PhoneNumber,
            WhatsAppNumber = request.WhatsAppNumber,
            Email = request.Email,
            Status = request.Status.ToString(),
            CreatedAt = request.CreatedAt,
            Images = request.Images
                .OrderBy(image => image.DisplayOrder)
                .Select(image => image.ToImageDto())
                .ToList(),
            Offers = request.Offers
                .OrderByDescending(offer => offer.CreatedAt)
                .Select(offer => offer.ToDetailDto())
                .ToList()
        };
    }

    public static PartRequest ToEntity(this CreatePartRequestRequest request)
    {
        return new PartRequest
        {
            UserId = request.UserId > 0 ? request.UserId : null,
            ContactName = request.ContactName?.Trim() ?? string.Empty,
            PhoneNumber = request.PhoneNumber?.Trim() ?? string.Empty,
            WhatsAppNumber = request.WhatsAppNumber?.Trim(),
            Email = request.Email?.Trim(),
            CityId = request.CityId,
            MaxBudget = request.MaxBudget,
            CurrencyId = request.CurrencyId,
            BrandId = request.BrandId,
            CarModelId = request.CarModelId,
            CarGenerationId = request.CarGenerationId,
            BodyCodeId = request.BodyCodeId,
            EngineCodeId = request.EngineCodeId,
            OemCode = NormalizeOptional(request.OemCode),
            AlternativeCode = NormalizeOptional(request.AlternativeCode),
            PartCategoryId = request.PartCategoryId,
            PartSubCategoryId = request.PartSubCategoryId,
            PartName = request.PartName.Trim(),
            Description = request.Description?.Trim(),
            Status = PartRequestStatus.Open,
            IsGuestRequest = request.UserId <= 0
        };
    }

    public static void ApplyUpdate(this PartRequest entity, UpdatePartRequestRequest request)
    {
        entity.ContactName = request.ContactName?.Trim() ?? string.Empty;
        entity.PhoneNumber = request.PhoneNumber?.Trim() ?? string.Empty;
        entity.WhatsAppNumber = request.WhatsAppNumber?.Trim();
        entity.Email = request.Email?.Trim();
        entity.CityId = request.CityId;
        entity.MaxBudget = request.MaxBudget;
        entity.CurrencyId = request.CurrencyId;
        entity.BrandId = request.BrandId;
        entity.CarModelId = request.CarModelId;
        entity.CarGenerationId = request.CarGenerationId;
        entity.BodyCodeId = request.BodyCodeId;
        entity.EngineCodeId = request.EngineCodeId;
        entity.OemCode = NormalizeOptional(request.OemCode);
        entity.AlternativeCode = NormalizeOptional(request.AlternativeCode);
        entity.PartCategoryId = request.PartCategoryId;
        entity.PartSubCategoryId = request.PartSubCategoryId;
        entity.PartName = request.PartName.Trim();
        entity.Description = request.Description?.Trim();
    }

    public static PartRequestMutationResultDto ToMutationResultDto(this PartRequest request)
    {
        return new PartRequestMutationResultDto
        {
            Id = request.Id
        };
    }

    public static PartRequestStatusHistoryDto ToStatusHistoryDto(this PartRequestStatusHistory history)
    {
        return new PartRequestStatusHistoryDto
        {
            Id = history.Id,
            PartRequestId = history.PartRequestId,
            OldStatus = history.OldStatus.ToString(),
            NewStatus = history.NewStatus.ToString(),
            Reason = history.Reason,
            ChangedByUserId = history.ChangedByUserId,
            ChangedAt = history.ChangedAt
        };
    }

    public static SellerOfferImageDto ToImageDto(this SellerOfferImage image)
    {
        return new SellerOfferImageDto
        {
            Id = image.Id,
            ImageUrl = image.Url,
            AltText = image.AltText,
            DisplayOrder = image.DisplayOrder
        };
    }

    public static SellerOfferCardDto ToCardDto(this SellerOffer offer)
    {
        return new SellerOfferCardDto
        {
            Id = offer.Id,
            PartRequestId = offer.PartRequestId,
            SellerProfileId = offer.SellerProfileId,
            SellerName = offer.SellerProfile?.Name,
            SellerSlug = offer.SellerProfile?.Slug,
            SellerLogoUrl = offer.SellerProfile?.LogoUrl,
            SellerCityName = offer.SellerProfile?.City?.Name,
            SellerIsVerified = offer.SellerProfile?.IsVerified ?? false,
            Price = offer.Price,
            CurrencyId = offer.CurrencyId,
            CurrencyCode = offer.Currency?.Code,
            CurrencySymbol = offer.Currency?.Symbol,
            Message = offer.Description,
            Status = offer.Status.ToString(),
            CreatedAt = offer.CreatedAt
        };
    }

    public static SellerOfferDetailDto ToDetailDto(this SellerOffer offer)
    {
        return new SellerOfferDetailDto
        {
            Id = offer.Id,
            PartRequestId = offer.PartRequestId,
            SellerProfileId = offer.SellerProfileId,
            SellerName = offer.SellerProfile?.Name,
            SellerSlug = offer.SellerProfile?.Slug,
            SellerLogoUrl = offer.SellerProfile?.LogoUrl,
            SellerCityName = offer.SellerProfile?.City?.Name,
            SellerIsVerified = offer.SellerProfile?.IsVerified ?? false,
            Price = offer.Price,
            CurrencyId = offer.CurrencyId,
            CurrencyCode = offer.Currency?.Code,
            CurrencySymbol = offer.Currency?.Symbol,
            Message = offer.Description,
            Status = offer.Status.ToString(),
            CreatedAt = offer.CreatedAt,
            DeliveryNote = offer.DeliveryNote,
            ListingId = null,
            Images = offer.Images
                .OrderBy(image => image.DisplayOrder)
                .Select(image => image.ToImageDto())
                .ToList()
        };
    }

    public static SellerOffer ToEntity(this CreateSellerOfferRequest request)
    {
        return new SellerOffer
        {
            PartRequestId = request.PartRequestId,
            SellerProfileId = request.SellerProfileId,
            Title = string.IsNullOrWhiteSpace(request.Message) ? "Seller offer" : request.Message.Trim(),
            Description = request.Message?.Trim(),
            Price = request.Price.GetValueOrDefault(),
            CurrencyId = request.CurrencyId.GetValueOrDefault(),
            DeliveryNote = request.DeliveryNote?.Trim(),
            CanDeliver = !string.IsNullOrWhiteSpace(request.DeliveryNote),
            Status = SellerOfferStatus.Pending
        };
    }

    public static void ApplyUpdate(this SellerOffer offer, UpdateSellerOfferRequest request)
    {
        offer.Description = request.Message?.Trim();
        offer.Price = request.Price.GetValueOrDefault();
        offer.CurrencyId = request.CurrencyId.GetValueOrDefault();
        offer.DeliveryNote = request.DeliveryNote?.Trim();
        offer.CanDeliver = !string.IsNullOrWhiteSpace(request.DeliveryNote);
    }

    public static SellerOfferMutationResultDto ToMutationResultDto(this SellerOffer offer)
    {
        return new SellerOfferMutationResultDto
        {
            Id = offer.Id,
            PartRequestId = offer.PartRequestId
        };
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static string? CreateContactPreview(PartRequest request)
    {
        if (!request.IsGuestRequest)
            return null;

        var contact = request.AllowWhatsAppContact && !string.IsNullOrWhiteSpace(request.WhatsAppNumber)
            ? request.WhatsAppNumber
            : request.AllowPhoneContact && !string.IsNullOrWhiteSpace(request.PhoneNumber)
                ? request.PhoneNumber
                : null;

        return MaskPhone(contact);
    }

    private static string? MaskPhone(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        var trimmed = value.Trim();
        var digits = new string(trimmed.Where(char.IsDigit).ToArray());

        if (digits.Length < 4)
            return "***";

        var suffix = digits[^2..];
        var prefix = trimmed.StartsWith("+", StringComparison.Ordinal) && digits.Length >= 3
            ? $"+{digits[..Math.Min(3, digits.Length - 2)]}"
            : digits.Length >= 5
                ? digits[..Math.Min(3, digits.Length - 2)]
                : string.Empty;

        return string.IsNullOrWhiteSpace(prefix)
            ? $"*** ** {suffix}"
            : $"{prefix} ** *** ** {suffix}";
    }

    public static PartRequestImage ToImageEntity(
        this PartRequestImageInputDto image,
        int partRequestId,
        bool isMain)
    {
        return new PartRequestImage
        {
            PartRequestId = partRequestId,
            Url = image.ImageUrl.Trim(),
            AltText = image.AltText?.Trim(),
            DisplayOrder = image.DisplayOrder,
            IsMain = isMain
        };
    }

    public static SellerOfferImage ToImageEntity(
        this SellerOfferImageInputDto image,
        int sellerOfferId,
        bool isMain)
    {
        return new SellerOfferImage
        {
            SellerOfferId = sellerOfferId,
            Url = image.ImageUrl.Trim(),
            AltText = image.AltText?.Trim(),
            DisplayOrder = image.DisplayOrder,
            IsMain = isMain
        };
    }
}
