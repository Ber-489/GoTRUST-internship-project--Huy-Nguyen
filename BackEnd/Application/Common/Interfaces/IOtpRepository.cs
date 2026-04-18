namespace EduPay.Application.Common.Interfaces;

/// Repository xử lý lưu trữ và truy vấn OTP session.
/// Dùng cho các luồng: đăng ký, quên mật khẩu, xác thực tài khoản.
public interface IOtpRepository
{
    /// Tạo mới một OTP session
    Task CreateAsync(OtpSession otpSession, CancellationToken cancellationToken = default);

    /// Lấy OTP session theo email/phone và loại OTP
    Task<OtpSession?> GetByTargetAndTypeAsync(
        string target, 
        OtpType type, 
        CancellationToken cancellationToken = default);

    /// Lấy OTP session theo mã OTP (dùng cho verify)
    Task<OtpSession?> GetValidOtpAsync(
        string target,
        string otpCode,
        OtpType type,
        CancellationToken cancellationToken = default);

    /// Đánh dấu OTP đã được sử dụng (tránh reuse)
    Task MarkAsUsedAsync(Guid otpSessionId, CancellationToken cancellationToken = default);

    /// Đánh dấu OTP đã xác thực thành công để dùng cho bước tiếp theo.
    Task MarkAsVerifiedAsync(Guid otpSessionId, CancellationToken cancellationToken = default);

    /// Xóa OTP theo target + type (dùng khi tạo OTP mới để tránh trùng)
    Task DeleteByTargetAndTypeAsync(
        string target, 
        OtpType type, 
        CancellationToken cancellationToken = default);

    /// Xóa OTP theo Id
    Task DeleteAsync(Guid otpSessionId, CancellationToken cancellationToken = default);

    /// Xóa toàn bộ OTP đã hết hạn (dùng cho Hangfire job)
    Task DeleteExpiredAsync(DateTime utcNow, CancellationToken cancellationToken = default);
}
