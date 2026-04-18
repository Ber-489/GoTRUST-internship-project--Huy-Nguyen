namespace EduPay.Application.Features.Teachers.Handlers;

public sealed class GetTeachersHandler : IRequestHandler<GetTeachersQuery, List<TeacherDto>>
{
    private readonly IAppDbContext _db;

    public GetTeachersHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<List<TeacherDto>> Handle(GetTeachersQuery request, CancellationToken cancellationToken)
    {
        var query = _db.Teachers
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            query = query.Where(x =>
                x.TeacherCode.ToLower().Contains(search) ||
                x.FullName.ToLower().Contains(search) ||
                x.Email.ToLower().Contains(search));
        }

        if (request.AcademicYearId.HasValue)
        {
            query = query.Where(x => x.AcademicYearId == request.AcademicYearId.Value);
        }

        if (request.BranchId.HasValue)
        {
            query = query.Where(x => x.BranchId == request.BranchId.Value);
        }

        if (request.SchoolId.HasValue)
        {
            query = query.Where(x => x.SchoolId == request.SchoolId.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Status) && request.Status.Trim() != "Tất cả")
        {
            var status = request.Status.Trim();
            query = query.Where(x => x.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(request.Department) && request.Department.Trim() != "Tất cả")
        {
            var department = request.Department.Trim();
            query = query.Where(x => x.Department == department);
        }

        return await query
            .OrderBy(x => x.TeacherCode)
            .Select(x => new TeacherDto
            {
                Id = x.Id,
                TeacherCode = x.TeacherCode,
                FullName = x.FullName,
                Email = x.Email,
                PhoneNumber = x.PhoneNumber,
                SchoolId = x.SchoolId,
                BranchId = x.BranchId,
                Department = x.Department,
                Status = x.Status,
                AcademicYearId = x.AcademicYearId
            })
            .ToListAsync(cancellationToken);
    }
}
