namespace EduPay.Application.Features.Classes.Handlers
{
    /// Handler xử lý logic tạo mới lớp học
    public class CreateClassHandler : IRequestHandler<CreateClassCommand, Guid>
    {
        private readonly IClassRepository _classRepository;
        private readonly IAppLogger<CreateClassHandler> _logger;

        public CreateClassHandler(
            IClassRepository classRepository,
            IAppLogger<CreateClassHandler> logger)
        {
            _classRepository = classRepository;
            _logger = logger;
        }

        public async Task<Guid> Handle(CreateClassCommand request, CancellationToken cancellationToken)
        {
            _logger.Information("Start creating new class with name: {ClassName}", request.Name);

            // 1. Validate business logic (nếu cần thêm custom)
            var isExist = await _classRepository.ExistsByCodeAsync(
                request.Code,
                request.AcademicYearId,
                cancellationToken: cancellationToken);
            if (isExist)
            {
                _logger.Warning("Class code already exists: {ClassCode}", request.Code);
                throw new Exception("Mã lớp đã tồn tại");
            }

            // 2. Map từ Command -> Entity
            var newClass = new Class
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Code = request.Code,
                Grade = request.Grade,
                BranchId = request.BranchId,
                AcademicYearId = request.AcademicYearId,
                HomeroomTeacherId = request.HomeroomTeacherId
            };

            // 3. Save DB
            await _classRepository.AddAsync(newClass, cancellationToken);

            _logger.Information("Successfully created class with Id: {ClassId}", newClass.Id);

            // 4. Return Id
            return newClass.Id;
        }
    }
}
