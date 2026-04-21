namespace EduPay.Infrastructure.Data;

/// EF Core DbContext for EduPay (PostgreSQL in production).
public sealed class AppDbContext : DbContext, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Auth / users
    public DbSet<User> Users => Set<User>();

    // School & declarations
    public DbSet<School> Schools => Set<School>();
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<AcademicYear> AcademicYears => Set<AcademicYear>();
    public DbSet<GradeLevel> GradeLevels => Set<GradeLevel>();
    public DbSet<Class> Classes => Set<Class>();

    // Auth - OTP & RefreshToken
    public DbSet<OtpSession> OtpSessions => Set<OtpSession>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    // Profiles
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Teacher> Teachers => Set<Teacher>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Important: keep table names stable and readable.
        modelBuilder.HasDefaultSchema("edupay");

        // Unique constraints to prevent duplicated business codes.
        modelBuilder.Entity<User>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<Student>().HasIndex(x => x.StudentCode);
        modelBuilder.Entity<Teacher>().HasIndex(x => new { x.TeacherCode, x.AcademicYearId, x.SchoolId }).IsUnique();
        modelBuilder.Entity<Class>().HasIndex(x => new { x.Code, x.AcademicYearId }).IsUnique();

        modelBuilder.Entity<AcademicYear>()
            .HasOne<Branch>()
            .WithMany()
            .HasForeignKey(x => x.BranchId)
            .OnDelete(DeleteBehavior.Restrict);

        base.OnModelCreating(modelBuilder);
    }
}
