namespace EduPay.Application.Features.AcademicYears.Handlers;

public sealed class UpdateAcademicYearHandler : IRequestHandler<UpdateAcademicYearCommand, AcademicYearDto>
{
    private readonly IAppDbContext _db;

    public UpdateAcademicYearHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<AcademicYearDto> Handle(UpdateAcademicYearCommand request, CancellationToken cancellationToken)
    {
        var (tenantSchoolId, branchId) = await AcademicYearScopeResolver.ResolveTenantAndBranchOrThrowAsync(
            _db, request.BranchId, request.SchoolId, cancellationToken);

        var entity = await _db.AcademicYears.FirstOrDefaultAsync(
            x => x.Id == request.Id && !x.IsDeleted && x.SchoolId == tenantSchoolId && x.BranchId == branchId,
            cancellationToken);
        if (entity is null)
        {
            throw new KeyNotFoundException("Không tìm thấy năm học.");
        }

        var normalizedName = AcademicYearNameNormalizer.Normalize(request.Name);
        var exists = await _db.AcademicYears.AnyAsync(
            x => x.Id != request.Id && !x.IsDeleted && x.BranchId == branchId && x.Name == normalizedName,
            cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException("Năm học đã tồn tại.");
        }

        if (request.IsCurrent)
        {
            var currentYears = await _db.AcademicYears
                .Where(x => x.Id != request.Id && !x.IsDeleted && x.BranchId == branchId && x.IsCurrent)
                .ToListAsync(cancellationToken);
            foreach (var item in currentYears)
            {
                item.IsCurrent = false;
            }
        }

        entity.SchoolId = tenantSchoolId;
        entity.BranchId = branchId;
        entity.Name = normalizedName;
        entity.Description = request.Description?.Trim();
        entity.StartDate = request.StartDate;
        entity.EndDate = request.EndDate;
        entity.IsCurrent = request.IsCurrent;
        entity.UpdatedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);

        return new AcademicYearDto
        {
            Id = entity.Id,
            SchoolId = entity.SchoolId,
            BranchId = entity.BranchId,
            Name = entity.Name,
            Description = entity.Description,
            StartDate = entity.StartDate,
            EndDate = entity.EndDate,
            IsCurrent = entity.IsCurrent
        };
    }
}
