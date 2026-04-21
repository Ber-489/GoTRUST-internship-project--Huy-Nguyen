namespace EduPay.Application.Features.AcademicYears.Handlers;

public sealed class CreateAcademicYearHandler : IRequestHandler<CreateAcademicYearCommand, AcademicYearDto>
{
    private readonly IAppDbContext _db;

    public CreateAcademicYearHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<AcademicYearDto> Handle(CreateAcademicYearCommand request, CancellationToken cancellationToken)
    {
        var (tenantSchoolId, branchId) = await AcademicYearScopeResolver.ResolveTenantAndBranchOrThrowAsync(
            _db, request.BranchId, request.SchoolId, cancellationToken);

        var normalizedName = AcademicYearNameNormalizer.Normalize(request.Name);
        var branchIds = await _db.Branches
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.SchoolId == tenantSchoolId)
            .OrderBy(x => x.Code)
            .ThenBy(x => x.Name)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        if (branchIds.Count == 0)
        {
            throw new KeyNotFoundException("Chưa có cơ sở cho trường.");
        }

        var exists = await _db.AcademicYears.AnyAsync(
            x => !x.IsDeleted && branchIds.Contains(x.BranchId) && x.Name == normalizedName,
            cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException("Năm học đã tồn tại.");
        }

        if (request.IsCurrent)
        {
            var currentYears = await _db.AcademicYears
                .Where(x => !x.IsDeleted && branchIds.Contains(x.BranchId) && x.IsCurrent)
                .ToListAsync(cancellationToken);
            foreach (var item in currentYears)
            {
                item.IsCurrent = false;
            }
        }

        var entities = branchIds.Select(currentBranchId => new AcademicYear
        {
            Id = Guid.NewGuid(),
            SchoolId = tenantSchoolId,
            BranchId = currentBranchId,
            Name = normalizedName,
            Description = request.Description?.Trim(),
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            IsCurrent = request.IsCurrent
        }).ToList();

        await _db.AcademicYears.AddRangeAsync(entities, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);

        var entity = entities.First(x => x.BranchId == branchId);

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
