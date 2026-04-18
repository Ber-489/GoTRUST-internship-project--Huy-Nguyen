namespace EduPay.Api.Endpoints.Classes;

// Export file CSV mẫu để import lớp (nội dung từ <see cref="ITemplateExportService.ExportClassTemplateAsync"/>).
public class ExportClassTemplateEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/classes/export-template", Handle)
            .WithName("ExportClassTemplate")
            .WithTags("Classes")
            .Produces<FileContentHttpResult>(StatusCodes.Status200OK);
    }

    private static async Task<IResult> Handle(
        [FromServices] ITemplateExportService templateExportService,
        [FromServices] IAppLogger<ExportClassTemplateEndpoint> logger,
        CancellationToken cancellationToken)
    {
        try
        {
            logger.Information("Start exporting class CSV template");

            var bytes = await templateExportService.ExportClassTemplateAsync(cancellationToken);

            logger.Information("Export class CSV template success");

            return Results.File(
                bytes,
                "text/csv; charset=utf-8",
                "Danh Sách Lớp Học.csv");
        }
        catch (Exception ex)
        {
            logger.Error(ex, "Error while exporting class template");
            return Results.Problem("Có lỗi xảy ra khi export template");
        }
    }
}
