using AutoParts.Core.Enums;

namespace AutoParts.Data.Search.PartRequests;

public class PartRequestPublicQuery
{
    public string? Query { get; set; }
    public int? BrandId { get; set; }
    public int? CarModelId { get; set; }
    public int? CarGenerationId { get; set; }
    public int? PartCategoryId { get; set; }
    public int? PartSubCategoryId { get; set; }
    public int? CityId { get; set; }
    public string? OemCode { get; set; }
    public string? AlternativeCode { get; set; }
    public PartRequestStatus? Status { get; set; }
    public int Page { get; set; } = 1;
    public int Take { get; set; } = 20;
}
