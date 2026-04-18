namespace EduPay.Application.Features.Auth.Queries;

/// Query lấy thông tin user hiện tại (đã đăng nhập)
/// <param name="UserId">Id của user lấy từ JWT token</param>
public sealed record GetCurrentUserQuery(Guid UserId) : IRequest<UserDto>;