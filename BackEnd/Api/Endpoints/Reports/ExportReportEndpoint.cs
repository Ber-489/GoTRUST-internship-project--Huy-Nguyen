namespace Api.Endpoints.Reports;

public class ExportReportEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/reports/export", async (
            [FromBody] ExportReportCommand command,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            // Gửi command qua MediatR (CQRS)
            var result = await sender.Send(command, cancellationToken);

            // result dự kiến là file stream / byte[]
            if (result == null)
            {
                return Results.BadRequest(new
                {
                    message = "Export report failed"
                });
            }

            var contentType = command.Format.ToLowerInvariant() switch
            {
                "pdf" => "application/pdf",
                "excel" or "xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "word" or "docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                _ => "application/octet-stream"
            };
            var fileName = $"report.{command.Format.ToLowerInvariant()}";
            return Results.File(result, contentType, fileName);
        })
        .WithName("ExportReport")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .WithTags("Reports");
    }
}