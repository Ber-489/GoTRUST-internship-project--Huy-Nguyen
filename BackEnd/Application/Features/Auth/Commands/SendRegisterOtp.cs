namespace EduPay.Application.Features.Auth.Commands;

/// Command dùng để gửi OTP cho luồng đăng ký tài khoản.
/// <param name="Email">Email người dùng đăng ký</param>
public sealed record SendRegisterOtpCommand(string Email) : IRequest;

/// Handler xử lý logic gửi OTP đăng ký.
public sealed class SendRegisterOtpCommandHandler : IRequestHandler<SendRegisterOtpCommand>
{
    private readonly IAppDbContext _db;
    private readonly IOtpRepository _otpRepository;
    private readonly IEmailSender _emailSender;
    private readonly IAppLogger<SendRegisterOtpCommandHandler> _logger;

    public SendRegisterOtpCommandHandler(
        IAppDbContext db,
        IOtpRepository otpRepository,
        IEmailSender emailSender,
        IAppLogger<SendRegisterOtpCommandHandler> logger)
    {
        _db = db;
        _otpRepository = otpRepository;
        _emailSender = emailSender;
        _logger = logger;
    }

    public async Task Handle(SendRegisterOtpCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        _logger.Information("[SendRegisterOtp] Request OTP for {Email}", email);

        var exists = await _db.Users.AnyAsync(x => x.Email == email, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException("Email này đã được đăng ký.");
        }

        await _otpRepository.DeleteByTargetAndTypeAsync(email, OtpType.Register, cancellationToken);

        var otp = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
        var session = new OtpSession
        {
            Id = Guid.NewGuid(),
            Identifier = email,
            Type = OtpType.Register,
            OtpHash = otp,
            ExpiredAt = DateTime.UtcNow.AddMinutes(5),
            IsUsed = false,
            MaxRetry = 5,
            RetryCount = 0
        };

        await _otpRepository.CreateAsync(session, cancellationToken);
        await _emailSender.SendOtpAsync(email, otp, "dang-ky", cancellationToken);
        _logger.Information("[SendRegisterOtp] OTP sent to {Email}", email);
    }
}
