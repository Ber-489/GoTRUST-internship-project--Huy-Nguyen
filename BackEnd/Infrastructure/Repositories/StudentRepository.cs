namespace EduPay.Infrastructure.Repositories;

/// Repository xử lý Student (EF Core + Polly retry)
public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _context;
    private readonly AsyncRetryPolicy _retryPolicy;

    public StudentRepository(AppDbContext context)
    {
        _context = context;

        // Retry policy cho DB (3 lần nếu fail)
        _retryPolicy = Policy
            .Handle<Exception>()
            .WaitAndRetryAsync(3, retryAttempt =>
                TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
    }

    /// Lấy danh sách học sinh (có phân trang + search)
    public async Task<(IEnumerable<Student> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? search,
        Guid? academicYearId,
        Guid? branchId,
        string? status,
        string? className,
        CancellationToken cancellationToken = default)
    {
        return await GetStudentsInternalAsync(search, academicYearId, branchId, status, className, pageNumber, pageSize, cancellationToken);
    }

    private async Task<(IEnumerable<Student>, int)> GetStudentsInternalAsync(
        string? search,
        Guid? academicYearId,
        Guid? branchId,
        string? status,
        string? className,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        return await _retryPolicy.ExecuteAsync(async () =>
        {
            var query = _context.Students
                .Include(x => x.ClassRoom)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x =>
                    x.FullName.Contains(search) ||
                    x.StudentCode.Contains(search));
            }

            if (academicYearId.HasValue)
            {
                query = query.Where(x => x.ClassRoom != null && x.ClassRoom.AcademicYearId == academicYearId.Value);
            }

            // Topbar có thể gửi id của School (mục "trường tổng") hoặc id của Branch (cơ sở).
            // ClassRoom.BranchId luôn là FK tới Branch, nên phải map SchoolId -> các Branch con.
            if (branchId.HasValue)
            {
                var scopeId = branchId.Value;
                query = query.Where(x => x.ClassRoom != null
                    && (x.ClassRoom.BranchId == scopeId
                        || _context.Branches.Any(b => b.Id == x.ClassRoom.BranchId && b.SchoolId == scopeId)));
            }

            if (!string.IsNullOrWhiteSpace(className))
            {
                var normalizedClassName = className.Trim().ToLowerInvariant();
                query = query.Where(x => x.ClassRoom != null && x.ClassRoom.Name.ToLower().Contains(normalizedClassName));
            }

            var statusValue = ParseStudentStatus(status);
            if (statusValue.HasValue)
            {
                query = query.Where(x => x.Status == statusValue.Value);
            }

            var total = await query.CountAsync(cancellationToken);

            var data = await query
                .OrderByDescending(x => x.CreatedAtUtc)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (data, total);
        });
    }

    /// Lấy danh sách học sinh (có phân trang + search) - cho interface GetStudentsAsync
    public async Task<PaginationResponse<Student>> GetStudentsAsync(
        PaginationRequest request,
        string? search,
        CancellationToken cancellationToken = default)
    {
        var (items, total) = await GetStudentsInternalAsync(search, null, null, null, null, request.PageNumber, request.PageSize, cancellationToken);
        return new PaginationResponse<Student>(items, total, request.PageNumber, request.PageSize);
    }

    private static StudentStatus? ParseStudentStatus(string? status)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            return null;
        }

        return status.Trim().ToLowerInvariant() switch
        {
            "active" or "đang học" or "hoạt động" => StudentStatus.Active,
            "inactive" or "đã nghỉ" => StudentStatus.Inactive,
            "suspended" or "tạm dừng" => StudentStatus.Suspended,
            "graduated" or "đã tốt nghiệp" => StudentStatus.Graduated,
            _ => Enum.TryParse<StudentStatus>(status, true, out var parsed) ? parsed : null,
        };
    }

    /// Lấy chi tiết học sinh theo Id
    public async Task<Student?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _retryPolicy.ExecuteAsync(async () =>
        {
            return await _context.Students
                .Include(x => x.ClassRoom)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        });
    }

    /// Tạo mới học sinh
    public async Task AddAsync(Student student, CancellationToken cancellationToken = default)
    {
        await _retryPolicy.ExecuteAsync(async () =>
        {
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
        });
    }

    /// Cập nhật học sinh
    public async Task UpdateAsync(Student student, CancellationToken cancellationToken = default)
    {
        await _retryPolicy.ExecuteAsync(async () =>
        {
            _context.Students.Update(student);
            await _context.SaveChangesAsync(cancellationToken);
        });
    }

    /// Xóa học sinh
    public async Task DeleteAsync(Student student, CancellationToken cancellationToken = default)
    {
        await _retryPolicy.ExecuteAsync(async () =>
        {
            _context.Students.Remove(student);
            await _context.SaveChangesAsync(cancellationToken);
        });
    }

    /// Xóa nhiều học sinh
    public async Task DeleteRangeAsync(List<Student> students, CancellationToken cancellationToken = default)
    {
        await _retryPolicy.ExecuteAsync(async () =>
        {
            _context.Students.RemoveRange(students);
            await _context.SaveChangesAsync();
        });
    }

    /// Thêm nhiều học sinh (import từ Excel)
    public async Task AddRangeAsync(List<Student> students, CancellationToken cancellationToken = default)
    {
        await _retryPolicy.ExecuteAsync(async () =>
        {
            await _context.Students.AddRangeAsync(students);
            await _context.SaveChangesAsync();
        });
    }

    /// Lấy danh sách học sinh theo danh sách Id
    public async Task<List<Student>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default)
    {
        var idList = ids.ToList();
        if (idList.Count == 0) return new List<Student>();
        return await _context.Students
            .Where(s => idList.Contains(s.Id))
            .ToListAsync(cancellationToken);
    }

    /// Kiểm tra tồn tại học sinh theo Id
    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Students.AnyAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsByStudentCodeAsync(
        string studentCode,
        Guid branchId,
        Guid? excludeStudentId = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(studentCode))
        {
            return false;
        }

        var normalized = studentCode.Trim();
        return await _context.Students.AnyAsync(x =>
            x.StudentCode == normalized
            && !x.IsDeleted
            && x.ClassRoom != null
            && x.ClassRoom.BranchId == branchId
            && (!excludeStudentId.HasValue || x.Id != excludeStudentId.Value),
            cancellationToken);
    }

    /// Lưu thay đổi xuống DB
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
