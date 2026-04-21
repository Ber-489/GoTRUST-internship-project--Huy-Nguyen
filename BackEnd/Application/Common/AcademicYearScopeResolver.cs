namespace EduPay.Application.Common;

/// <summary>Resolve tenant và cơ sở khi thao tác năm học (luôn gắn với một <c>BranchId</c>).</summary>
public static class AcademicYearScopeResolver
{
    public static async Task<(Guid TenantId, Guid BranchId)> ResolveTenantAndBranchOrThrowAsync(
        IAppDbContext db,
        Guid? branchId,
        Guid schoolIdFromBody,
        CancellationToken cancellationToken)
    {
        if (branchId.HasValue && branchId.Value != Guid.Empty)
        {
            var br = await db.Branches
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == branchId.Value && !b.IsDeleted, cancellationToken);
            if (br is null)
                throw new KeyNotFoundException("Không tìm thấy cơ sở.");
            return (br.SchoolId, br.Id);
        }

        if (schoolIdFromBody == Guid.Empty)
            throw new KeyNotFoundException("Không tìm thấy trường.");

        var school = await db.Schools.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == schoolIdFromBody && !s.IsDeleted, cancellationToken);
        if (school is null)
            throw new KeyNotFoundException("Không tìm thấy trường.");

        if (school.PrimaryBranchId is { } pb && pb != Guid.Empty)
        {
            var exists = await db.Branches.AnyAsync(b => b.Id == pb && !b.IsDeleted, cancellationToken);
            if (exists)
                return (schoolIdFromBody, pb);
        }

        var fallback = await db.Branches
            .Where(b => b.SchoolId == schoolIdFromBody && !b.IsDeleted)
            .OrderBy(b => b.Code)
            .Select(b => b.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (fallback == Guid.Empty)
            throw new KeyNotFoundException("Chưa có cơ sở cho trường.");

        return (schoolIdFromBody, fallback);
    }
}
