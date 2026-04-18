namespace EduPay.Api.Endpoints.Reports;

public class GetReportsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/reports", async (
            [AsParameters] GetReportsRequest request,
            IMediator mediator,
            IAppLogger<GetReportsEndpoint> logger,
            CancellationToken cancellationToken) =>
        {
            try
            {
                // Log request
                logger.Information("GetReportsEndpoint - Request: {@Request}", request);

                // Map request -> Query (CQRS)
                var query = new GetReportsQuery(
                    request.Type,
                    request.Page,
                    request.PageSize,
                    request.Search,
                    request.AcademicYearId,
                    request.GradeId,
                    request.ClassId
                );

                // Call handler
                var result = await mediator.Send(query, cancellationToken);

                // If request is for PDF report (DevExpress)
                if (request.Type == "student-pdf")
                {
                    var report = new StudentReport();

                    using var ms = new MemoryStream();
                    report.ExportToPdf(ms);
                    ms.Position = 0;

                    return Results.File(ms.ToArray(), "application/pdf", "student-report.pdf");
                }

                // Log success
                logger.Information("GetReportsEndpoint - Success");

                return Results.Ok(result);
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
    public string Type { get; set; } = "students"; 
    // students | teachers | classes

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public string? Search { get; set; }

    public Guid? AcademicYearId { get; set; }

    public Guid? GradeId { get; set; }

    public Guid? ClassId { get; set; }
}