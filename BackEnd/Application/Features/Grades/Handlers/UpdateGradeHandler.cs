namespace EduPay.Application.Features.Grades.Handlers;

public sealed class UpdateGradeHandler : IRequestHandler<UpdateGradeCommand, GradeDto>
{
    private readonly IAppDbContext _db;

    public UpdateGradeHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<GradeDto> Handle(UpdateGradeCommand request, CancellationToken cancellationToken)
    {
        var tenantSchoolId = await TenantSchoolIdResolver.ResolveTenantSchoolIdOrThrowAsync(
            _db, request.BranchId, request.SchoolId, cancellationToken);

        var academicYearExists = await _db.AcademicYears.AnyAsync(
            x => !x.IsDeleted
                && x.Id == request.AcademicYearId
                && x.SchoolId == tenantSchoolId
                && (!request.BranchId.HasValue || request.BranchId.Value == Guid.Empty || x.BranchId == request.BranchId.Value),
            cancellationToken);
        if (!academicYearExists)
        {
            throw new KeyNotFoundException("Không tìm thấy năm học.");
        }

        var entity = await _db.GradeLevels.FirstOrDefaultAsync(
            x => x.Id == request.Id && !x.IsDeleted && x.SchoolId == tenantSchoolId,
            cancellationToken);

        if (entity is null)
        {
            throw new KeyNotFoundException("Không tìm thấy khối học.");
        }

        var normalizedName = request.Name.Trim();
        var exists = await _db.GradeLevels.AnyAsync(
            x => x.Id != request.Id
                && !x.IsDeleted
                && x.SchoolId == tenantSchoolId
                && x.AcademicYearId == request.AcademicYearId
                && x.Name.ToLower() == normalizedName.ToLower(),
            cancellationToken);

        if (exists)
        {
            throw new InvalidOperationException("Khối học đã tồn tại.");
        }

        entity.SchoolId = tenantSchoolId;
        entity.Name = normalizedName;
        entity.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        entity.Status = request.Status.Trim();
        entity.AcademicYearId = request.AcademicYearId;
        entity.UpdatedAtUtc = DateTime.UtcNow;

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
