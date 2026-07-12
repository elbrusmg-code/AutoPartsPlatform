namespace AutoParts.Business.Features.Admin.Dtos;

public class AdminUploadInventoryQuery
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 25;
    public string? SourceType { get; set; }
    public string? Search { get; set; }
}

public class AdminUploadOrphanQuery
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 25;
    public string? Scope { get; set; }
}

public class AdminUploadInventoryResponse
{
    public List<AdminUploadInventoryItemDto> Items { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
}

public class AdminUploadInventoryItemDto
{
    public string Id { get; set; } = string.Empty;
    public string SourceType { get; set; } = string.Empty;
    public string? Url { get; set; }
    public string? PublicId { get; set; }
    public string? FileName { get; set; }
    public string? ContentType { get; set; }
    public long? SizeInBytes { get; set; }
    public string RelatedEntityType { get; set; } = string.Empty;
    public int RelatedEntityId { get; set; }
    public string? RelatedTitle { get; set; }
    public string? RelatedSlug { get; set; }
    public int? OwnerUserId { get; set; }
    public int? SellerProfileId { get; set; }
    public int? ListingId { get; set; }
    public string? ListingSlug { get; set; }
    public string? SellerSlug { get; set; }
    public int? PartRequestId { get; set; }
    public int? SellerOfferId { get; set; }
    public DateTime? CreatedAt { get; set; }
    public bool IsDeleted { get; set; }
    public bool IsActive { get; set; }
    public bool IsPrivateMetadataOnly { get; set; }
}

public class AdminUploadOrphanResponse
{
    public List<AdminUploadOrphanItemDto> Items { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public bool IsAvailable { get; set; } = true;
    public string Provider { get; set; } = string.Empty;
    public string? Message { get; set; }
}

public class AdminUploadOrphanItemDto
{
    public string Scope { get; set; } = string.Empty;
    public string RelativePath { get; set; } = string.Empty;
    public string? PublicUrl { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string Extension { get; set; } = string.Empty;
    public long? SizeInBytes { get; set; }
    public DateTime? LastModified { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string PrivacyLevel { get; set; } = "public-safe";
}

public class AdminUploadReferenceSetDto
{
    public HashSet<string> References { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
