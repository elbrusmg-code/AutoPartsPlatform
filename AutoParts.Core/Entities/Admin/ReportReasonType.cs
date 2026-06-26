using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Admin;

public class ReportReasonType : SoftDeleteEntity
{
    // Example: fake_listing, wrong_price, spam, fraud, duplicate, inappropriate_content.
    public string Code { get; set; } = null!;

    // Default display name. Later translations can be added.
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Report> Reports { get; set; } = new List<Report>();
}
