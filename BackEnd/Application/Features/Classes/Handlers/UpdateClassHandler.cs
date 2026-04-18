namespace EduPay.Application.Features.Classes.Handlers;

public class UpdateClassHandler : IRequestHandler<UpdateClassCommand, bool>
{
    private readonly IClassRepository _classRepository;
    private readonly IAppLogger<UpdateClassHandler> _logger;

    public UpdateClassHandler(
        IClassRepository classRepository,
        IAppLogger<UpdateClassHandler> logger)
    {
        _classRepository = classRepository;
        _logger = logger;
    }

    public async Task<bool> Handle(UpdateClassCommand request, CancellationToken cancellationToken)
    {
        _logger.Information("Start updating class with Id: {ClassId}", request.Id);

        // 1. Lấy class hiện tại từ DB
        var existingClass = await _classRepository.GetByIdAsync(request.Id);

        if (existingClass == null)
        {
            _logger.Warning("Class not found with Id: {ClassId}", request.Id);
            throw new Exception(ErrorCodes.NOT_FOUND);
        }

        var targetAcademicYearId =
            request.AcademicYearId != Guid.Empty
                ? request.AcademicYearId
                : existingClass.AcademicYearId;
        var duplicateCodeExists = await _classRepository.ExistsByCodeAsync(
            request.Code,
            targetAcademicYearId,
            excludeClassId: request.Id,
            cancellationToken: cancellationToken);
        if (duplicateCodeExists)
        {
            throw new Exception("Mã lớp đã tồn tại trong năm học này");
        }

        // 2. Update dữ liệu
        existingClass.Name = request.Name;
        existingClass.Code = request.Code;
        existingClass.Grade = request.Grade;
        existingClass.BranchId = request.BranchId;
        if (request.AcademicYearId != Guid.Empty)
        {
            existingClass.AcademicYearId = request.AcademicYearId;
        }
        existingClass.HomeroomTeacherId = request.HomeroomTeacherId;
        existingClass.UpdatedAtUtc = DateTime.UtcNow;

        // 3. Save DB
        await _classRepository.UpdateAsync(existingClass);

        _logger.Information("Successfully updated class with Id: {ClassId}", request.Id);

        return true;
    }
}
