namespace EduPay.Application.Common.Interfaces;

/// Service dùng để lấy thông tin user hiện tại từ context (JWT / HttpContext)
public interface ICurrentUserService
{
    /// Id của user hiện tại
    Guid? UserId { get; }

    /// Email của user hiện tại
    string? Email { get; }

    /// Số điện thoại của user hiện tại
    string? Phone { get; }

    /// Role của user (Admin, Teacher, ...)
    string? Role { get; }

    /// <summary>
    /// Kiểm tra user đã đăng nhập hay chưa
    /// </summary>
    bool IsAuthenticated { get; }
}