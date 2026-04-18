namespace EduPay.Application.Common.Exceptions;

public class BadRequestException : AppException
{
    public BadRequestException(string message = "Bad request")
        : base(message, "BAD_REQUEST", 400)
    {
    }
}