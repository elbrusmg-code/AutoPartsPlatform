namespace AutoParts.Business.Common.Exceptions;

public class UnauthorizedException : BusinessException
{
    public UnauthorizedException(string message = "Authentication is required.")
        : base(message)
    {
    }
}
