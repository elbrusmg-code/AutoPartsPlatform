namespace AutoParts.Api.Common.Models;

public class ApiValidationErrorResponse : ApiErrorResponse
{
    public ApiValidationErrorResponse()
    {
        Message = "Validation failed.";
        ErrorCode = "validation_failed";
        Errors = new Dictionary<string, string[]>();
    }
}
