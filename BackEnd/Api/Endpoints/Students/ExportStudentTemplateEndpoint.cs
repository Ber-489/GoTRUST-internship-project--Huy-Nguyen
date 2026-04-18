namespace EduPay.Api.Endpoints.Students;

public class ExportStudentTemplateEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/students/export-template", Handle)
            .WithName("ExportStudentTemplate")
            .WithTags("Students")
            .Produces<FileContentHttpResult>(StatusCodes.Status200OK);
    }
    
    // Export file template Excel cho Student
    private static async Task<IResult> Handle(
        [FromServices] ITemplateExportService templateExportService,
        [FromServices] IAppLogger<ExportStudentTemplateEndpoint> logger,
        CancellationToken cancellationToken)
    {
        try
        {
            logger.Information("Start exporting student template");

            var bytes = await templateExportService.ExportStudentTemplateAsync(cancellationToken);

            logger.Information("Export student template success");

            return Results.File(
                bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Danh sách học sinh.xlsx");
        }
        catch (Exception ex)
        {
            logger.Error(ex, "Error while exporting student template");
            return Results.Problem("Có lỗi xảy ra khi export template");
        }
    }
}
