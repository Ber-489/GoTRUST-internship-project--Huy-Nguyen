namespace EduPay.Application.Features.Auth.Handlers;

/// Handler xử lý logout
/// - Xóa refresh token khỏi DB / Redis
/// - Đảm bảo user không thể dùng lại token cũ
public sealed class LogoutHandler : IRequestHandler<
    EduPay.Application.Features.Auth.Commands.LogoutCommand>
{
    private readonly IRefreshTokenService _refreshTokenService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAppLogger<LogoutHandler> _logger;

    public LogoutHandler(
        IRefreshTokenService refreshTokenService,
        ICurrentUserService currentUserService,
        IAppLogger<LogoutHandler> logger)
    {
        _refreshTokenService = refreshTokenService;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    public async Task Handle(
        EduPay.Application.Features.Auth.Commands.LogoutCommand request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;

        if (!userId.HasValue)
        {
            _logger.Warning("Logout failed: User not authenticated");
            return;
        }

        // Revoke refresh token nếu có truyền lên
        if (!string.IsNullOrEmpty(request.RefreshToken))
        {
            await _refreshTokenService.RevokeAsync(request.RefreshToken, cancellationToken);
        }
        else
        {
            await _refreshTokenService.RevokeAllAsync(userId.Value, cancellationToken);
        }

        _logger.Information("User {UserId} logged out successfully", userId.Value);
    }
}