namespace EduPay.Infrastructure.Reporting;

/// DevExpress Web Document Viewer: map <c>reportUrl</c> (StudentList) → báo cáo có dữ liệu.
public sealed class EduPayReportProviderAsync : IReportProviderAsync, IReportProvider
{
    private readonly IServiceScopeFactory _scopeFactory;

    public EduPayReportProviderAsync(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task<XtraReport?> GetReportAsync(string id, ReportProviderContext context)
    {
        var reportName = NormalizeReportName(id);
        if (reportName is null)
            reportName = "StudentList";

        var filter = StudentReportExportFilterParser.FromReportUrl(id);

        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IAppDbContext>();

        var (schoolName, filterCaption, rows) = await StudentListReportDataLoader.LoadAsync(
            db,
            filter,
            CancellationToken.None);

        return StudentListReportFactory.Create(rows, schoolName, filterCaption);
    }

    // Some viewer entry points still resolve reports through sync provider.
    public XtraReport? GetReport(string id, ReportProviderContext context)
        => GetReportAsync(id, context).GetAwaiter().GetResult();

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
}
