namespace EduPay.Application.Features.Teachers.Handlers;

public sealed class UpdateTeacherHandler : IRequestHandler<UpdateTeacherCommand, TeacherDto>
{
    private readonly IAppDbContext _db;

    public UpdateTeacherHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<TeacherDto> Handle(UpdateTeacherCommand request, CancellationToken cancellationToken)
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

        var entity = await _db.Teachers.FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, cancellationToken);
        if (entity is null)
        {
            throw new KeyNotFoundException("Không tìm thấy giáo viên.");
        }

        var normalizedTeacherCode = request.TeacherCode.Trim();
        var normalizedEmail = request.Email.Trim();
        var exists = await _db.Teachers.AnyAsync(
            x => x.Id != request.Id
                && !x.IsDeleted
                && x.SchoolId == branch.SchoolId
                && x.AcademicYearId == request.AcademicYearId
                && (x.TeacherCode.ToLower() == normalizedTeacherCode.ToLower() || x.Email.ToLower() == normalizedEmail.ToLower()),
            cancellationToken);

        if (exists)
        {
            throw new InvalidOperationException("Giáo viên đã tồn tại trong năm học này.");
        }

        entity.TeacherCode = normalizedTeacherCode;
        entity.FullName = request.FullName.Trim();
        entity.Email = normalizedEmail;
        entity.PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim();
        entity.Department = string.IsNullOrWhiteSpace(request.Department) ? null : request.Department.Trim();
        entity.Status = request.Status.Trim();
        entity.AcademicYearId = request.AcademicYearId;
        entity.SchoolId = branch.SchoolId;
        entity.BranchId = branch.Id;
        entity.UpdatedAtUtc = DateTime.UtcNow;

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
