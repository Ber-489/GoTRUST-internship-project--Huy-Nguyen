namespace EduPay.Application.Common.Interfaces;

// Service chịu trách nhiệm xử lý JWT:
// - Tạo access token
// - Tạo refresh token
// - Validate token
// - Lấy thông tin từ token
public interface IJwtService
{
    /// Tạo JWT access token cho user
    /// <param name="user">Thông tin user</param>
    /// <returns>Access token string</returns>
    string GenerateAccessToken(User user);

    /// Tạo refresh token (random string).
    /// <returns>RefreshToken entity</returns>
    RefreshToken GenerateRefreshToken();

    /// Parse JWT token để lấy principal; adapter hiện tại có thể chưa hỗ trợ đầy đủ.
    /// <param name="token">JWT token</param>
    /// <returns>ClaimsPrincipal nếu hợp lệ, null nếu không hợp lệ</returns>
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);

    /// Lấy userId từ JWT token (nếu implementation hỗ trợ).
    /// <param name="token">JWT token</param>
    /// <returns>UserId nếu có</returns>
    Guid? GetUserIdFromToken(string token);

    /// Lấy email từ JWT token (nếu implementation hỗ trợ).
    /// <param name="token">JWT token</param>
    /// <returns>Email nếu có</returns>
    string? GetEmailFromToken(string token);
}