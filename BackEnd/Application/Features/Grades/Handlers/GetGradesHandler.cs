namespace EduPay.Application.Features.Grades.Handlers;

public sealed class GetGradesHandler : IRequestHandler<GetGradesQuery, PaginationResponse<GradeDto>>
{
    private readonly IAppDbContext _db;

    public GetGradesHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<PaginationResponse<GradeDto>> Handle(GetGradesQuery request, CancellationToken cancellationToken)
    {
        var query = _db.GradeLevels
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var q = request.Search.Trim().ToLower();
            query = query.Where(x =>
                x.Name.ToLower().Contains(q) ||
                (x.Description != null && x.Description.ToLower().Contains(q)));
        }

        if (!string.IsNullOrWhiteSpace(request.Status) && request.Status != "Tất cả")
        {
            var status = request.Status.Trim();
            query = query.Where(x => x.Status == status);
        }

        var tenantId = await TenantSchoolIdResolver.TryResolveTenantSchoolIdAsync(
            _db, request.BranchId, request.SchoolId, cancellationToken);
        if (tenantId.HasValue)
        {
            query = query.Where(x => x.SchoolId == tenantId.Value);
        }

        if (request.AcademicYearId.HasValue)
        {
            query = query.Where(x => x.AcademicYearId == request.AcademicYearId.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(x => x.Name)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new GradeDto
            {
                Id = x.Id,
                SchoolId = x.SchoolId,
                Name = x.Name,
                Description = x.Description,
                Status = x.Status,
                AcademicYearId = x.AcademicYearId
            })
            .ToListAsync(cancellationToken);

        return new PaginationResponse<GradeDto>(items, totalCount, request.PageNumber, request.PageSize);
    }
}
