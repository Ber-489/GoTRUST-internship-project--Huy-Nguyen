namespace EduPay.Application.Features.Auth.Commands;

/// Command: Đổi mật khẩu cho user đã đăng nhập
/// Handler: EduPay.Application.Features.Auth.Handlers.ChangePasswordHandler
public sealed record ChangePasswordCommand(Guid UserId, string OldPassword, string NewPassword) : IRequest;