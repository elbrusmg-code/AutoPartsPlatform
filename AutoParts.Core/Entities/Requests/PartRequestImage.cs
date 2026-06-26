using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Requests;

public class PartRequestImage : SoftDeleteEntity
{
    public int PartRequestId { get; set; }
    public PartRequest PartRequest { get; set; } = null!;

    public string Url { get; set; } = null!;
    public string? PublicId { get; set; }

    public string? AltText { get; set; }

    public bool IsMain { get; set; }
    public int DisplayOrder { get; set; }
}
