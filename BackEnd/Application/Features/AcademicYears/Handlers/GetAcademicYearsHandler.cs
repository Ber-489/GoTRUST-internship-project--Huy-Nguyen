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
        var query = _db.AcademicYears.AsNoTracking().AsQueryable();

        if (request.SchoolId.HasValue)
        {
            query = query.Where(x => x.SchoolId == request.SchoolId.Value);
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
                Name = x.Name,
                Description = x.Description,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                IsCurrent = x.IsCurrent
            })
            .ToListAsync(cancellationToken);
    }
}
