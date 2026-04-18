namespace EduPay.Api.Endpoints.Classes;

public class GetClassByIdEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/classes/{id}", async (
            [FromRoute] Guid id,
            ISender sender,
            IAppLogger<GetClassByIdEndpoint> logger,
            CancellationToken cancellationToken) =>
        {
            // Log request
            logger.Information($"[GetClassById] Request received with Id: {id}");

            // Validate id
            if (id == Guid.Empty)
            {
                logger.Warning("[GetClassById] Invalid Id");

                return Results.BadRequest(new
                {
                    message = "Id không hợp lệ"
                });
            }

            // Create query
            var query = new GetClassByIdQuery(id);

            // Call handler
            var result = await sender.Send(query, cancellationToken);

            // Check not found
            if (result == null)
            {
                logger.Warning($"[GetClassById] Class not found: {id}");

                return Results.NotFound(new
                {
                    message = "Không tìm thấy lớp học"
                });
            }

            // Success
            logger.Information($"[GetClassById] Success: {id}");

            return Results.Ok(result);
        })
        .WithName("GetClassById")
        .WithTags("Classes")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status400BadRequest)
        .WithSummary("Get class by id")
        .WithDescription("Lấy thông tin chi tiết của lớp học theo Id");
    }
}