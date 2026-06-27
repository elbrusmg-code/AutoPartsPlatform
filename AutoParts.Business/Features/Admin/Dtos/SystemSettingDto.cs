namespace AutoParts.Business.Features.Admin.Dtos;

public class SystemSettingDto
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string? Value { get; set; }
    public string? ValueType { get; set; }
    public string? Description { get; set; }
    public bool IsPublic { get; set; }
}
