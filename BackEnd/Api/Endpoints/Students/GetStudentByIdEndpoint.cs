namespace EduPay.Api.Endpoints.Students;

public class GetStudentByIdEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/students/{id:guid}", async (
            [FromRoute] Guid id,
            ISender mediator,
            IAppLogger<GetStudentByIdEndpoint> logger,
            CancellationToken cancellationToken) =>
        {
            logger.Information($"[GetStudentById] Start - Id: {id}");

            var query = new GetStudentByIdQuery(id);

            var result = await mediator.Send(query, cancellationToken);

            if (result is null)
            {
                logger.Warning($"[GetStudentById] NotFound - Id: {id}");
                return Results.NotFound(new { message = "Student not found" });
            }

            logger.Information($"[GetStudentById] Success - Id: {id}");

            return Results.Ok(result);
        })
        .WithName("GetStudentById")
        .WithTags("Students")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .RequireAuthorization();
    }
}