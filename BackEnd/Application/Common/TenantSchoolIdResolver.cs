namespace EduPay.Application.Common;

/// Maps a cơ sở (<paramref name="branchId"/>) to id hàng <c>Schools</c> (tenant).
/// <paramref name="schoolId"/> is already the tenant when no branch is involved.
public static class TenantSchoolIdResolver
{
    public static async Task<Guid?> TryResolveTenantSchoolIdAsync(
        IAppDbContext db,
        Guid? branchId,
        Guid? schoolId,
        CancellationToken cancellationToken)
    {
        if (branchId.HasValue && branchId.Value != Guid.Empty)
        {
            var tenantId = await db.Branches
                .AsNoTracking()
                .Where(b => b.Id == branchId.Value && !b.IsDeleted)
                .Select(b => (Guid?)b.SchoolId)
                .SingleOrDefaultAsync(cancellationToken);

            if (!tenantId.HasValue || tenantId.Value == Guid.Empty)
                return null;

            var exists = await db.Schools.AnyAsync(s => s.Id == tenantId.Value && !s.IsDeleted, cancellationToken);
            return exists ? tenantId.Value : null;
        }

        if (schoolId.HasValue && schoolId.Value != Guid.Empty)
        {
            var exists = await db.Schools.AnyAsync(s => s.Id == schoolId.Value && !s.IsDeleted, cancellationToken);
            return exists ? schoolId : null;
        }

        return null;
    }

    public static async Task<Guid> ResolveTenantSchoolIdOrThrowAsync(
        IAppDbContext db,
        Guid? branchId,
        Guid schoolIdFromBody,
        CancellationToken cancellationToken)
    {
        Guid? schoolOpt = schoolIdFromBody == Guid.Empty ? null : schoolIdFromBody;
        var resolved = await TryResolveTenantSchoolIdAsync(db, branchId, schoolOpt, cancellationToken);
        if (!resolved.HasValue)
            throw new KeyNotFoundException("Không tìm thấy trường.");
        return resolved.Value;
    }
}
