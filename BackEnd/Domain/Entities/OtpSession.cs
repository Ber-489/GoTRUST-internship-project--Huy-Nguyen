namespace EduPay.Domain.Entities;

public class OtpSession
{
    public Guid Id { get; set; }

    /// Email hoặc số điện thoại nhận OTP
    public string Identifier { get; set; } = default!;

    /// Loại OTP (Register, ForgotPassword, DeleteAccount...)
    public OtpType Type { get; set; }

    /// OTP đã hash (optional nếu bạn lưu Redis thì có thể null)
    public string? OtpHash { get; set; }

    /// Thời điểm hết hạn OTP
    public DateTime ExpiredAt { get; set; }

    /// Đã sử dụng hay chưa
    public bool IsUsed { get; set; } = false;

    /// Thời điểm đã verify thành công
    public DateTime? VerifiedAt { get; set; }

    /// Số lần nhập sai OTP
    public int RetryCount { get; set; } = 0;

    /// Số lần retry tối đa (config được)
    public int MaxRetry { get; set; } = 5;

    /// Thời điểm tạo
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// Audit
    public DateTime? UpdatedAt { get; set; }

    // ================= BUSINESS METHODS =================

    public bool IsExpired()
        => DateTime.UtcNow > ExpiredAt;

    public bool CanRetry()
        => RetryCount < MaxRetry && !IsExpired() && !IsUsed;

    public void MarkAsUsed()
    {
        IsUsed = true;
        VerifiedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void IncreaseRetry()
    {
        RetryCount++;
        UpdatedAt = DateTime.UtcNow;
    }
}