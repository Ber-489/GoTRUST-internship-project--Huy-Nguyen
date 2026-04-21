namespace EduPay.Api.Infrastructure;

/// Fallback report-name resolver for Web Document Viewer.
public sealed class EduPayReportStorageWebExtension : ReportStorageWebExtension
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly string _reportTemplatesDir;

    public EduPayReportStorageWebExtension(
        IServiceScopeFactory scopeFactory,
        IWebHostEnvironment environment)
    {
        _scopeFactory = scopeFactory;
        _reportTemplatesDir = Path.GetFullPath(
            Path.Combine(environment.ContentRootPath, "..", "Infrastructure", "Reporting", "Templates"));
    }

    public override bool IsValidUrl(string url)
        => !string.IsNullOrWhiteSpace(url);

    public override bool CanSetData(string url)
        => false;

    public override byte[] GetData(string url)
    {
        var reportName = NormalizeReportName(url) ?? "StudentList";
        var path = EnsureLayoutFile(reportName);
        return File.ReadAllBytes(path);
    }

    public override Dictionary<string, string> GetUrls()
        => new(StringComparer.OrdinalIgnoreCase)
        {
            ["StudentList"] = "Danh sách học sinh",
        };

    public void EnsureDefaultLayoutsCreated()
    {
        _ = EnsureLayoutFile("StudentList");
    }

    private string EnsureLayoutFile(string reportName)
    {
        Directory.CreateDirectory(_reportTemplatesDir);
        var path = Path.Combine(_reportTemplatesDir, $"{reportName}.repx");
        if (File.Exists(path))
            return path;

        // Bootstrap a layout file once; runtime data will be bound by report provider.
        using var report = StudentListReportFactory.Create(
            rows: [],
            schoolName: "EDUPAY",
            filterCaption: "Tất cả",
            attachDataSource: false);
        report.SaveLayoutToXml(path);
        return path;
    }

    private static string? NormalizeReportName(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return null;

        var name = raw.Trim();
        var q = name.IndexOf('?');
        if (q >= 0) name = name[..q];
        name = name.Trim('/').Trim();

        if (name.Equals("StudentList", StringComparison.OrdinalIgnoreCase))
            return "StudentList";
        return null;
    }

    public override void SetData(XtraReport report, string url)
        => throw new NotSupportedException("Report storage is read-only.");

    public override string SetNewData(XtraReport report, string defaultUrl)
        => throw new NotSupportedException("Report storage is read-only.");
}
