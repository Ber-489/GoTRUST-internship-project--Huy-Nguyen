namespace EduPay.Application.Features.Auth.Handlers;

/// Handler lấy thông tin người dùng đang đăng nhập
public class GetCurrentUserHandler : IRequestHandler<GetCurrentUserQuery, UserDto?>
{
    private readonly IAppDbContext _context;
    private readonly ILogger<GetCurrentUserHandler> _logger;

    public GetCurrentUserHandler(IAppDbContext context, ILogger<GetCurrentUserHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<UserDto?> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Getting current user info for UserId: {UserId}", request.UserId);

        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        if (user == null)
        {
            _logger.LogWarning("User not found: {UserId}", request.UserId);
            return null;
        }

        return new UserDto(
            user.Id,
            user.Email,
            user.PhoneNumber,
            user.FullName,
            user.Role.ToString(),
            user.Status == EduPay.Domain.Enums.AccountStatus.Active
        );
    }
}
