namespace EduPay.Application.Features.School.Handlers;

/// Handler lấy thông tin trường chính
public class GetSchoolHandler : IRequestHandler<GetSchoolQuery, SchoolInfoDto>
{
    private readonly ISchoolRepository _schoolRepository;
    private readonly IAppDbContext _db;
    private readonly IAppLogger<GetSchoolHandler> _logger;

    public GetSchoolHandler(
        ISchoolRepository schoolRepository,
        IAppDbContext db,
        IAppLogger<GetSchoolHandler> logger)
    {
        _schoolRepository = schoolRepository;
        _db = db;
        _logger = logger;
    }

    public async Task<SchoolInfoDto> Handle(GetSchoolQuery request, CancellationToken cancellationToken)
    {
        _logger.Information("Start getting school information");
        var rootSchool = await _db.Schools
            .AsNoTracking()
            .Where(s => !s.IsDeleted && s.IsPrimary)
            .OrderBy(s => s.Name)
            .FirstOrDefaultAsync(cancellationToken)
            ?? await _schoolRepository.GetSchoolAsync(cancellationToken);

        if (rootSchool == null)
        {
            _logger.Warning("School not found");
            throw new Exception("School not found");
        }

        var siblingSchools = await _db.Schools
            .AsNoTracking()
            .Where(x => !x.IsDeleted && (x.Id == rootSchool.Id || x.ParentSchoolId == rootSchool.Id))
            .OrderByDescending(x => x.IsPrimary)
            .ThenBy(x => x.Name)
            .ToListAsync(cancellationToken);

        var schoolDto = await MapSchoolAsync(rootSchool, request.AcademicYearId, cancellationToken);
        var branchDtos = new List<BranchDto>();
        foreach (var siblingSchool in siblingSchools.Where(x => x.Id != rootSchool.Id))
        {
            branchDtos.Add(await MapSchoolUnitAsync(siblingSchool, rootSchool.Id, request.AcademicYearId, cancellationToken));
        }
        var dto = new SchoolInfoDto
        {
            School = schoolDto,
            Branches = branchDtos.OrderBy(x => x.Name).ToList()
        };
        _logger.Information("School info fetched from database");
        return dto;
    }

    private async Task<SchoolDto> MapSchoolAsync(Domain.Entities.School s, Guid? academicYearId, CancellationToken cancellationToken)
    {
        var schoolStudents = _db.Students
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.ClassRoom != null && x.ClassRoom.BranchId == s.Id)
            .AsQueryable();
        var schoolTeachers = _db.Teachers
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.BranchId == s.Id)
            .AsQueryable();
        var schoolClasses = _db.Classes
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.BranchId == s.Id)
            .AsQueryable();

        if (academicYearId.HasValue)
        {
            var yearId = academicYearId.Value;
            schoolStudents = schoolStudents.Where(x => x.ClassRoom != null && x.ClassRoom.AcademicYearId == yearId);
            schoolTeachers = schoolTeachers.Where(x => x.AcademicYearId == yearId);
            schoolClasses = schoolClasses.Where(x => x.AcademicYearId == yearId);
        }

        var studentCount = await schoolStudents.CountAsync(cancellationToken);
        var teacherCount = await schoolTeachers.CountAsync(cancellationToken);
        var classCount = await schoolClasses.CountAsync(cancellationToken);

        return new SchoolDto
        {
            Id = s.Id,
            Name = s.Name,
            Code = s.Code,
            SchoolType = s.SchoolType,
            Level = s.Level,
            Address = s.Address,
            PhoneNumber = s.PhoneNumber,
            Email = s.Email,
            TaxCode = s.TaxCode,
            Website = s.Website,
            PrincipalName = s.PrincipalName,
            StudentCount = studentCount,
            TeacherCount = teacherCount,
            ClassCount = classCount
        };
    }

    private async Task<BranchDto> MapSchoolUnitAsync(Domain.Entities.School school, Guid rootSchoolId, Guid? academicYearId, CancellationToken cancellationToken)
    {
        var classes = _db.Classes.AsNoTracking().Where(x => !x.IsDeleted && x.BranchId == school.Id);
        var students = _db.Students.AsNoTracking().Where(x => !x.IsDeleted && x.ClassRoom != null && x.ClassRoom.BranchId == school.Id);
        var teachers = _db.Teachers.AsNoTracking().Where(x => !x.IsDeleted && x.BranchId == school.Id);

        if (academicYearId.HasValue)
        {
            var yearId = academicYearId.Value;
            classes = classes.Where(x => x.AcademicYearId == yearId);
            students = students.Where(x => x.ClassRoom != null && x.ClassRoom.AcademicYearId == yearId);
            teachers = teachers.Where(x => x.AcademicYearId == yearId);
        }

        var classCount = await classes.CountAsync(cancellationToken);
        var studentCount = await students.CountAsync(cancellationToken);
        var teacherCount = await teachers.CountAsync(cancellationToken);

        return new BranchDto
        {
            Id = school.Id,
            SchoolId = rootSchoolId,
            Name = school.Name,
            Code = school.Code,
            BranchType = school.SchoolType,
            Level = school.Level,
            Address = school.Address,
            PhoneNumber = school.PhoneNumber,
            Email = school.Email,
            TaxCode = school.TaxCode,
            StudentCount = studentCount,
            TeacherCount = teacherCount,
            ClassCount = classCount
        };
    }
}
