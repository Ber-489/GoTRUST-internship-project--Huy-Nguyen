namespace EduPay.Application.Features.Students.Handlers;

/// Handler xử lý lấy thông tin chi tiết học sinh theo Id
public class GetStudentByIdHandler : IRequestHandler<GetStudentByIdQuery, StudentDto>
{
    private readonly IStudentRepository _studentRepository;
    private readonly IAppLogger<GetStudentByIdHandler> _logger;

    public GetStudentByIdHandler(
        IStudentRepository studentRepository,
        IAppLogger<GetStudentByIdHandler> logger)
    {
        _studentRepository = studentRepository;
        _logger = logger;
    }

    public async Task<StudentDto> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken)
    {
        _logger.Information($"[GetStudentById] Start - Id: {request.Id}");

        // Lấy học sinh theo Id
        var student = await _studentRepository.GetByIdAsync(request.Id);

        if (student == null)
        {
            _logger.Warning($"[GetStudentById] NotFound - Id: {request.Id}");
            throw new Exception(ErrorCodes.STUDENT_NOT_FOUND);
        }

        var result = new StudentDto(
            student.Id,
            student.StudentCode,
            student.FullName,
            student.Email,
            student.PhoneNumber,
            student.DateOfBirth,
            student.Gender.ToString(),
            student.ClassRoomId,
            student.ClassRoom?.Name,
            student.Status.ToString(),
            student.StudentType,
            student.Address,
            student.ParentName,
            student.ParentPhone
        );

        _logger.Information($"[GetStudentById] Success - Id: {request.Id}");

        return result;
    }
}
