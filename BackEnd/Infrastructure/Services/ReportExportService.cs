namespace EduPay.Infrastructure.Services;

/// Service export báo cáo (PDF, Excel, Word) sử dụng DevExpress XtraReport
public class ReportExportService : IReportExportService
{
    private readonly ILogger<ReportExportService> _logger;
    private readonly IAppDbContext _db;

    public ReportExportService(ILogger<ReportExportService> logger, IAppDbContext db)
    {
        _logger = logger;
        _db = db;
    }

    public async Task<byte[]> ExportStudentReportAsync(StudentReportExportFilter? filter, string format)
    {
        _logger.LogInformation("ExportStudentReport - format: {Format}", format);
        var (schoolName, filterCaption, rows) =
            await StudentListReportDataLoader.LoadAsync(_db, filter, CancellationToken.None);
        var report = StudentListReportFactory.Create(rows, schoolName, filterCaption);
        return await ExportReportToBytesAsync(report, format);
    }

    public async Task<byte[]> ExportTeacherReportAsync(object filter, string format)
    {
        _logger.LogInformation("ExportTeacherReport - format: {Format}", format);
        var report = CreateDataBoundReport("Báo cáo giáo viên", filter as IEnumerable<object> ?? Array.Empty<object>());
        return await ExportReportToBytesAsync(report, format);
    }

    public async Task<byte[]> ExportClassReportAsync(object filter, string format)
    {
        _logger.LogInformation("ExportClassReport - format: {Format}", format);
        var report = CreateDataBoundReport("Báo cáo lớp học", filter as IEnumerable<object> ?? Array.Empty<object>());
        return await ExportReportToBytesAsync(report, format);
    }

    public async Task<byte[]> ExportAsync<T>(IEnumerable<T> data, string format)
    {
        _logger.LogInformation("ExportAsync - format: {Format}", format);
        var report = CreateDataBoundReport("Báo cáo", data as IEnumerable<object> ?? Array.Empty<object>());
        return await ExportReportToBytesAsync(report, format);
    }

    private static XtraReport CreateDataBoundReport(string title, IEnumerable<object> data)
    {
        var report = new XtraReport
        {
            DisplayName = title,
            PaperKind = DXPaperKind.A4,
            Margins = new DXMargins(50, 50, 50, 50)
        };

        report.DataSource = data;

        var detailBand = new DetailBand { HeightF = 25f };
        report.Bands.Add(detailBand);

        var label = new XRLabel
        {
            Text = title,
            Font = new DXFont("Tahoma", 14f, DXFontStyle.Bold),
            BoundsF = new RectangleF(0, 0, 500, 30f)
        };
        detailBand.Controls.Add(label);

        return report;
    }

    private async Task<byte[]> ExportReportToBytesAsync(XtraReport report, string format)
    {
        await using var stream = new MemoryStream();
        var formatLower = format.ToLowerInvariant();

        switch (formatLower)
        {
            case "pdf":
                report.ExportToPdf(stream);
                break;
            case "excel":
            case "xlsx":
                report.ExportToXlsx(stream);
                break;
            case "word":
            case "docx":
                report.ExportToDocx(stream);
                break;
            default:
                _logger.LogWarning("Unsupported format: {Format}, defaulting to PDF", format);
                report.ExportToPdf(stream);
                break;
        }

        return stream.ToArray();
    }
}
