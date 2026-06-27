namespace AutoParts.Business.Common.Models;

public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; set; }

    public static ServiceResult<T> Success(T data, string? message = null)
    {
        return new ServiceResult<T>
        {
            Succeeded = true,
            Data = data,
            Message = message
        };
    }

    public new static ServiceResult<T> Failure(string error)
    {
        return new ServiceResult<T>
        {
            Succeeded = false,
            Errors = new List<string> { error }
        };
    }

    public new static ServiceResult<T> Failure(IEnumerable<string> errors)
    {
        return new ServiceResult<T>
        {
            Succeeded = false,
            Errors = errors.ToList()
        };
    }
}
