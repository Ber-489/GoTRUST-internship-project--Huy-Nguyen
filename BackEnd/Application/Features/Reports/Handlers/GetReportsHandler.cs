namespace EduPay.Application.Features.Reports.Handlers
{
    /// Handler xử lý lấy danh sách báo cáo theo loại
    public class GetReportsHandler : IRequestHandler<GetReportsQuery, object>
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IClassRepository _classRepository;
        private readonly IAppDbContext _db;
        private readonly IAppLogger<GetReportsHandler> _logger;

        public GetReportsHandler(
            IStudentRepository studentRepository,
            IClassRepository classRepository,
            IAppDbContext db,
            IAppLogger<GetReportsHandler> logger)
        {
            _studentRepository = studentRepository;
            _classRepository = classRepository;
            _db = db;
            _logger = logger;
        }

        public async Task<object> Handle(GetReportsQuery request, CancellationToken cancellationToken)
        {
            _logger.Information("Start GetReportsHandler - Type: {Type}", request.Type);

            switch (request.Type.ToLower())
            {
                case "students":
                    var (students, _) = await _studentRepository.GetPagedAsync(1, 1000, request.Search, null, null, null, null, cancellationToken);
                    var studentList = students.ToList();
                    var studentReports = studentList.Select((s, i) => new StudentReportDto
                    {
                        Index = i + 1,
                        StudentId = s.Id,
                        StudentCode = s.StudentCode,
                        FullName = s.FullName,
                        DateOfBirth = s.DateOfBirth,
                        Gender = s.Gender.ToString(),
                        ClassName = s.ClassRoom?.Name ?? "",
                        Status = s.Status.ToString()
                    });
                    _logger.Information("Fetched {Count} student reports", studentReports.Count());
                    return studentReports;

                case "classes":
                    var classes = await _classRepository.GetAllAsync(cancellationToken);
                    var classList = classes.ToList();
                    var classReports = new List<ClassReportDto>();
                    foreach (var c in classList)
                    {
                        var studentsInClass = await _classRepository.GetStudentsByClassIdAsync(c.Id, cancellationToken);
                        classReports.Add(new ClassReportDto
                        {
                            Index = classReports.Count + 1,
                            ClassId = c.Id,
                            ClassName = c.Name,
                            ClassCode = c.Code,
                            Grade = c.Grade,
                            BranchName = c.Branch?.Name,
                            StudentCount = studentsInClass.Count()
                        });
                    }
                    _logger.Information("Fetched {Count} class reports", classReports.Count);
                    return classReports;

                case "teachers":
                    var teachers = await _db.Teachers.AsNoTracking().ToListAsync(cancellationToken);
                    var teacherReports = teachers.Select((t, i) => new TeacherReportDto
                    {
                        Index = i + 1,
                        TeacherId = t.Id,
                        TeacherCode = t.TeacherCode ?? "",
                        FullName = t.FullName,
                        Email = t.Email,
                        PhoneNumber = t.PhoneNumber,
                        Department = t.Department
                    });
                    _logger.Information("Fetched {Count} teacher reports", teacherReports.Count());
                    return teacherReports;

                default:
                    _logger.Warning("Invalid report type: {Type}", request.Type);
                    throw new ArgumentException("Invalid report type");
            }
        }
    }
}
