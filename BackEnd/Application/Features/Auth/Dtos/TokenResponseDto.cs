namespace EduPay.Application.Features.Auth.Dtos;

/// Response payload for authentication tokens.
/// Dùng cho login + refresh token.
public sealed record TokenResponseDto
(
    string AccessToken,          // JWT dùng để gọi API
    string RefreshToken,         // Token dùng để refresh khi access token hết hạn
    DateTime AccessTokenExpiresAt,  // Thời điểm hết hạn access token (UTC)
    DateTime RefreshTokenExpiresAt  // Thời điểm hết hạn refresh token (UTC)
);