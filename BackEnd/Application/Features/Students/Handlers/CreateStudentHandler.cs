namespace EduPay.Application.Features.Students.Handlers;

public class CreateStudentHandler : IRequestHandler<CreateStudentCommand, Guid>
{
    private readonly IStudentRepository _studentRepository;
    private readonly IClassRepository _classRepository;
    private readonly IAppDbContext _dbContext;
    private readonly IAppLogger<CreateStudentHandler> _logger;

    public CreateStudentHandler(
        IStudentRepository studentRepository,
        IClassRepository classRepository,
        IAppDbContext dbContext,
        IAppLogger<CreateStudentHandler> logger)
    {
        _studentRepository = studentRepository;
        _classRepository = classRepository;
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<Guid> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.Information("[CreateStudent] Start creating student: {FullName}", request.FullName);

            var dob = DateOnly.FromDateTime(request.DateOfBirth);
            var student = new Student(request.StudentCode, request.FullName, dob);

            var gender = Enum.TryParse<Gender>(request.Gender, true, out var g) ? g : Gender.Other;
            student.UpdateProfile(request.FullName, gender, dob);
            student.UpdateContact(request.Email, request.PhoneNumber);
            student.UpdateFamilyContact(request.Address, request.ParentName, request.ParentPhone);

            if (request.ClassId != Guid.Empty)
            {
                var classExists = await _classRepository.GetByIdAsync(request.ClassId, cancellationToken);
                if (classExists == null)
                {
                    throw new InvalidOperationException("Lớp học không tồn tại.");
                }

                var branchId = await _dbContext.Classes
                    .Where(c => c.Id == request.ClassId)
                    .Select(c => (Guid?)c.BranchId)
                    .SingleOrDefaultAsync(cancellationToken);
                if (!branchId.HasValue || branchId.Value == Guid.Empty)
                {
                    throw new InvalidOperationException("Không xác định được chi nhánh của lớp đã chọn.");
                }

                var duplicatedCode = await _studentRepository.ExistsByStudentCodeAsync(
                    request.StudentCode,
                    branchId.Value,
                    cancellationToken: cancellationToken);
                if (duplicatedCode)
                {
                    throw new InvalidOperationException("Mã học sinh đã tồn tại trong chi nhánh/trường này.");
                }

                student.AssignClass(request.ClassId);
            }

            if (!string.IsNullOrEmpty(request.Status) && Enum.TryParse<StudentStatus>(request.Status, true, out var status))
                student.ChangeStatus(status);

            student.UpdateStudentType(request.StudentType);

            await _studentRepository.AddAsync(student, cancellationToken);

            _logger.Information("[CreateStudent] Successfully created student with Id: {Id}", student.Id);
            return student.Id;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[CreateStudent] Error while creating student");
            throw;
        }
    }
}
