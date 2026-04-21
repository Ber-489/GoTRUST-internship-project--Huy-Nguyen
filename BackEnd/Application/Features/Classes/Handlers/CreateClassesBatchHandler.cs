namespace EduPay.Application.Features.Classes.Handlers;

public sealed class CreateClassesBatchHandler : IRequestHandler<CreateClassesBatchCommand, BulkCreateClassesResult>
{
    private readonly IClassRepository _classRepository;
    private readonly IAppDbContext _dbContext;

    public CreateClassesBatchHandler(IClassRepository classRepository, IAppDbContext dbContext)
    {
        _classRepository = classRepository;
        _dbContext = dbContext;
    }

    public async Task<BulkCreateClassesResult> Handle(CreateClassesBatchCommand request, CancellationToken cancellationToken)
    {
        var academicYear = await _dbContext.AcademicYears
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.AcademicYearId, cancellationToken);

        if (academicYear is null)
        {
            throw new InvalidOperationException("Năm học không tồn tại.");
        }

        if (academicYear.BranchId != request.BranchId)
        {
            throw new InvalidOperationException("Năm học không thuộc cơ sở đã chọn.");
        }

        var gradeLevel = await _dbContext.GradeLevels
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.GradeId, cancellationToken);

        if (gradeLevel is null)
        {
            throw new InvalidOperationException("Khối học không tồn tại.");
        }

        var gradeMatch = Regex.Match(gradeLevel.Name ?? string.Empty, @"\d+");
        if (!gradeMatch.Success || !int.TryParse(gradeMatch.Value, out var gradeNumber))
        {
            throw new InvalidOperationException("Khối học không hợp lệ.");
        }

        var classesToCreate = new List<Class>();
        var classNames = new List<string>();
        var classCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        for (var letter = char.ToUpperInvariant(request.StartLetter); letter <= char.ToUpperInvariant(request.EndLetter); letter++)
        {
            for (var number = request.StartNumber; number <= request.EndNumber; number++)
            {
                var className = $"{gradeNumber}{letter}{number}";
                var classCode = className;

                if (!classCodes.Add(classCode))
                {
                    throw new InvalidOperationException($"Mã lớp bị trùng trong danh sách tạo mới: {classCode}");
                }

                var exists = await _classRepository.ExistsByCodeAsync(
                    classCode,
                    request.AcademicYearId,
                    cancellationToken: cancellationToken);
                if (exists)
                {
                    throw new InvalidOperationException($"Mã lớp đã tồn tại: {classCode}");
                }

                classesToCreate.Add(new Class
                {
                    Id = Guid.NewGuid(),
                    Name = className,
                    Code = classCode,
                    Grade = gradeNumber,
                    AcademicYearId = request.AcademicYearId,
                    BranchId = request.BranchId,
                });
                classNames.Add(className);
            }
        }

        await _classRepository.AddRangeAsync(classesToCreate, cancellationToken);

        return new BulkCreateClassesResult(classesToCreate.Count, classNames);
    }
}
