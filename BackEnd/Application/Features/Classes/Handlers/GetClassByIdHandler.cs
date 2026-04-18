namespace EduPay.Application.Features.Classes.Handlers
{
    /// Handler xử lý lấy thông tin lớp học theo Id
    public class GetClassByIdHandler : IRequestHandler<GetClassByIdQuery, object>
    {
        private readonly IClassRepository _classRepository;
        private readonly IAppLogger<GetClassByIdHandler> _logger;

        public GetClassByIdHandler(
            IClassRepository classRepository,
            IAppLogger<GetClassByIdHandler> logger)
        {
            _classRepository = classRepository;
            _logger = logger;
        }

        public async Task<object> Handle(GetClassByIdQuery request, CancellationToken cancellationToken)
        {
            _logger.Information($"[GetClassById] Start - ClassId: {request.Id}");

            // Lấy class từ DB
            var classEntity = await _classRepository.GetByIdAsync(request.Id);

            if (classEntity == null)
            {
                _logger.Warning($"[GetClassById] Not Found - ClassId: {request.Id}");
                throw new Exception(ErrorCodes.NOT_FOUND);
            }

            // Mapping sang DTO (tránh lộ entity)
            var result = new
            {
                classEntity.Id,
                classEntity.Name,
                classEntity.Code,
                classEntity.Grade,
                classEntity.BranchId,
                classEntity.AcademicYearId,
                classEntity.CreatedAtUtc,
                classEntity.UpdatedAtUtc
            };

            _logger.Information($"[GetClassById] Success - ClassId: {request.Id}");

            return result;
        }
    }
}
