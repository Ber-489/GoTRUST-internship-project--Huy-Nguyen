namespace EduPay.Application.Features.Auth.Commands;

/// Command dùng để xử lý đăng xuất (Logout).
public sealed record LogoutCommand(
    string? RefreshToken // FE gửi lên nếu có (optional)
) : IRequest;