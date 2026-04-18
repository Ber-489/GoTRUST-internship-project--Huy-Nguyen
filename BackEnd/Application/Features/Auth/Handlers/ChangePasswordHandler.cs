namespace EduPay.Application.Features.Auth.Handlers;

/// Handler for changing password of the current user.
public sealed class ChangePasswordHandler : IRequestHandler<ChangePasswordCommand>
{
    private readonly IAppDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly IAppLogger<ChangePasswordHandler> _logger;

    public ChangePasswordHandler(
        IAppDbContext db,
        IPasswordHasher hasher,
        IAppLogger<ChangePasswordHandler> logger)
    {
        _db = db;
        _hasher = hasher;
        _logger = logger;
    }

    public async Task Handle(ChangePasswordCommand request, CancellationToken ct)
    {
        _logger.Information("ChangePassword started for UserId: {UserId}", request.UserId);

        var user = await _db.Users
            .FirstOrDefaultAsync(x => x.Id == request.UserId, ct);

        if (user is null)
        {
            _logger.Warning("User not found when changing password. UserId: {UserId}", request.UserId);
            throw new InvalidOperationException("Unauthorized.");
        }

        // Verify old password
        var isValidPassword = _hasher.Verify(request.OldPassword, user.PasswordHash);
        if (!isValidPassword)
        {
            _logger.Warning("Invalid old password for UserId: {UserId}", request.UserId);
            throw new InvalidOperationException("Old password is incorrect.");
        }

        // Hash new password
        user.PasswordHash = _hasher.Hash(request.NewPassword);
        user.UpdatedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        _logger.Information("ChangePassword success for UserId: {UserId}", request.UserId);
    }
}

