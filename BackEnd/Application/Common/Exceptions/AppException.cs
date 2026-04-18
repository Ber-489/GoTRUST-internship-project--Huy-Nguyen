namespace EduPay.Application.Common.Exceptions;

// Base exception cho toàn bộ hệ thống
public class AppException : Exception
{
    public string Code { get; }
    public int StatusCode { get; }

    public AppException(string message, string code = "APP_ERROR", int statusCode = 400)
        : base(message)
    {
        Code = code;
        StatusCode = statusCode;
    }
}