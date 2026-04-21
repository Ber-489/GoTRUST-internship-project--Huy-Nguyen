namespace EduPay.Application.Features.School.Handlers;

/// Trường chính (payload <c>School</c>): chỉ hồ sơ tenant (<see cref="Domain.Entities.School"/>).
/// Danh sách <c>Branches</c>: mọi cơ sở thuộc tenant (gồm cơ sở trụ sở / tiểu học).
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
        Domain.Entities.School? rootSchool = null;
        if (request.SchoolId.HasValue)
        {
            var scopedSchool = await _db.Schools
                .AsNoTracking()
                .FirstOrDefaultAsync(s => !s.IsDeleted && s.Id == request.SchoolId.Value, cancellationToken);
            if (scopedSchool != null)
            {
                rootSchool = scopedSchool.IsPrimary
                    ? scopedSchool
                    : await _db.Schools
                        .AsNoTracking()
                        .FirstOrDefaultAsync(s => !s.IsDeleted && s.Id == scopedSchool.ParentSchoolId, cancellationToken);
            }
        }

        if (rootSchool == null && request.BranchId.HasValue)
        {
            var scopedBranch = await _db.Branches
                .AsNoTracking()
                .Where(b => !b.IsDeleted && b.Id == request.BranchId.Value)
                .Select(b => new { b.SchoolId })
                .SingleOrDefaultAsync(cancellationToken);

            if (scopedBranch != null)
            {
                var scopedSchool = await _db.Schools
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => !s.IsDeleted && s.Id == scopedBranch.SchoolId, cancellationToken);

                if (scopedSchool != null)
                {
                    rootSchool = scopedSchool.IsPrimary
                        ? scopedSchool
                        : await _db.Schools
                            .AsNoTracking()
                            .FirstOrDefaultAsync(s => !s.IsDeleted && s.Id == scopedSchool.ParentSchoolId, cancellationToken);
                }
            }
        }

        rootSchool ??= await _db.Schools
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

        var branchRows = await _db.Branches
            .AsNoTracking()
            .Where(b => !b.IsDeleted && b.SchoolId == rootSchool.Id)
            .OrderBy(b => b.Name)
            .ToListAsync(cancellationToken);

        var primaryBranch = branchRows.FirstOrDefault(b => rootSchool.PrimaryBranchId.HasValue && b.Id == rootSchool.PrimaryBranchId.Value)
            ?? branchRows.FirstOrDefault(b => b.Code == rootSchool.Code)
            ?? branchRows.FirstOrDefault();

        if (primaryBranch == null)
        {
            _logger.Warning("No branches for school {SchoolId}", rootSchool.Id);
            throw new Exception("School not found");
        }

        var primaryBranchId = primaryBranch.Id;

        var academicYearIdsByBranch = await ResolveAcademicYearIdsByBranchAsync(
            branchRows.Select(b => b.Id).ToArray(),
            request.AcademicYearId,
            cancellationToken);

        var schoolDto = await MapTenantSchoolCardAsync(rootSchool, primaryBranchId, academicYearIdsByBranch, cancellationToken);

        var branchDtos = new List<BranchDto>();
        foreach (var row in branchRows)
        {
            branchDtos.Add(await MapBranchRowAsync(row, rootSchool.Id, academicYearIdsByBranch, cancellationToken));
        }

        var dto = new SchoolInfoDto
        {
            School = schoolDto,
            Branches = branchDtos.OrderBy(x => x.Name).ToList()
        };
        _logger.Information("School info fetched from database");
        return dto;
    }

    private async Task<SchoolDto> MapTenantSchoolCardAsync(
        Domain.Entities.School tenant,
        Guid primaryBranchId,
        IReadOnlyDictionary<Guid, Guid> academicYearIdsByBranch,
        CancellationToken cancellationToken)
    {
        var schoolStudents = _db.Students
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.ClassRoom != null && x.ClassRoom.BranchId == primaryBranchId)
            .AsQueryable();
        var schoolTeachers = _db.Teachers
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.BranchId == primaryBranchId)
            .AsQueryable();
        var schoolClasses = _db.Classes
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.BranchId == primaryBranchId)
            .AsQueryable();

        if (academicYearIdsByBranch.TryGetValue(primaryBranchId, out var primaryAcademicYearId))
        {
            schoolStudents = schoolStudents.Where(x => x.ClassRoom != null && x.ClassRoom.AcademicYearId == primaryAcademicYearId);
            schoolTeachers = schoolTeachers.Where(x => x.AcademicYearId == primaryAcademicYearId);
            schoolClasses = schoolClasses.Where(x => x.AcademicYearId == primaryAcademicYearId);
        }

        var studentCount = await schoolStudents.CountAsync(cancellationToken);
        var teacherCount = await schoolTeachers.CountAsync(cancellationToken);
        var classCount = await schoolClasses.CountAsync(cancellationToken);

        return new SchoolDto
        {
            Id = tenant.Id,
            PrimaryBranchId = primaryBranchId,
            Name = tenant.Name,
            Code = tenant.Code,
            SchoolType = tenant.SchoolType,
            Level = tenant.Level,
            Address = tenant.Address,
            PhoneNumber = tenant.PhoneNumber,
            Email = tenant.Email,
            TaxCode = tenant.TaxCode,
            Website = tenant.Website,
            PrincipalName = tenant.PrincipalName,
            StudentCount = studentCount,
            TeacherCount = teacherCount,
            ClassCount = classCount
        };
    }

    private async Task<BranchDto> MapBranchRowAsync(
        Branch row,
        Guid tenantId,
        IReadOnlyDictionary<Guid, Guid> academicYearIdsByBranch,
        CancellationToken cancellationToken)
    {
        var classes = _db.Classes.AsNoTracking().Where(x => !x.IsDeleted && x.BranchId == row.Id);
        var students = _db.Students.AsNoTracking().Where(x => !x.IsDeleted && x.ClassRoom != null && x.ClassRoom.BranchId == row.Id);
        var teachers = _db.Teachers.AsNoTracking().Where(x => !x.IsDeleted && x.BranchId == row.Id);

        if (academicYearIdsByBranch.TryGetValue(row.Id, out var branchAcademicYearId))
        {
            classes = classes.Where(x => x.AcademicYearId == branchAcademicYearId);
            students = students.Where(x => x.ClassRoom != null && x.ClassRoom.AcademicYearId == branchAcademicYearId);
            teachers = teachers.Where(x => x.AcademicYearId == branchAcademicYearId);
        }

        var classCount = await classes.CountAsync(cancellationToken);
        var studentCount = await students.CountAsync(cancellationToken);
        var teacherCount = await teachers.CountAsync(cancellationToken);

        return new BranchDto
        {
            Id = row.Id,
            SchoolId = tenantId,
            Name = row.Name,
            Code = row.Code,
            BranchType = row.Type,
            Level = row.Level,
            Address = row.Address,
            PhoneNumber = row.PhoneNumber,
            Email = row.Email,
            TaxCode = row.TaxCode,
            StudentCount = studentCount,
            TeacherCount = teacherCount,
            ClassCount = classCount
        };
    }

    private async Task<IReadOnlyDictionary<Guid, Guid>> ResolveAcademicYearIdsByBranchAsync(
        IReadOnlyCollection<Guid> branchIds,
        Guid? selectedAcademicYearId,
        CancellationToken cancellationToken)
    {
        if (branchIds.Count == 0 || !selectedAcademicYearId.HasValue || selectedAcademicYearId.Value == Guid.Empty)
        {
            return new Dictionary<Guid, Guid>();
        }

        var selectedAcademicYear = await _db.AcademicYears
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.Id == selectedAcademicYearId.Value)
            .Select(x => new { x.Name })
            .SingleOrDefaultAsync(cancellationToken);

        if (selectedAcademicYear == null)
        {
            return new Dictionary<Guid, Guid>();
        }

        return await _db.AcademicYears
            .AsNoTracking()
            .Where(x => !x.IsDeleted && branchIds.Contains(x.BranchId) && x.Name == selectedAcademicYear.Name)
            .GroupBy(x => x.BranchId)
            .Select(g => g
                .OrderByDescending(x => x.IsCurrent)
                .ThenByDescending(x => x.StartDate)
                .Select(x => new { x.BranchId, x.Id })
                .First())
            .ToDictionaryAsync(x => x.BranchId, x => x.Id, cancellationToken);
    }
}
