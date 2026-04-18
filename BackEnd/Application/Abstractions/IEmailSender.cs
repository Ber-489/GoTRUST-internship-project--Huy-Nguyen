namespace EduPay.Application.Abstractions;

// Abstraction for sending transactional emails such as OTP messages.
public interface IEmailSender
{
    Task SendOtpAsync(string email, string otp, string purpose, CancellationToken cancellationToken);
}
