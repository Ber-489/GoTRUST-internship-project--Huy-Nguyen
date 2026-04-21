namespace EduPay.Application.Features.Students.Handlers;

public class UpdateStudentHandler : IRequestHandler<UpdateStudentCommand, bool>
{
    private readonly IStudentRepository _studentRepository;
    private readonly IClassRepository _classRepository;
    private readonly IAppDbContext _dbContext;
    private readonly IAppLogger<UpdateStudentHandler> _logger;

    public UpdateStudentHandler(
        IStudentRepository studentRepository,
        IClassRepository classRepository,
        IAppDbContext dbContext,
        IAppLogger<UpdateStudentHandler> logger)
    {
        _studentRepository = studentRepository;
        _classRepository = classRepository;
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<bool> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
    {
        _logger.Information("Start updating student with Id: {StudentId}", request.Id);

        var student = await _studentRepository.GetByIdAsync(request.Id);
        if (student == null)
        {
            _logger.Warning("Student not found with Id: {StudentId}", request.Id);
            throw new Exception(ErrorCodes.STUDENT_NOT_FOUND);
        }

        if (request.ClassId != Guid.Empty)
        {
            var classExists = await _classRepository.GetByIdAsync(request.ClassId);
            if (classExists == null)
            {
                _logger.Warning("Class not found with Id: {ClassId}", request.ClassId);
                throw new Exception(ErrorCodes.CLASS_NOT_FOUND);
            }
        }

        var gender = Enum.TryParse<Gender>(request.Gender, true, out var g) ? g : student.Gender;
        var dob = request.DateOfBirth != default ? DateOnly.FromDateTime(request.DateOfBirth) : student.DateOfBirth;

        student.UpdateProfile(request.FullName ?? student.FullName, gender, dob);
        student.UpdateContact(request.Email ?? student.Email, request.PhoneNumber ?? student.PhoneNumber);
        student.UpdateFamilyContact(
            request.Address ?? student.Address,
            request.ParentName ?? student.ParentName,
            request.ParentPhone ?? student.ParentPhone);

        if (request.ClassId != Guid.Empty)
            student.AssignClass(request.ClassId);

        if (!string.IsNullOrWhiteSpace(request.StudentCode))
        {
            var targetClassId = request.ClassId != Guid.Empty ? request.ClassId : student.ClassRoomId;
            if (!targetClassId.HasValue || targetClassId.Value == Guid.Empty)
            {
                throw new InvalidOperationException("Không xác định được lớp để kiểm tra trùng mã học sinh theo trường.");
            }

            var branchId = await _dbContext.Classes
                .Where(c => c.Id == targetClassId.Value)
                .Select(c => (Guid?)c.BranchId)
                .SingleOrDefaultAsync(cancellationToken);
            if (!branchId.HasValue || branchId.Value == Guid.Empty)
            {
                throw new InvalidOperationException("Không xác định được chi nhánh của lớp học.");
            }

            var duplicatedCode = await _studentRepository.ExistsByStudentCodeAsync(
                request.StudentCode,
                branchId.Value,
                excludeStudentId: student.Id,
                cancellationToken: cancellationToken);
            if (duplicatedCode)
            {
                throw new InvalidOperationException("Mã học sinh đã tồn tại trong chi nhánh/trường này.");
            }

            student.ChangeStudentCode(request.StudentCode);
        }

        student.UpdateStudentType(request.StudentType);

        if (!string.IsNullOrEmpty(request.Status) && Enum.TryParse<StudentStatus>(request.Status, true, out var status))
            student.ChangeStatus(status);

        await _studentRepository.UpdateAsync(student);

        _logger.Information("Successfully updated student with Id: {StudentId}", request.Id);
        return true;
    }
}
