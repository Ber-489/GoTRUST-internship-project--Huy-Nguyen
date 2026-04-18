namespace Api.Endpoints.Students;

public class CreateStudentEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/students", async (
            [FromBody] CreateStudentCommand command,
            ISender mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(command, cancellationToken);

            return Results.Created($"/api/students/{result}", new { id = result });
        })
        .WithName("CreateStudent")
        .WithTags("Students")
        .Produces<StudentDto>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest)
        .RequireAuthorization();
    }
}