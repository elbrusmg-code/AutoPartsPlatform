namespace AutoParts.Api.Common.Models;

public class ApiErrorResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = "An unexpected error occurred.";
    public string? ErrorCode { get; set; }
    public string? TraceId { get; set; }
    public string? CorrelationId { get; set; }
    public IDictionary<string, string[]>? Errors { get; set; }
}
