namespace AutoParts.Api.Common.Options;

public class AdminBootstrapOptions
{
    public bool Enabled { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = "System Administrator";
    public string? PhoneNumber { get; set; }
    public string Role { get; set; } = "SuperAdmin";
}
