namespace EduPay.Application.Features.Reports.Handlers
{
    public class GetStudentReportHandler : IRequestHandler<GetStudentReportQuery, List<StudentReportDto>>
    {
        private readonly IAppDbContext _db;
        private readonly IAppLogger<GetStudentReportHandler> _logger;

        public GetStudentReportHandler(IAppDbContext db, IAppLogger<GetStudentReportHandler> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<List<StudentReportDto>> Handle(
            GetStudentReportQuery request,
            CancellationToken cancellationToken)
        {
            _logger.Information("Start getting student report");

            var query = _db.Students.AsNoTracking().Include(s => s.ClassRoom).AsQueryable();
            if (request.ClassId.HasValue)
                query = query.Where(s => s.ClassRoomId == request.ClassId.Value);
            if (!string.IsNullOrWhiteSpace(request.Status))
                query = query.Where(s => s.Status.ToString() == request.Status);

            var students = await query.ToListAsync(cancellationToken);
            var result = students.Select((s, i) => new StudentReportDto
            {
                Index = i + 1,
                StudentId = s.Id,
                StudentCode = s.StudentCode,
                FullName = s.FullName,
                DateOfBirth = s.DateOfBirth,
                Gender = s.Gender.ToString(),
                ClassName = s.ClassRoom?.Name ?? "",
                PhoneNumber = s.PhoneNumber,
                Status = s.Status.ToString()
            }).ToList();

            _logger.Information("Retrieved {Count} student records", result.Count);
            return result;
        }
    }
}