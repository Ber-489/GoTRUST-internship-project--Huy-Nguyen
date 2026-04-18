namespace EduPay.Application.Features.Classes.Handlers
{
    /// Handler xử lý lấy danh sách học sinh theo lớp (có phân trang)
    public class GetStudentsByClassHandler 
        : IRequestHandler<GetStudentsByClassQuery, PaginationResponse<StudentDto>>
    {
        private readonly IClassRepository _classRepository;
        private readonly IAppLogger<GetStudentsByClassHandler> _logger;

        public GetStudentsByClassHandler(
            IClassRepository classRepository,
            IAppLogger<GetStudentsByClassHandler> logger)
        {
            _classRepository = classRepository;
            _logger = logger;
        }

        public async Task<PaginationResponse<StudentDto>> Handle(
            GetStudentsByClassQuery request,
            CancellationToken cancellationToken)
        {
            var pageNumber = request.Pagination?.PageNumber ?? 1;
            var pageSize = request.Pagination?.PageSize ?? 10;

            _logger.Information(
                "Start GetStudentsByClassHandler - ClassId: {ClassId}, Page: {Page}, PageSize: {PageSize}",
                request.ClassId, pageNumber, pageSize);

            var students = await _classRepository.GetStudentsByClassIdAsync(
                request.ClassId, cancellationToken);
            var list = students.ToList();
            var totalCount = list.Count;
            var items = list
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new StudentDto(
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

            _logger.Information("End GetStudentsByClassHandler - ClassId: {ClassId}, Total: {Total}",
                request.ClassId, totalCount);

            return new PaginationResponse<StudentDto>(items, totalCount, pageNumber, pageSize);
        }
    }
}
