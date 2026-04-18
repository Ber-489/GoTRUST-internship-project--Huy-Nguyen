namespace EduPay.Application.Features.Auth.Handlers;

/// Handler để làm mới access token sử dụng refresh token
public class RefreshTokenHandler : IRequestHandler<RefreshTokenCommand, TokenResponseDto>
{
    private readonly IAppDbContext _context;
    private readonly IJwtService _jwtService;
    private readonly IAppLogger<RefreshTokenHandler> _logger;

    public RefreshTokenHandler(
        IAppDbContext context,
        IJwtService jwtService,
        IAppLogger<RefreshTokenHandler> logger)
    {
        _context = context;
        _jwtService = jwtService;
        _logger = logger;
    }

    public async Task<TokenResponseDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        _logger.Information("RefreshToken requested");

        // Tìm refresh token trong DB
        var storedToken = await _context.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.Token == request.Token && !rt.IsRevoked, cancellationToken);

        if (storedToken == null || storedToken.ExpiresAt < DateTime.UtcNow)
        {
            _logger.Warning("Invalid or expired refresh token");
            throw new UnauthorizedAccessException("Invalid or expired refresh token.");
        }

        var user = storedToken.User;

        // Revoke old refresh token
        storedToken.IsRevoked = true;

        // Tạo tokens mới
                var newAccessToken = _jwtService.GenerateAccessToken(user);
        var newRefreshToken = new RefreshToken
        {
            Token = Guid.NewGuid().ToString("N"),
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            IsRevoked = false
        };

        _context.RefreshTokens.Add(newRefreshToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.Information("Token refreshed successfully for user {UserId}", user.Id);

        var accessExpiresAt = DateTime.UtcNow.AddMinutes(15);
        return new TokenResponseDto(newAccessToken, newRefreshToken.Token, accessExpiresAt, newRefreshToken.ExpiresAt);
    }
}