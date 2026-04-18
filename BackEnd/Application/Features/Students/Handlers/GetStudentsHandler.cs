namespace EduPay.Application.Features.Students.Handlers
{
    /// Handler xử lý lấy danh sách học sinh có phân trang + tìm kiếm
    public class GetStudentsHandler : IRequestHandler<GetStudentsQuery, PaginationResponse<StudentDto>>
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IAppLogger<GetStudentsHandler> _logger;

        public GetStudentsHandler(
            IStudentRepository studentRepository,
            IAppLogger<GetStudentsHandler> logger)
        {
            _studentRepository = studentRepository;
            _logger = logger;
        }

        public async Task<PaginationResponse<StudentDto>> Handle(
            GetStudentsQuery request,
            CancellationToken cancellationToken)
        {
            var pageNumber = request.Page;
            var pageSize = request.PageSize;

            _logger.Information("Start getting students list. Page: {Page}, Size: {Size}, Search: {Search}",
                pageNumber, pageSize, request.Search ?? string.Empty);

            var (students, totalCount) = await _studentRepository.GetPagedAsync(
                pageNumber,
                pageSize,
                request.Search,
                request.AcademicYearId,
                request.BranchId,
                request.Status,
                request.ClassName,
                cancellationToken);

            var studentDtos = students.Select(s => new StudentDto(
                s.Id,
                s.StudentCode,
                s.FullName,
                s.Email,
                s.PhoneNumber,
                s.DateOfBirth,
                s.Gender.ToString(),
                s.ClassRoomId,
                s.ClassRoom?.Name,
                s.Status.ToString(),
                s.StudentType,
                s.Address,
                s.ParentName,
                s.ParentPhone
            )).ToList();

            var response = new PaginationResponse<StudentDto>(
                studentDtos,
                totalCount,
                pageNumber,
                pageSize
            );

            _logger.Information("Successfully retrieved {Count} students", studentDtos.Count);

            return response;
        }
    }
}
