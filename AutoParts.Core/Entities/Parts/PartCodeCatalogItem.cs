using AutoParts.Core.Common;
using AutoParts.Core.Enums;

namespace AutoParts.Core.Entities.Parts;

public class PartCodeCatalogItem : SoftDeleteEntity
{
    public string PrimaryCode { get; set; } = string.Empty;
    public string NormalizedPrimaryCode { get; set; } = string.Empty;
    public string PartName { get; set; } = string.Empty;
    public string? BrandName { get; set; }
    public int? CategoryId { get; set; }
    public PartCategory? Category { get; set; }
    public int? SubCategoryId { get; set; }
    public PartSubCategory? SubCategory { get; set; }
    public PartCodeSourceType SourceType { get; set; } = PartCodeSourceType.Admin;
    public PartCodeVerificationStatus VerificationStatus { get; set; } = PartCodeVerificationStatus.Unverified;
    public decimal? ConfidenceScore { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<PartCodeAlias> Aliases { get; set; } = new List<PartCodeAlias>();
    public ICollection<PartCodeFitment> Fitments { get; set; } = new List<PartCodeFitment>();
}
