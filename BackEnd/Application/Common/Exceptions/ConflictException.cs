namespace EduPay.Application.Common.Exceptions;

public class ConflictException : AppException
{
    public ConflictException(string message = "Conflict")
        : base(message, "CONFLICT", 409)
    {
    }
}