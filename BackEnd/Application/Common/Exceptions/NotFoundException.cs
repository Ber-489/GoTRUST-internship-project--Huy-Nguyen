namespace EduPay.Application.Common.Exceptions;

public class NotFoundException : AppException
{
    public NotFoundException(string message = "Resource not found")
        : base(message, "NOT_FOUND", 404)
    {
    }
}