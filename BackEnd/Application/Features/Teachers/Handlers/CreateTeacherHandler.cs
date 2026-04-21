namespace EduPay.Application.Features.Teachers.Handlers;

public sealed class CreateTeacherHandler : IRequestHandler<CreateTeacherCommand, TeacherDto>
{
    private readonly IAppDbContext _db;

    public CreateTeacherHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<TeacherDto> Handle(CreateTeacherCommand request, CancellationToken cancellationToken)
    {
        var branch = await _db.Branches.AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.BranchId, cancellationToken);
        if (branch is null)
        {
            throw new KeyNotFoundException("Không tìm thấy chi nhánh.");
        }

        var academicYearExists = await _db.AcademicYears.AnyAsync(
            x => !x.IsDeleted
                && x.Id == request.AcademicYearId
                && x.SchoolId == branch.SchoolId
                && x.BranchId == branch.Id,
            cancellationToken);
        if (!academicYearExists)
        {
            throw new KeyNotFoundException("Không tìm thấy năm học thuộc trường đã chọn.");
        }

        var normalizedTeacherCode = request.TeacherCode.Trim();
        var normalizedEmail = request.Email.Trim();
        var exists = await _db.Teachers.AnyAsync(
            x => !x.IsDeleted
                && x.SchoolId == branch.SchoolId
                && x.AcademicYearId == request.AcademicYearId
                && (x.TeacherCode.ToLower() == normalizedTeacherCode.ToLower() || x.Email.ToLower() == normalizedEmail.ToLower()),
            cancellationToken);

        if (exists)
        {
            throw new InvalidOperationException("Giáo viên đã tồn tại trong năm học này.");
        }

        var entity = new Teacher
        {
            Id = Guid.NewGuid(),
            TeacherCode = normalizedTeacherCode,
            FullName = request.FullName.Trim(),
            Email = normalizedEmail,
            PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim(),
            Department = string.IsNullOrWhiteSpace(request.Department) ? null : request.Department.Trim(),
            Status = request.Status.Trim(),
            AcademicYearId = request.AcademicYearId,
            SchoolId = branch.SchoolId,
            BranchId = branch.Id
        };

        await _db.Teachers.AddAsync(entity, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);

        return new TeacherDto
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
    }
}
