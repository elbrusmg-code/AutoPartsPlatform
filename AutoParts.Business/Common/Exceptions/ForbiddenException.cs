namespace AutoParts.Business.Common.Exceptions;

public class ForbiddenException : BusinessException
{
    public ForbiddenException(string message = "You do not have permission to perform this action.")
        : base(message)
    {
    }
}
