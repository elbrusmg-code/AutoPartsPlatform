namespace AutoParts.Business.Features.Monetization.Dtos;

public class PaymentProviderDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public bool IsManual { get; set; }
    public bool Supports3DSecure { get; set; }
}
