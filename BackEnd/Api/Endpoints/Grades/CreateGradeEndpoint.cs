namespace EduPay.Api.Endpoints.Grades;

public sealed class CreateGradeEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/grades", async (
            [FromBody] CreateGradeCommand command,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(command, cancellationToken);
            return Results.Created($"/api/grades/{result.Id}", result);
        })
        .WithName("CreateGrade")
        .WithTags("Grades")
        .Produces<GradeDto>(StatusCodes.Status201Created)
        .RequireAuthorization();
    }
}
