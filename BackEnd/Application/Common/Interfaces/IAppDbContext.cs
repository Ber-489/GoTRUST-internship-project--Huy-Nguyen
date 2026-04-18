namespace EduPay.Application.Common.Interfaces;

/// <summary>
/// DbContext abstraction for CQRS handlers (clean architecture).
/// Infrastructure provides the EF Core implementation.
/// </summary>
public interface IAppDbContext
{
    DbSet<User> Users { get; }
    DbSet<School> Schools { get; }
    DbSet<Branch> Branches { get; }
    DbSet<AcademicYear> AcademicYears { get; }
    DbSet<GradeLevel> GradeLevels { get; }
    DbSet<Class> Classes { get; }
    DbSet<Student> Students { get; }
    DbSet<Teacher> Teachers { get; }
    DbSet<OtpSession> OtpSessions { get; }
    DbSet<RefreshToken> RefreshTokens { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);
}

