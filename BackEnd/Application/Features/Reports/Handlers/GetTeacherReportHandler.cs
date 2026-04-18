namespace EduPay.Application.Features.Reports.Handlers
{
    /// Handler xử lý lấy báo cáo giáo viên
    public class GetTeacherReportHandler : IRequestHandler<GetTeacherReportQuery, List<TeacherReportDto>>
    {
        private readonly IAppDbContext _db;
        private readonly IAppLogger<GetTeacherReportHandler> _logger;

        public GetTeacherReportHandler(
            IAppDbContext db,
            IAppLogger<GetTeacherReportHandler> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<List<TeacherReportDto>> Handle(GetTeacherReportQuery request, CancellationToken cancellationToken)
        {
            _logger.Information("Start GetTeacherReportHandler");

            var query = _db.Teachers.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var s = request.Search.Trim().ToLower();
                query = query.Where(t => (t.FullName != null && t.FullName.ToLower().Contains(s)) ||
                    (t.TeacherCode != null && t.TeacherCode.ToLower().Contains(s)));
            }
            if (!string.IsNullOrWhiteSpace(request.Department))
                query = query.Where(t => t.Department == request.Department);
            if (request.IsActive.HasValue && request.IsActive.Value)
                query = query.Where(t => t.Status == "Đang làm việc");

            var teachers = await query.ToListAsync(cancellationToken);
            var result = teachers.Select((t, i) => new Dtos.TeacherReportDto
            {
                Index = i + 1,
                TeacherId = t.Id,
                TeacherCode = t.TeacherCode,
                FullName = t.FullName,
                Email = t.Email,
                PhoneNumber = t.PhoneNumber,
                Department = t.Department,
                Status = t.Status
            }).ToList();

            _logger.Information("GetTeacherReport success - Total: {Count}", result.Count);
            return result;
        }
    }
}