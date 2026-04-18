namespace EduPay.Api.Endpoints.Teachers;

public sealed class CreateTeacherEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/teachers", async (
            [FromBody] CreateTeacherCommand command,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(command, cancellationToken);
            return Results.Created($"/api/teachers/{result.Id}", result);
        })
        .WithName("CreateTeacher")
        .WithTags("Teachers")
        .Produces<TeacherDto>(StatusCodes.Status201Created)
        .RequireAuthorization();
    }
}
