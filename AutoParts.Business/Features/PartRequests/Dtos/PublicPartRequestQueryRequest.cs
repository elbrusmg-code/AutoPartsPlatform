using AutoParts.Core.Enums;
using AutoParts.Data.Search.PartRequests;

namespace AutoParts.Business.Features.PartRequests.Dtos;

public class PublicPartRequestQueryRequest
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

    public PartRequestPublicQuery ToSearchQuery()
    {
        return new PartRequestPublicQuery
        {
            Query = Query,
            BrandId = BrandId,
            CarModelId = CarModelId,
            CarGenerationId = CarGenerationId,
            PartCategoryId = PartCategoryId,
            PartSubCategoryId = PartSubCategoryId,
            CityId = CityId,
            OemCode = OemCode,
            AlternativeCode = AlternativeCode,
            Status = Status,
            Page = Page,
            Take = Take
        };
    }
}
