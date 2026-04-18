namespace EduPay.Application.Features.Teachers.Handlers;

public sealed class GetTeacherByIdHandler : IRequestHandler<GetTeacherByIdQuery, TeacherDto>
{
    private readonly IAppDbContext _db;
    private readonly IAppLogger<GetTeacherByIdHandler> _logger;

    public GetTeacherByIdHandler(IAppDbContext db, IAppLogger<GetTeacherByIdHandler> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<TeacherDto> Handle(GetTeacherByIdQuery request, CancellationToken cancellationToken)
    {
        _logger.Information("[GetTeacherById] Start - Id: {Id}", request.Id);

        var entity = await _db.Teachers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, cancellationToken);
        if (entity is null)
        {
            _logger.Warning("[GetTeacherById] NotFound - Id: {Id}", request.Id);
            throw new KeyNotFoundException(ValidationMessages.TeacherNotFound);
        }

        var result = new TeacherDto
        {
            Id = entity.Id,
            TeacherCode = entity.TeacherCode,
            FullName = entity.FullName,
            Email = entity.Email,
            PhoneNumber = entity.PhoneNumber,
            SchoolId = entity.SchoolId,
            BranchId = entity.BranchId,
            Department = entity.Department,
            Status = entity.Status,
            AcademicYearId = entity.AcademicYearId
        };

        _logger.Information("[GetTeacherById] Success - Id: {Id}", request.Id);
        return result;
    }
}
