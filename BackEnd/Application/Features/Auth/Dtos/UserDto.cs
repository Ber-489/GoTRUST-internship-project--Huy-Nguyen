namespace EduPay.Application.Features.Auth.Dtos;

/// Thông tin user trả về sau khi login hoặc gọi API /me
public sealed record UserDto
(
    Guid Id,                // Id của user
    string Email,           // Email đăng nhập
    string? PhoneNumber,    // Số điện thoại (nullable)
    string FullName,        // Tên đầy đủ
    string Role,            // Vai trò (Admin, Teacher, Parent,...)
    bool IsActive           // Trạng thái hoạt động
);