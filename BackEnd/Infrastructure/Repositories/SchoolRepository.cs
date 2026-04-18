namespace EduPay.Infrastructure.Repositories;

/// Repository xử lý School + Branch
/// Có retry policy bằng Polly để tránh lỗi transient DB
public class SchoolRepository : ISchoolRepository
{
    private readonly AppDbContext _context;
    private readonly AsyncRetryPolicy _retryPolicy;

    public SchoolRepository(AppDbContext context)
    {
        _context = context;

        _retryPolicy = Policy
            .Handle<Exception>()
            .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(2));
    }

    #region School

    public async Task<School?> GetSchoolAsync(CancellationToken cancellationToken = default)
    {
        return await _retryPolicy.ExecuteAsync(async () =>
            await _context.Schools
                .Include(s => s.Branches)
                .Where(s => !s.IsDeleted)
                .OrderByDescending(s => s.IsPrimary)
                .ThenBy(s => s.Name)
                .FirstOrDefaultAsync(cancellationToken));
    }

    public async Task<bool> IsSchoolCodeExistsAsync(string code, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Schools.Where(s => s.Code == code);
        if (excludeId.HasValue) query = query.Where(s => s.Id != excludeId.Value);
        return await query.AnyAsync(cancellationToken);
    }

    public async Task UpdateSchoolAsync(School school, CancellationToken cancellationToken = default)
    {
        await _retryPolicy.ExecuteAsync(async () =>
        {
            var trackedSchool = _context.ChangeTracker.Entries<School>()
                .FirstOrDefault(x => x.Entity.Id == school.Id)?
                .Entity;

            if (trackedSchool == null)
            {
                trackedSchool = await _context.Schools
                    .Include(x => x.Branches)
                    .FirstOrDefaultAsync(x => x.Id == school.Id, cancellationToken);

                if (trackedSchool == null)
                {
                    throw new KeyNotFoundException("School not found");
                }

                _context.Entry(trackedSchool).CurrentValues.SetValues(school);
            }

            await _context.SaveChangesAsync(cancellationToken);
        });
    }

    #endregion

    #region Branch

    public async Task<List<Branch>> GetBranchesAsync(CancellationToken cancellationToken = default)
    {
        return await _retryPolicy.ExecuteAsync(async () =>
            await _context.Branches
                .AsNoTracking()
                .ToListAsync(cancellationToken));
    }

    public async Task<bool> IsBranchCodeExistsAsync(string code, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Branches.Where(b => b.Code == code);
        if (excludeId.HasValue) query = query.Where(b => b.Id != excludeId.Value);
        return await query.AnyAsync(cancellationToken);
    }

    public async Task<bool> IsBranchInUseAsync(Guid branchId, CancellationToken cancellationToken = default)
    {
        return await _context.Classes.AnyAsync(c => c.BranchId == branchId, cancellationToken);
    }

    public async Task<Branch?> GetBranchByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _retryPolicy.ExecuteAsync(async () =>
            await _context.Branches
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken));
    }

    public async Task AddBranchAsync(Branch branch, CancellationToken cancellationToken = default)
    {
        await _retryPolicy.ExecuteAsync(async () =>
        {
            await _context.Branches.AddAsync(branch, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        });
    }

    public async Task UpdateBranchAsync(Branch branch, CancellationToken cancellationToken = default)
    {
        await _retryPolicy.ExecuteAsync(async () =>
        {
            var trackedBranch = _context.ChangeTracker.Entries<Branch>()
                .FirstOrDefault(x => x.Entity.Id == branch.Id)?
                .Entity;

            if (trackedBranch == null)
            {
                trackedBranch = await _context.Branches
                    .FirstOrDefaultAsync(x => x.Id == branch.Id, cancellationToken);

                if (trackedBranch == null)
                {
                    throw new KeyNotFoundException("Branch not found");
                }

                _context.Entry(trackedBranch).CurrentValues.SetValues(branch);
            }

            await _context.SaveChangesAsync(cancellationToken);
        });
    }

    public async Task DeleteBranchAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var branch = await _context.Branches.FindAsync(new object[] { id }, cancellationToken);
        if (branch != null)
        {
            _context.Branches.Remove(branch);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    #endregion
}
