namespace EduPay.Application.Features.Auth.Commands;

/// Command dùng để verify OTP trong luồng đăng ký / quên mật khẩu
public sealed record VerifyOtpCommand(
    string Email,
    string Otp,
    string OtpType // "register" | "forgot"
) : IRequest<bool>;

/// Handler xử lý verify OTP
public sealed class VerifyOtpCommandHandler : IRequestHandler<VerifyOtpCommand, bool>
{
    private readonly IOtpRepository _otpRepository;

    public VerifyOtpCommandHandler(IOtpRepository otpRepository)
    {
        _otpRepository = otpRepository;
    }

    public async Task<bool> Handle(VerifyOtpCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var otpType = request.OtpType.Trim().ToLowerInvariant() switch
        {
            "register" => OtpType.Register,
            "forgot" => OtpType.ForgotPassword,
            _ => throw new InvalidOperationException("Loại OTP không hợp lệ.")
        };

        var session = await _otpRepository.GetValidOtpAsync(email, request.Otp, otpType, cancellationToken);
        if (session is null)
        {
            return false;
        }

        await _otpRepository.MarkAsVerifiedAsync(session.Id, cancellationToken);
        return true;
    }
}
