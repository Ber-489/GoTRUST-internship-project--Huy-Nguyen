namespace EduPay.Application.Features.Auth.Dtos;

/// Response payload trả về sau khi đăng nhập thành công.
/// Bao gồm access token, refresh token và thông tin user.
public sealed record LoginResponseDto
(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAt,
    UserDto User
);