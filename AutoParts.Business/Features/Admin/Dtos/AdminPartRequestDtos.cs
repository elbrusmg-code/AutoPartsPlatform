namespace AutoParts.Business.Features.Admin.Dtos;

public class AdminPartRequestQuery
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 25;
    public string? Status { get; set; }
    public string? Search { get; set; }
}

public class AdminPartRequestListResponse
{
    public List<AdminPartRequestListItemDto> Items { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
}

public class AdminPartRequestListItemDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string PartName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Status { get; set; }
    public int? CustomerUserId { get; set; }
    public string? CustomerName { get; set; }
    public string? CityName { get; set; }
    public string? BrandName { get; set; }
    public string? CarModelName { get; set; }
    public string? PartCategoryName { get; set; }
    public decimal? MaxBudget { get; set; }
    public string? CurrencyCode { get; set; }
    public int ImageCount { get; set; }
    public int OfferCount { get; set; }
    public int ReportCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class AdminPartRequestDetailDto : AdminPartRequestListItemDto
{
    public string? PhoneNumber { get; set; }
    public string? WhatsAppNumber { get; set; }
    public string? Email { get; set; }
    public int? BrandId { get; set; }
    public int? CarModelId { get; set; }
    public int? CarGenerationId { get; set; }
    public string? CarGenerationName { get; set; }
    public int? BodyCodeId { get; set; }
    public string? BodyCode { get; set; }
    public int? EngineCodeId { get; set; }
    public string? EngineCode { get; set; }
    public int? VehicleYear { get; set; }
    public int? PartCategoryId { get; set; }
    public int? PartSubCategoryId { get; set; }
    public string? PartSubCategoryName { get; set; }
    public int? CityId { get; set; }
    public string? OemCode { get; set; }
    public string? AlternativeCode { get; set; }
    public string? PreferredConditionName { get; set; }
    public bool IsGuestRequest { get; set; }
    public bool AllowWhatsAppContact { get; set; }
    public bool AllowPhoneContact { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public List<AdminPartRequestImageDto> Images { get; set; } = new();
    public List<AdminSellerOfferDto> Offers { get; set; } = new();
}

public class AdminPartRequestImageDto
{
    public int Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? PublicId { get; set; }
    public string? AltText { get; set; }
    public bool IsMain { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AdminSellerOfferDto
{
    public int Id { get; set; }
    public int PartRequestId { get; set; }
    public int SellerProfileId { get; set; }
    public string? SellerName { get; set; }
    public string? SellerSlug { get; set; }
    public string? SellerLogoUrl { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string? CurrencyCode { get; set; }
    public string? ConditionName { get; set; }
    public string? OemCode { get; set; }
    public string? AlternativeCode { get; set; }
    public bool IsAvailableNow { get; set; }
    public bool HasWarranty { get; set; }
    public string? WarrantyNote { get; set; }
    public bool CanDeliver { get; set; }
    public string? DeliveryNote { get; set; }
    public string? Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public List<AdminSellerOfferImageDto> Images { get; set; } = new();
}

public class AdminSellerOfferImageDto
{
    public int Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? PublicId { get; set; }
    public string? AltText { get; set; }
    public bool IsMain { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime CreatedAt { get; set; }
}
