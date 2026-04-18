namespace EduPay.Application.Features.Students.Handlers
{
    /// Handler xử lý logic xóa 1 học sinh
    public class DeleteStudentHandler : IRequestHandler<DeleteStudentCommand, bool>
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IAppLogger<DeleteStudentHandler> _logger;

        public DeleteStudentHandler(
            IStudentRepository studentRepository,
            IAppLogger<DeleteStudentHandler> logger)
        {
            _studentRepository = studentRepository;
            _logger = logger;
        }

        /// Xử lý xóa học sinh theo Id
        public async Task<bool> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
        {
            _logger.Information("Start deleting student with Id: {StudentId}", request.Id);

            // 1. Kiểm tra tồn tại
            var student = await _studentRepository.GetByIdAsync(request.Id);

            if (student == null)
            {
                _logger.Warning("Student not found with Id: {StudentId}", request.Id);
                return false;
            }

            // 2. Xóa
            await _studentRepository.DeleteAsync(student);

            _logger.Information("Successfully deleted student with Id: {StudentId}", request.Id);

            return true;
        }
    }
}