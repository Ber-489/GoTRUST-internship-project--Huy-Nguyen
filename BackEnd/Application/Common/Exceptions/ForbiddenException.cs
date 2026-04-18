namespace EduPay.Application.Common.Exceptions;

public class ForbiddenException : AppException
{
    public ForbiddenException(string message = "Forbidden")
        : base(message, "FORBIDDEN", 403)
    {
    }
}