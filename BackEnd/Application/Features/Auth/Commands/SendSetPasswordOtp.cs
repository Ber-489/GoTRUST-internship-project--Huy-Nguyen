namespace EduPay.Application.Features.Auth.Commands;

/// Command gửi OTP cho luồng quên mật khẩu (forgot password).
public sealed record SendSetPasswordOtpCommand(string Email) : IRequest;

/// Handler tạo OTP, lưu vào DB (IOtpRepository) và gửi qua IEmailSender.
public sealed class SendSetPasswordOtpCommandHandler : IRequestHandler<SendSetPasswordOtpCommand>
{
    private readonly IAppDbContext _db;
    private readonly IOtpRepository _otpRepository;
    private readonly IEmailSender _emailSender;
    private readonly IAppLogger<SendSetPasswordOtpCommandHandler> _logger;

    public SendSetPasswordOtpCommandHandler(
        IAppDbContext db,
        IOtpRepository otpRepository,
        IEmailSender emailSender,
        IAppLogger<SendSetPasswordOtpCommandHandler> logger)
    {
        _db = db;
        _otpRepository = otpRepository;
        _emailSender = emailSender;
        _logger = logger;
    }

    public async Task Handle(SendSetPasswordOtpCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        _logger.Information($"[SendSetPasswordOtp] Request OTP for {email}");

        // 1. Kiểm tra user tồn tại
        var user = await _db.Users
            .FirstOrDefaultAsync(x => x.Email == email, cancellationToken);

        if (user is null)
        {
            _logger.Warning($"[SendSetPasswordOtp] User not found: {email}");
            throw new Exception("Tài khoản không tồn tại.");
        }

        // 2. Xóa OTP cũ (nếu có) để tránh trùng
        await _otpRepository.DeleteByTargetAndTypeAsync(email, OtpType.ForgotPassword, cancellationToken);

        // 3. Tạo OTP 6 chữ số
        var otp = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
        var expiredAt = DateTime.UtcNow.AddMinutes(5);

        var session = new OtpSession
        {
            Id = Guid.NewGuid(),
            Identifier = email,
            Type = OtpType.ForgotPassword,
            OtpHash = otp, // Plain OTP cho dev (stub); production nên hash
            ExpiredAt = expiredAt,
            IsUsed = false,
            MaxRetry = 5,
            RetryCount = 0
        };

        await _otpRepository.CreateAsync(session, cancellationToken);

        await _emailSender.SendOtpAsync(email, otp, "quen-mat-khau", cancellationToken);
        _logger.Information("[SendSetPasswordOtp] OTP sent to {Email}", email);
    }
}
