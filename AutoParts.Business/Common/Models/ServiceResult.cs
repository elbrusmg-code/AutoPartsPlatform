namespace AutoParts.Business.Common.Models;

public class ServiceResult
{
    public bool Succeeded { get; set; }
    public string? Message { get; set; }
    public List<string> Errors { get; set; } = new();

    public static ServiceResult Success(string? message = null)
    {
        return new ServiceResult
        {
            Succeeded = true,
            Message = message
        };
    }

    public static ServiceResult Failure(string error)
    {
        return new ServiceResult
        {
            Succeeded = false,
            Errors = new List<string> { error }
        };
    }

    public static ServiceResult Failure(IEnumerable<string> errors)
    {
        return new ServiceResult
        {
            Succeeded = false,
            Errors = errors.ToList()
        };
    }
}
