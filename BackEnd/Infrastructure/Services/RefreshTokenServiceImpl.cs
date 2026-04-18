namespace EduPay.Infrastructure.Services;

/// Implementation of IRefreshTokenService using IAppDbContext.
public sealed class RefreshTokenServiceImpl : IRefreshTokenService
{
    private readonly IAppDbContext _db;

    public RefreshTokenServiceImpl(IAppDbContext db)
    {
        _db = db;
    }

    public async Task RevokeAsync(string token, CancellationToken cancellationToken = default)
    {
        var rt = await _db.RefreshTokens
            .FirstOrDefaultAsync(x => x.Token == token && !x.IsRevoked, cancellationToken);

        if (rt != null)
        {
            rt.IsRevoked = true;
            rt.RevokedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task RevokeAllAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var tokens = await _db.RefreshTokens
            .Where(x => x.UserId == userId && !x.IsRevoked)
            .ToListAsync(cancellationToken);

        foreach (var rt in tokens)
        {
            rt.IsRevoked = true;
            rt.RevokedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync(cancellationToken);
    }
}
