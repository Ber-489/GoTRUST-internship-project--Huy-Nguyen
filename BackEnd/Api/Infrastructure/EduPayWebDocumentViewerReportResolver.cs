namespace EduPay.Api.Infrastructure;

public sealed class EduPayWebDocumentViewerReportResolver : IWebDocumentViewerReportResolver
{
    private readonly IServiceScopeFactory _scopeFactory;

    public EduPayWebDocumentViewerReportResolver(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public XtraReport Resolve(string reportEntry)
    {
        var reportName = NormalizeReportName(reportEntry);
        if (!reportName.Equals("StudentList", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"Không hỗ trợ report '{reportEntry}'.");
        }

        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IAppDbContext>();
        var filter = StudentReportExportFilterParser.FromReportUrl(reportEntry);

        var (schoolName, filterCaption, rows) = StudentListReportDataLoader
            .LoadAsync(db, filter, CancellationToken.None)
            .GetAwaiter()
            .GetResult();

        return StudentListReportFactory.Create(rows, schoolName, filterCaption);
    }

    private static string NormalizeReportName(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return "StudentList";

        var name = raw.Trim();
        var q = name.IndexOf('?');
        if (q >= 0) name = name[..q];

        return name.Trim('/').Trim();
    }

}
