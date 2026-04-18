namespace EduPay.Application.Features.Auth.Commands;

/// Command: Set new password after OTP verification
public sealed record SetPasswordCommand(
    string Email,
    string NewPassword
) : IRequest;

/// Handler
public sealed class SetPasswordCommandHandler : IRequestHandler<SetPasswordCommand>
{
    private readonly IAppDbContext _db;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IOtpRepository _otpRepository;
    private readonly IAppLogger<SetPasswordCommandHandler> _logger;

    public SetPasswordCommandHandler(
        IAppDbContext db,
        IPasswordHasher passwordHasher,
        IOtpRepository otpRepository,
        IAppLogger<SetPasswordCommandHandler> logger)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _otpRepository = otpRepository;
        _logger = logger;
    }

    public async Task Handle(SetPasswordCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        _logger.Information($"[SetPassword] Start reset password for {email}");

        // 1. Check user tồn tại
        var user = await _db.Users
            .FirstOrDefaultAsync(x => x.Email == email, cancellationToken);

        if (user is null)
        {
            _logger.Warning($"[SetPassword] User not found: {email}");
            throw new Exception("Tài khoản không tồn tại.");
        }

        var otpSession = await _otpRepository.GetByTargetAndTypeAsync(email, OtpType.ForgotPassword, cancellationToken);
        if (otpSession is null || otpSession.IsUsed || otpSession.IsExpired() || otpSession.VerifiedAt is null)
        {
            _logger.Warning($"[SetPassword] OTP not verified for {email}");
            throw new Exception("OTP chưa được xác thực hoặc đã hết hạn.");
        }

        // 3. Hash password mới
        var passwordHash = _passwordHasher.Hash(request.NewPassword);

        // 4. Update password
        user.PasswordHash = passwordHash;
        user.UpdatedAtUtc = DateTime.UtcNow;

        // 5. Invalidate OTP sau khi dùng
        await _otpRepository.MarkAsUsedAsync(otpSession.Id, cancellationToken);

        await _db.SaveChangesAsync(cancellationToken);

        _logger.Information($"[SetPassword] Reset password success for {email}");
    }
}
