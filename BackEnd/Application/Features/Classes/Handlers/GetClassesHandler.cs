namespace EduPay.Application.Features.Classes.Handlers
{
    /// Handler xử lý lấy danh sách lớp học (có phân trang + search)
    public class GetClassesHandler : IRequestHandler<GetClassesQuery, PaginationResponse<ClassDto>>
    {
        private readonly IClassRepository _classRepository;
        private readonly IAppDbContext _dbContext;
        private readonly IAppLogger<GetClassesHandler> _logger;

        public GetClassesHandler(
            IClassRepository classRepository,
            IAppDbContext dbContext,
            IAppLogger<GetClassesHandler> logger)
        {
            _classRepository = classRepository;
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<PaginationResponse<ClassDto>> Handle(
            GetClassesQuery request,
            CancellationToken cancellationToken)
        {
            _logger.Information("Start GetClassesHandler - Page: {Page}, PageSize: {PageSize}, Search: {Search}",
                request.PageNumber,
                request.PageSize,
                request.Search ?? "");

            var (data, totalCount) = await _classRepository.GetPagedAsync(
                request.Search,
                request.GradeId,
                request.AcademicYearId,
                request.BranchId,
                request.PageNumber,
                request.PageSize,
                cancellationToken);

            var classIds = data.Select(c => c.Id).ToList();
            var studentCounts = classIds.Count == 0
                ? new Dictionary<Guid, int>()
                : await _dbContext.Students
                    .AsNoTracking()
                    .Where(s => s.ClassRoomId.HasValue && classIds.Contains(s.ClassRoomId.Value))
                    .GroupBy(s => s.ClassRoomId!.Value)
                    .Select(g => new { ClassId = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(x => x.ClassId, x => x.Count, cancellationToken);

            var items = data.Select(c => new ClassDto(
                c.Id,
                c.Name,
                c.Code ?? "",
                c.Grade,
                c.BranchId,
                c.Branch?.Name,
                c.HomeroomTeacherId,
                c.HomeroomTeacher?.FullName,
                studentCounts.GetValueOrDefault(c.Id, 0)
            )).ToList();

            _logger.Information("End GetClassesHandler - TotalRecords: {Total}", totalCount);

            return new PaginationResponse<ClassDto>(items, totalCount, request.PageNumber, request.PageSize);
        }
    }
}
