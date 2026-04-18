namespace EduPay.Application.Features.Classes.Handlers;

public class ImportClassHandler : IRequestHandler<ImportClassCommand, int>
{
    private readonly ICsvImportService _csvImportService;
    private readonly IClassRepository _classRepository;
    private readonly IAppDbContext _dbContext;

    public ImportClassHandler(
        ICsvImportService csvImportService,
        IClassRepository classRepository,
        IAppDbContext dbContext)
    {
        _csvImportService = csvImportService;
        _classRepository = classRepository;
        _dbContext = dbContext;
    }

    public async Task<int> Handle(ImportClassCommand request, CancellationToken cancellationToken)
    {
        if (request.BranchId == Guid.Empty)
        {
            throw new InvalidOperationException("Thiếu chi nhánh từ topbar. Vui lòng chọn chi nhánh trước khi import.");
        }
        if (request.AcademicYearId == Guid.Empty)
        {
            throw new InvalidOperationException("Thiếu năm học từ topbar. Vui lòng chọn năm học trước khi import.");
        }

        var (data, errors) = await _csvImportService.ImportClassesAsync(request.File, cancellationToken);
        if (errors?.Count > 0)
            throw new InvalidOperationException(string.Join("; ", errors));
        if (data == null || data.Count == 0)
            return 0;

        var teachersInScope = await _dbContext.Teachers
            .AsNoTracking()
            .Where(t =>
                !t.IsDeleted
                && t.BranchId == request.BranchId
                && t.AcademicYearId == request.AcademicYearId)
            .Select(t => new { t.Id, t.FullName })
            .ToListAsync(cancellationToken);

        var teachersByName = teachersInScope
            .GroupBy(t => NormalizeText(t.FullName))
            .ToDictionary(g => g.Key, g => g.Select(x => x.Id).ToList());

        var classesToCreate = new List<Class>();
        var codesInRequest = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var m in data)
        {
            var branchId = request.BranchId;

            if (branchId == Guid.Empty)
            {
                throw new InvalidOperationException($"Không xác định được cơ sở cho lớp {m.ClassName}");
            }

            if (!codesInRequest.Add(m.ClassCode))
            {
                throw new InvalidOperationException($"Mã lớp bị trùng trong tệp import: {m.ClassCode}");
            }

            var exists = await _classRepository.ExistsByCodeAsync(
                m.ClassCode,
                request.AcademicYearId,
                cancellationToken: cancellationToken);
            if (exists)
            {
                throw new InvalidOperationException($"Mã lớp đã tồn tại: {m.ClassCode}");
            }

            Guid? homeroomTeacherId = null;
            var homeroomTeacherName = (m.HomeroomTeacherName ?? string.Empty).Trim();
            if (!string.IsNullOrWhiteSpace(homeroomTeacherName))
            {
                var teacherKey = NormalizeText(homeroomTeacherName);
                if (!teachersByName.TryGetValue(teacherKey, out var matchedTeacherIds))
                {
                    throw new InvalidOperationException(
                        $"Không tìm thấy GVCN \"{homeroomTeacherName}\" cho lớp {m.ClassName} trong năm học/chi nhánh đã chọn.");
                }

                if (matchedTeacherIds.Count > 1)
                {
                    throw new InvalidOperationException(
                        $"Tên GVCN \"{homeroomTeacherName}\" bị trùng nhiều giáo viên trong năm học/chi nhánh đã chọn. Vui lòng đổi dữ liệu để phân biệt.");
                }

                homeroomTeacherId = matchedTeacherIds[0];
            }

            classesToCreate.Add(new Class
            {
                Name = m.ClassName,
                Code = m.ClassCode,
                Grade = m.GradeLevel,
                AcademicYearId = request.AcademicYearId,
                BranchId = branchId,
                HomeroomTeacherId = homeroomTeacherId
            });
        }

        try
        {
            await _classRepository.AddRangeAsync(classesToCreate, cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            // Tránh trả 500 mơ hồ khi DB reject (FK/unique...), map sang lỗi nghiệp vụ để middleware trả 400.
            throw new InvalidOperationException("Không thể lưu dữ liệu lớp học. Vui lòng kiểm tra năm học, chi nhánh và mã lớp có bị trùng trong năm học.", ex);
        }
        return classesToCreate.Count;
    }

    private static string NormalizeText(string? value) =>
        (value ?? string.Empty).Trim().ToUpperInvariant();
}
