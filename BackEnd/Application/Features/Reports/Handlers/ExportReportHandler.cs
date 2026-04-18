namespace EduPay.Application.Features.Reports.Handlers
{
    /// Handler xử lý export báo cáo (PDF, Excel, Word...)
    public class ExportReportHandler : IRequestHandler<ExportReportCommand, byte[]>
    {
        private readonly IReportExportService _reportExportService;
        private readonly IAppLogger<ExportReportHandler> _logger;

        public ExportReportHandler(
            IReportExportService reportExportService,
            IAppLogger<ExportReportHandler> logger)
        {
            _reportExportService = reportExportService;
            _logger = logger;
        }

        public async Task<byte[]> Handle(ExportReportCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // Log bắt đầu export
                _logger.Information("Start exporting report type: {ReportType}, format: {Format}", request.ReportType, request.Format);

                var filters = new { request.AcademicYearId, request.GradeId, request.ClassId, request.Status };
                byte[] fileBytes;
                switch (request.ReportType.ToLower())
                {
                    case "students":
                        fileBytes = await _reportExportService.ExportStudentReportAsync(filters, request.Format);
                        break;
                    case "teachers":
                        fileBytes = await _reportExportService.ExportTeacherReportAsync(filters, request.Format);
                        break;
                    case "classes":
                        fileBytes = await _reportExportService.ExportClassReportAsync(filters, request.Format);
                        break;
                    default:
                        throw new ArgumentException("Invalid report type");
                }

                if (fileBytes == null || fileBytes.Length == 0)
                {
                _logger.Warning("Export failed or empty report: {ReportType}", request.ReportType);

                    throw new Exception(ErrorCodes.REPORT_EXPORT_FAILED);
                }

                // Log thành công
                _logger.Information("Export success: {ReportType} - {Format}", request.ReportType, request.Format);

                return fileBytes;
            }
            catch (Exception ex)
            {
                // Log lỗi
                _logger.Error(ex, "Error exporting report: {ReportType}", request.ReportType);

                throw;
            }
        }
    }
}