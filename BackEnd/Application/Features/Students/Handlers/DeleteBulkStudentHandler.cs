namespace EduPay.Application.Features.Students.Handlers;

public class DeleteBulkStudentHandler : IRequestHandler<DeleteBulkStudentCommand, bool>
{
    private readonly IStudentRepository _studentRepository;
    private readonly IAppLogger<DeleteBulkStudentHandler> _logger;

    public DeleteBulkStudentHandler(
        IStudentRepository studentRepository,
        IAppLogger<DeleteBulkStudentHandler> logger)
    {
        _studentRepository = studentRepository;
        _logger = logger;
    }

    public async Task<bool> Handle(DeleteBulkStudentCommand request, CancellationToken cancellationToken)
    {
        _logger.Information($"[DeleteBulkStudent] Start deleting students. Count = {request.StudentIds.Count}");

        // 1. Validate input
        if (request.StudentIds == null || !request.StudentIds.Any())
        {
            _logger.Warning("[DeleteBulkStudent] Empty student ids");
            throw new ArgumentException(ValidationMessages.EmptyIdList);
        }

        var students = await _studentRepository.GetByIdsAsync(request.StudentIds, cancellationToken);

        if (students == null || !students.Any())
        {
            _logger.Warning("[DeleteBulkStudent] Students not found");
            throw new KeyNotFoundException(ErrorCodes.STUDENT_NOT_FOUND);
        }

        await _studentRepository.DeleteRangeAsync(students, cancellationToken);

        _logger.Information($"[DeleteBulkStudent] Deleted {students.Count} students successfully");

        return true;
    }
}