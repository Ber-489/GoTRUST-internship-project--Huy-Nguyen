using EduPay.Application.Common.Interfaces;
using EduPay.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EduPay.Api.Infrastructure;

// Periodic cleanup job for expired OTP sessions.
public sealed class OtpCleanupRecurringJob
{
    private readonly AppDbContext _dbContext;
    private readonly ICacheService _cacheService;
    private readonly ILogger<OtpCleanupRecurringJob> _logger;

    public OtpCleanupRecurringJob(
        AppDbContext dbContext,
        ICacheService cacheService,
        ILogger<OtpCleanupRecurringJob> logger)
    {
        _dbContext = dbContext;
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task ExecuteAsync()
    {
        var now = DateTime.UtcNow;
        var expiredOtps = await _dbContext.OtpSessions
            .Where(x => x.ExpiredAt <= now)
            .ToListAsync();

        if (expiredOtps.Count == 0)
        {
            _logger.LogInformation("[OtpCleanupRecurringJob] No expired OTP sessions found.");
            return;
        }

        _dbContext.OtpSessions.RemoveRange(expiredOtps);
        await _dbContext.SaveChangesAsync();

        // Best-effort cache cleanup if OTP-related keys are cached.
        await _cacheService.RemoveByPatternAsync("otp:*");

        _logger.LogInformation(
            "[OtpCleanupRecurringJob] Deleted {Count} expired OTP sessions at {NowUtc}.",
            expiredOtps.Count,
            now);
    }
}
