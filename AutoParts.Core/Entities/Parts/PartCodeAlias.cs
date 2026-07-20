using AutoParts.Core.Common;
using AutoParts.Core.Enums;

namespace AutoParts.Core.Entities.Parts;

public class PartCodeAlias : SoftDeleteEntity
{
    public int PartCodeCatalogItemId { get; set; }
    public PartCodeCatalogItem PartCodeCatalogItem { get; set; } = null!;
    public string Code { get; set; } = string.Empty;
    public string NormalizedCode { get; set; } = string.Empty;
    public PartCodeAliasType AliasType { get; set; }
    public bool IsActive { get; set; } = true;
}
