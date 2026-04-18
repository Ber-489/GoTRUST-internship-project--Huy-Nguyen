namespace EduPay.Application.Features.Auth.Commands;

/// Completes the register flow after OTP verification.
public sealed record CompleteRegisterCommand(string Email, string NewPassword) : IRequest;

public sealed class CompleteRegisterCommandHandler : IRequestHandler<CompleteRegisterCommand>
{
    private readonly IAppDbContext _db;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IOtpRepository _otpRepository;
    private readonly IAppLogger<CompleteRegisterCommandHandler> _logger;

    public CompleteRegisterCommandHandler(
        IAppDbContext db,
        IPasswordHasher passwordHasher,
        IOtpRepository otpRepository,
        IAppLogger<CompleteRegisterCommandHandler> logger)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _otpRepository = otpRepository;
        _logger = logger;
    }

    public async Task Handle(CompleteRegisterCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var exists = await _db.Users.AnyAsync(x => x.Email == email, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException("Email đã tồn tại trong hệ thống.");
        }

        var otpSession = await _otpRepository.GetByTargetAndTypeAsync(email, OtpType.Register, cancellationToken);
        if (otpSession is null || otpSession.IsUsed || otpSession.IsExpired() || otpSession.VerifiedAt is null)
        {
            throw new InvalidOperationException("OTP đăng ký chưa được xác thực hoặc đã hết hạn.");
        }

        var fullName = email.Split('@')[0];
        var user = new User
        {
            Email = email,
            FullName = string.IsNullOrWhiteSpace(fullName) ? "Người dùng EduPay" : fullName,
            PasswordHash = _passwordHasher.Hash(request.NewPassword),
            Role = UserRole.Parent,
            Status = AccountStatus.Active,
            IsVerified = true,
            PhoneNumber = null,
        };

        await _db.Users.AddAsync(user, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
        await _otpRepository.MarkAsUsedAsync(otpSession.Id, cancellationToken);

        _logger.Information("[CompleteRegister] Created account for {Email}", email);
    }
}
