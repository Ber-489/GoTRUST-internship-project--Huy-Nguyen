namespace EduPay.Application.Features.Grades.Handlers;

public sealed class CreateGradeHandler : IRequestHandler<CreateGradeCommand, GradeDto>
{
    private readonly IAppDbContext _db;

    public CreateGradeHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<GradeDto> Handle(CreateGradeCommand request, CancellationToken cancellationToken)
    {
        var schoolExists = await _db.Schools.AnyAsync(x => x.Id == request.SchoolId && !x.IsDeleted, cancellationToken);
        if (!schoolExists)
        {
            throw new KeyNotFoundException("Không tìm thấy trường.");
        }

        var normalizedName = request.Name.Trim();
        var academicYearExists = await _db.AcademicYears.AnyAsync(x => x.Id == request.AcademicYearId && x.SchoolId == request.SchoolId, cancellationToken);
        if (!academicYearExists)
        {
            throw new KeyNotFoundException("Không tìm thấy năm học.");
        }

        var exists = await _db.GradeLevels.AnyAsync(
            x => !x.IsDeleted
                && x.SchoolId == request.SchoolId
                && x.AcademicYearId == request.AcademicYearId
                && x.Name.ToLower() == normalizedName.ToLower(),
            cancellationToken);

        if (exists)
        {
            throw new InvalidOperationException("Khối học đã tồn tại.");
        }

        var entity = new GradeLevel
        {
            Id = Guid.NewGuid(),
            SchoolId = request.SchoolId,
            Name = normalizedName,
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            Status = request.Status.Trim(),
            AcademicYearId = request.AcademicYearId
        };

        await _db.GradeLevels.AddAsync(entity, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);

        return new GradeDto
        {
            Id = entity.Id,
            SchoolId = entity.SchoolId,
            Name = entity.Name,
            Description = entity.Description,
            Status = entity.Status,
            AcademicYearId = entity.AcademicYearId
        };
    }
}
