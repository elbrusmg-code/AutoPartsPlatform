using AutoParts.Core.Common;

namespace AutoParts.Core.Entities.Payments;

public class PaymentProvider : SoftDeleteEntity
{
    // Example: manual, kapital_bank, pasha_bank, azericard
    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;
    public string? Description { get; set; }

    public bool Supports3DSecure { get; set; }
    public bool IsManual { get; set; }

    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
