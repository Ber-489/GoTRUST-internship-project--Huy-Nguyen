namespace EduPay.Application.Features.Auth.Commands;

/// Refresh access token using a valid refresh token.
public sealed record RefreshTokenCommand(string Token) : IRequest<TokenResponseDto>;

/// Handler implementation is placed in `Features/Auth/Handlers/RefreshTokenHandler.cs`
/// to match required tree.

