namespace EduPay.Application.Features.Classes.Handlers;

public class DeleteClassHandler : IRequestHandler<DeleteClassCommand, bool>
{
    private readonly IClassRepository _classRepository;
    private readonly IAppLogger<DeleteClassHandler> _logger;

    public DeleteClassHandler(
        IClassRepository classRepository,
        IAppLogger<DeleteClassHandler> logger)
    {
        _classRepository = classRepository;
        _logger = logger;
    }

    public async Task<bool> Handle(DeleteClassCommand request, CancellationToken cancellationToken)
    {
        _logger.Information("Start deleting class with Id: {ClassId}", request.Id);

        // 1. Kiểm tra class tồn tại
        var existingClass = await _classRepository.GetByIdAsync(request.Id);
        if (existingClass == null)
        {
            _logger.Warning("Class not found with Id: {ClassId}", request.Id);
            throw new NotFoundException(ErrorCodes.CLASS_NOT_FOUND);
        }

        // 2. (Optional) Check business rule - ví dụ: còn học sinh không
        if (existingClass.Students != null && existingClass.Students.Any())
        {
            _logger.Warning("Cannot delete class with students. ClassId: {ClassId}", request.Id);
            throw new BadRequestException(ErrorCodes.CLASS_HAS_STUDENTS);
        }

        // 3. Xoá class
        await _classRepository.DeleteAsync(existingClass);

        _logger.Information("Successfully deleted class with Id: {ClassId}", request.Id);

        return true;
    }
}