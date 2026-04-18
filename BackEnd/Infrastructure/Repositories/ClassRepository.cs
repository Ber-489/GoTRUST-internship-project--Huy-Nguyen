namespace EduPay.Infrastructure.Repositories;

public class ClassRepository : IClassRepository
{
    private readonly AppDbContext _context;
    private readonly AsyncRetryPolicy _retryPolicy;

    public ClassRepository(AppDbContext context)
    {
        _context = context;

        // Retry policy (Polly) cho DB call
        _retryPolicy = Policy
            .Handle<Exception>()
            .WaitAndRetryAsync(
                3,
                attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt))
            );
    }

    #region Queries

    public async Task<IEnumerable<Class>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _retryPolicy.ExecuteAsync(async () =>
        {
            return await _context.Classes
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        });
    }

    public async Task<Class?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _retryPolicy.ExecuteAsync(async () =>
        {
            return await _context.Classes
                .Include(c => c.Students)
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        });
    }

    public async Task<IEnumerable<Student>> GetStudentsByClassIdAsync(Guid classId, CancellationToken cancellationToken = default)
    {
        return await _retryPolicy.ExecuteAsync(async () =>
        {
            return await _context.Students
                .AsNoTracking()
                .Where(s => s.ClassRoomId == classId)
                .ToListAsync(cancellationToken);
        });
    }

    public async Task<(IEnumerable<Class> Data, int TotalCount)> GetPagedAsync(
        string? search,
        Guid? gradeId,
        Guid? academicYearId,
        Guid? branchId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        return await _retryPolicy.ExecuteAsync(async () =>
        {
            var query = _context.Classes
                .AsNoTracking()
                .Include(c => c.Branch)
                .Include(c => c.HomeroomTeacher)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(c =>
                    (c.Name != null && c.Name.ToLower().Contains(s)) ||
                    (c.Code != null && c.Code.ToLower().Contains(s)));
            }

            if (gradeId.HasValue)
            {
                var gradeLevel = await _context.GradeLevels.FindAsync(new object[] { gradeId.Value }, cancellationToken);
                if (gradeLevel != null && int.TryParse(System.Text.RegularExpressions.Regex.Match(gradeLevel.Name, @"\d+").Value, out var gradeNum))
                {
                    query = query.Where(c => c.Grade == gradeNum);
                }
            }

            if (academicYearId.HasValue)
            {
                query = query.Where(c => c.AcademicYearId == academicYearId.Value);
            }

            // Cùng quy tắc với danh sách học sinh: branchId có thể là School hoặc Branch.
            if (branchId.HasValue)
            {
                var scopeId = branchId.Value;
                query = query.Where(c => c.BranchId == scopeId
                    || _context.Branches.Any(b => b.Id == c.BranchId && b.SchoolId == scopeId));
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var data = await query
                .OrderBy(c => c.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (data, totalCount);
        });
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _retryPolicy.ExecuteAsync(async () =>
        {
            return await _context.Classes.AnyAsync(c => c.Id == id, cancellationToken);
        });
    }

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken)
    {
        return await _retryPolicy.ExecuteAsync(async () =>
        {
            return await _context.Classes.AnyAsync(c => c.Name == name, cancellationToken);
        });
    }

    public async Task<bool> ExistsByCodeAsync(
        string code,
        Guid? academicYearId,
        Guid? excludeClassId = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedCode = code.Trim();
        return await _context.Classes.AnyAsync(c =>
            c.Code == normalizedCode
            && c.AcademicYearId == academicYearId
            && (!excludeClassId.HasValue || c.Id != excludeClassId.Value), cancellationToken);
    }

    #endregion

    #region Commands

    public async Task AddAsync(Class entity, CancellationToken cancellationToken)
    {
        await _retryPolicy.ExecuteAsync(async () =>
        {
            await _context.Classes.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        });
    }

    public async Task AddRangeAsync(IEnumerable<Class> entities, CancellationToken cancellationToken)
    {
        await _retryPolicy.ExecuteAsync(async () =>
        {
            await _context.Classes.AddRangeAsync(entities, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        });
    }

    public async Task UpdateAsync(Class entity, CancellationToken cancellationToken)
    {
        await _retryPolicy.ExecuteAsync(async () =>
        {
            _context.Classes.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
        });
    }

    public async Task DeleteAsync(Class entity, CancellationToken cancellationToken)
    {
        await _retryPolicy.ExecuteAsync(async () =>
        {
            _context.Classes.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
        });
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _retryPolicy.ExecuteAsync(async () =>
        {
            await _context.SaveChangesAsync(cancellationToken);
        });
    }

    #endregion
}
