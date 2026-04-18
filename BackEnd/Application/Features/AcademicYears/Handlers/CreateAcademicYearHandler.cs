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
        var schoolExists = await _db.Schools.AnyAsync(x => x.Id == request.SchoolId && !x.IsDeleted, cancellationToken);
        if (!schoolExists)
        {
            throw new KeyNotFoundException("Không tìm thấy trường.");
        }

        var normalizedName = request.Name.Trim();
        var exists = await _db.AcademicYears.AnyAsync(x => x.SchoolId == request.SchoolId && x.Name == normalizedName, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException("Năm học đã tồn tại.");
        }

        if (request.IsCurrent)
        {
            var currentYears = await _db.AcademicYears.Where(x => x.SchoolId == request.SchoolId && x.IsCurrent).ToListAsync(cancellationToken);
            foreach (var item in currentYears)
            {
                item.IsCurrent = false;
            }
        }

        var entity = new AcademicYear
        {
            Id = Guid.NewGuid(),
            SchoolId = request.SchoolId,
            Name = normalizedName,
            Description = request.Description?.Trim(),
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            IsCurrent = request.IsCurrent
        };

        await _db.AcademicYears.AddAsync(entity, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);

        return new AcademicYearDto
        {
            Id = entity.Id,
            SchoolId = entity.SchoolId,
            Name = entity.Name,
            Description = entity.Description,
            StartDate = entity.StartDate,
            EndDate = entity.EndDate,
            IsCurrent = entity.IsCurrent
        };
    }
}
