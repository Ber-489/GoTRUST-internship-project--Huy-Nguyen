namespace EduPay.Application.Features.Reports.Handlers;

public sealed class GetStudentReportFilterOptionsHandler
    : IRequestHandler<GetStudentReportFilterOptionsQuery, StudentReportFilterOptionsDto>
{
    private readonly IAppDbContext _db;

    public GetStudentReportFilterOptionsHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<StudentReportFilterOptionsDto> Handle(
        GetStudentReportFilterOptionsQuery request,
        CancellationToken cancellationToken)
    {
        if (!request.AcademicYearId.HasValue)
        {
            return new StudentReportFilterOptionsDto();
        }

        var gradeNumber = await ResolveGradeNumberAsync(request.GradeId, cancellationToken);

        var grades = await _db.GradeLevels
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.AcademicYearId == request.AcademicYearId)
            .OrderBy(x => x.Name)
            .Select(x => new ReportFilterOptionDto
            {
                Id = x.Id.ToString(),
                Name = x.Name,
            })
            .ToListAsync(cancellationToken);

        var classesQuery = _db.Classes
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.AcademicYearId == request.AcademicYearId);

        if (request.BranchId.HasValue)
        {
            var scopeId = request.BranchId.Value;
            classesQuery = classesQuery.Where(c => c.BranchId == scopeId
                || _db.Branches.Any(b => b.Id == c.BranchId && b.SchoolId == scopeId));
        }

        if (gradeNumber.HasValue)
        {
            var g = gradeNumber.Value;
            classesQuery = classesQuery.Where(x => x.Grade == g);
        }

        var classes = await classesQuery
            .OrderBy(x => x.Grade)
            .ThenBy(x => x.Name)
            .Select(x => new ReportFilterOptionDto
            {
                Id = x.Id.ToString(),
                Name = x.Name,
            })
            .ToListAsync(cancellationToken);

        var studentsQuery = _db.Students
            .AsNoTracking()
            .Include(x => x.ClassRoom)
            .Where(x => !x.IsDeleted && x.ClassRoom != null && x.ClassRoom.AcademicYearId == request.AcademicYearId);

        if (request.BranchId.HasValue)
        {
            var scopeId = request.BranchId.Value;
            studentsQuery = studentsQuery.Where(s => s.ClassRoom != null
                && (s.ClassRoom.BranchId == scopeId
                    || _db.Branches.Any(b => b.Id == s.ClassRoom.BranchId && b.SchoolId == scopeId)));
        }

        if (gradeNumber.HasValue)
        {
            var g = gradeNumber.Value;
            studentsQuery = studentsQuery.Where(x => x.ClassRoom != null && x.ClassRoom.Grade == g);
        }

        if (request.ClassId.HasValue)
        {
            var classId = request.ClassId.Value;
            studentsQuery = studentsQuery.Where(x => x.ClassRoomId == classId);
        }

        var statuses = await studentsQuery
            .Select(x => x.Status)
            .Distinct()
            .ToListAsync(cancellationToken);

        return new StudentReportFilterOptionsDto
        {
            Grades = grades,
            Classes = classes,
            Statuses = statuses
                .OrderBy(MapStatusOrder)
                .Select(x => new ReportFilterOptionDto
                {
                    Id = x.ToString(),
                    Name = MapStatusName(x),
                })
                .ToList(),
        };
    }

    private async Task<int?> ResolveGradeNumberAsync(Guid? gradeId, CancellationToken cancellationToken)
    {
        if (!gradeId.HasValue)
        {
            return null;
        }

        var grade = await _db.GradeLevels
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == gradeId.Value && !x.IsDeleted, cancellationToken);

        if (grade == null)
        {
            return null;
        }

        var match = Regex.Match(grade.Name ?? string.Empty, @"\d+");
        return match.Success && int.TryParse(match.Value, out var gradeNumber)
            ? gradeNumber
            : null;
    }

    private static string MapStatusName(StudentStatus status) => status switch
    {
        StudentStatus.Active => "Đang học",
        StudentStatus.Inactive => "Đã nghỉ",
        StudentStatus.Suspended => "Tạm dừng",
        StudentStatus.Graduated => "Đã tốt nghiệp",
        _ => status.ToString(),
    };

    private static int MapStatusOrder(StudentStatus status) => status switch
    {
        StudentStatus.Active => 1,
        StudentStatus.Suspended => 2,
        StudentStatus.Inactive => 3,
        StudentStatus.Graduated => 4,
        _ => 99,
    };
}
