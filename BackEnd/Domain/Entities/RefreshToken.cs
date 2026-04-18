namespace EduPay.Domain.Entities;

/// Đại diện cho Refresh Token dùng để cấp lại Access Token
public class RefreshToken
{
    /// Id của refresh token
    public Guid Id { get; set; }

    /// Giá trị token (nên lưu dạng hash nếu production)
    public string Token { get; set; } = string.Empty;

    /// Thời điểm hết hạn
    public DateTime ExpiresAt { get; set; }

    /// Thời điểm tạo token
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// Đã bị thu hồi hay chưa
    public bool IsRevoked { get; set; } = false;

    /// Thời điểm bị thu hồi
    public DateTime? RevokedAt { get; set; }

    /// Lý do thu hồi (logout, bị lộ token, v.v.)
    public string? RevokedReason { get; set; }

    /// FK tới User
    public Guid UserId { get; set; }

    /// Navigation tới User
    public User User { get; set; } = null!;

    /// Kiểm tra token còn hợp lệ không
    public bool IsActive => !IsRevoked && DateTime.UtcNow <= ExpiresAt;
}