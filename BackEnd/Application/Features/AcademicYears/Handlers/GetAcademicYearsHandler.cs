namespace EduPay.Application.Features.AcademicYears.Handlers;

public sealed class GetAcademicYearsHandler : IRequestHandler<GetAcademicYearsQuery, List<AcademicYearDto>>
{
    private readonly IAppDbContext _db;

    public GetAcademicYearsHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<List<AcademicYearDto>> Handle(GetAcademicYearsQuery request, CancellationToken cancellationToken)
    {
        var query = _db.AcademicYears.AsNoTracking().Where(x => !x.IsDeleted).AsQueryable();

        if (request.BranchId.HasValue && request.BranchId.Value != Guid.Empty)
        {
            query = query.Where(x => x.BranchId == request.BranchId.Value);
        }
        else
        {
            var tenantId = await TenantSchoolIdResolver.TryResolveTenantSchoolIdAsync(
                _db, null, request.SchoolId, cancellationToken);
            if (tenantId.HasValue)
            {
                query = query.Where(x => x.SchoolId == tenantId.Value);
            }
        }

        if (!string.IsNullOrWhiteSpace(request.Query))
        {
            var q = request.Query.Trim().ToLower();
            query = query.Where(x =>
                x.Name.ToLower().Contains(q) ||
                (x.Description != null && x.Description.ToLower().Contains(q)));
        }

        return await query
            .OrderByDescending(x => x.StartDate)
            .Select(x => new AcademicYearDto
            {
                Id = x.Id,
                SchoolId = x.SchoolId,
                BranchId = x.BranchId,
                Name = x.Name,
                Description = x.Description,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                IsCurrent = x.IsCurrent
            })
            .ToListAsync(cancellationToken);
    }
}
