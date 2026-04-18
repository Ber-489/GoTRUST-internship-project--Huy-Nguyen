namespace EduPay.Infrastructure.Repositories;

/// OTP repository using AppDbContext.OtpSessions.
public sealed class OtpRepositoryStub : IOtpRepository
{
    private readonly IAppDbContext _db;

    public OtpRepositoryStub(IAppDbContext db) => _db = db;

    public async Task CreateAsync(OtpSession otpSession, CancellationToken ct = default)
    {
        await _db.OtpSessions.AddAsync(otpSession, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<OtpSession?> GetByTargetAndTypeAsync(string target, OtpType type, CancellationToken ct = default)
        => await _db.OtpSessions
            .FirstOrDefaultAsync(x => x.Identifier == target && x.Type == type, ct);

    public async Task<OtpSession?> GetValidOtpAsync(string target, string otpCode, OtpType type, CancellationToken ct = default)
    {
        var session = await GetByTargetAndTypeAsync(target, type, ct);
        if (session == null || session.IsUsed || session.IsExpired()) return null;
        // Simple comparison if OtpHash stores plain for dev; otherwise use hash verify
        if (session.OtpHash != null && session.OtpHash != otpCode) return null;
        return session;
    }

    public async Task MarkAsUsedAsync(Guid otpSessionId, CancellationToken ct = default)
    {
        var s = await _db.OtpSessions.FindAsync(new object[] { otpSessionId }, ct);
        if (s != null) { s.MarkAsUsed(); await _db.SaveChangesAsync(ct); }
    }

    public async Task MarkAsVerifiedAsync(Guid otpSessionId, CancellationToken ct = default)
    {
        var s = await _db.OtpSessions.FindAsync(new object[] { otpSessionId }, ct);
        if (s != null)
        {
            s.VerifiedAt = DateTime.UtcNow;
            s.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
        }
    }

    public async Task DeleteByTargetAndTypeAsync(string target, OtpType type, CancellationToken ct = default)
    {
        var list = await _db.OtpSessions.Where(x => x.Identifier == target && x.Type == type).ToListAsync(ct);
        _db.OtpSessions.RemoveRange(list);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid otpSessionId, CancellationToken ct = default)
    {
        var s = await _db.OtpSessions.FindAsync(new object[] { otpSessionId }, ct);
        if (s != null) { _db.OtpSessions.Remove(s); await _db.SaveChangesAsync(ct); }
    }

    public async Task DeleteExpiredAsync(DateTime utcNow, CancellationToken ct = default)
    {
        var expired = await _db.OtpSessions.Where(x => x.ExpiredAt < utcNow).ToListAsync(ct);
        _db.OtpSessions.RemoveRange(expired);
        await _db.SaveChangesAsync(ct);
    }
}
