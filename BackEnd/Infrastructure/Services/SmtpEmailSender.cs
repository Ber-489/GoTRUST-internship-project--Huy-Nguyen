namespace EduPay.Infrastructure.Services;

/// SMTP implementation for sending OTP emails.
public sealed class SmtpEmailSender : IEmailSender
{
    private readonly SmtpOptions _options;
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(IOptions<SmtpOptions> options, ILogger<SmtpEmailSender> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public async Task SendOtpAsync(string email, string otp, string purpose, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.Host) ||
            string.IsNullOrWhiteSpace(_options.FromEmail) ||
            string.IsNullOrWhiteSpace(_options.UserName) ||
            string.IsNullOrWhiteSpace(_options.Password))
        {
            throw new InvalidOperationException(
                "SMTP chưa được cấu hình cho môi trường hiện tại. Hãy cấu hình phần Smtp bằng appsettings tương ứng hoặc environment variables.");
        }

        var subject = purpose == "dang-ky"
            ? "Ma OTP dang ky tai khoan EduPay"
            : "Ma OTP khoi phuc mat khau EduPay";

        var body = $"""
            Xin chao,

            Ma OTP cua ban la: {otp}
            Ma co hieu luc trong 5 phut.

            Neu ban khong thuc hien thao tac nay, vui long bo qua email nay.

            EduPay
            """;

        using var message = new MailMessage
        {
            From = new MailAddress(_options.FromEmail, _options.FromName),
            Subject = subject,
            Body = body,
            IsBodyHtml = false,
        };
        message.To.Add(email);

        using var client = new SmtpClient(_options.Host, _options.Port)
        {
            EnableSsl = _options.EnableSsl,
            Credentials = new NetworkCredential(_options.UserName, _options.Password),
        };

        cancellationToken.ThrowIfCancellationRequested();
        await client.SendMailAsync(message, cancellationToken);
        _logger.LogInformation("OTP email sent to {Email} for {Purpose}", email, purpose);
    }
}
