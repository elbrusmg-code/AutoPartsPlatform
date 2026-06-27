namespace AutoParts.Business.Features.Admin.Dtos;

public class UpdateSystemSettingRequest
{
    public int AdminUserId { get; set; }
    public string Value { get; set; } = string.Empty;
}
