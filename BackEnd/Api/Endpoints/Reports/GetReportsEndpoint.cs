namespace EduPay.Api.Endpoints.Reports;

public class GetReportsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/reports", async (
            [AsParameters] GetReportsRequest request,
            IMediator mediator,
            IReportExportService reportExport,
            IAppLogger<GetReportsEndpoint> logger,
            CancellationToken cancellationToken) =>
        {
            try
            {
                // Log request
                logger.Information("GetReportsEndpoint - Request: {@Request}", request);

                // [AsParameters]: non-nullable primitive bị coi là bắt buộc từ query.
                var type = string.IsNullOrWhiteSpace(request.Type) ? "students" : request.Type.Trim();
                var page = request.Page.GetValueOrDefault(1);
                if (page <= 0) page = 1;
                var pageSize = request.PageSize.GetValueOrDefault(10);
                if (pageSize <= 0) pageSize = 10;

                // If request is for PDF report (DevExpress) — cùng layout với Web Document Viewer
                if (type.Equals("student-pdf", StringComparison.OrdinalIgnoreCase))
                {
                    var filter = new StudentReportExportFilter(
                        request.BranchId,
                        request.AcademicYearId,
                        request.GradeId,
                        request.ClassId,
                        request.Status);
                    var bytes = await reportExport.ExportStudentReportAsync(filter, "pdf");
                    return Results.File(bytes, "application/pdf", "danh-sach-hoc-sinh.pdf");
                }

                // Map request -> Query (CQRS)
                var query = new GetReportsQuery(
                    type,
                    page,
                    pageSize,
                    request.Search,
                    request.AcademicYearId,
                    request.GradeId,
                    request.ClassId
                );

                // Call handler
                var result = await mediator.Send(query, cancellationToken);

                // Log success
                logger.Information("GetReportsEndpoint - Success");

                return Results.Ok(result);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                logger.Warning("GetReportsEndpoint request was canceled by client.");
                return Results.StatusCode(499);
            }
            catch (Exception ex)
            {
                logger.Error("GetReportsEndpoint - Error: {Message}", ex.Message);
                throw;
            }
        })
        .WithName("GetReports")
        .WithTags("Reports")
        .Produces<PaginationResponse<object>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status500InternalServerError);
    }
}

/// <summary>
/// Request model dùng cho query string
/// </summary>
public class GetReportsRequest
{
    /// <summary>students | teachers | classes | student-pdf. Bỏ trống → students.</summary>
    public string? Type { get; set; }

    public int? Page { get; set; }

    public int? PageSize { get; set; }

    public string? Search { get; set; }

    public Guid? AcademicYearId { get; set; }

    public Guid? BranchId { get; set; }

    public Guid? GradeId { get; set; }

    public Guid? ClassId { get; set; }

    public string? Status { get; set; }
}
