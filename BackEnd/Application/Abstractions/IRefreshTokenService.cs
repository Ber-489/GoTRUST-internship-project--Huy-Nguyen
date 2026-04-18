namespace EduPay.Application.Abstractions;

// Service xử lý Refresh Token (revoke khi logout).
public interface IRefreshTokenService
{
    // Thu hồi (revoke) một refresh token cụ thể.
    Task RevokeAsync(string token, CancellationToken cancellationToken = default);

    // Thu hồi toàn bộ refresh token của user (logout all devices).
    Task RevokeAllAsync(Guid userId, CancellationToken cancellationToken = default);
}
