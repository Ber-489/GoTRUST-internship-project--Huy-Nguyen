namespace EduPay.Application.Features.Reports.Handlers;

/// Handler xử lý lấy báo cáo danh sách lớp học
public class GetClassReportHandler : IRequestHandler<GetClassReportQuery, List<ClassReportDto>>
{
    private readonly IClassRepository _classRepository;
    private readonly IAppLogger<GetClassReportHandler> _logger;

    public GetClassReportHandler(
        IClassRepository classRepository,
        IAppLogger<GetClassReportHandler> logger)
    {
        _classRepository = classRepository;
        _logger = logger;
    }

    public async Task<List<ClassReportDto>> Handle(GetClassReportQuery request, CancellationToken cancellationToken)
    {
        _logger.Information("Start GetClassReportHandler");

        // Lấy danh sách lớp
        var classes = await _classRepository.GetAllAsync(cancellationToken);

        var result = new List<ClassReportDto>();

        foreach (var cls in classes)
        {
            // Lấy danh sách học sinh theo lớp
            var students = await _classRepository.GetStudentsByClassIdAsync(cls.Id, cancellationToken);

            var reportItem = new ClassReportDto
            {
                Index = result.Count + 1,
                ClassId = cls.Id,
                ClassName = cls.Name,
                ClassCode = cls.Code ?? "",
                Grade = cls.Grade,
                BranchName = cls.Branch?.Name,
                StudentCount = students.Count()
            };

            result.Add(reportItem);
        }

        _logger.Information("End GetClassReportHandler");

        return result;
    }
}