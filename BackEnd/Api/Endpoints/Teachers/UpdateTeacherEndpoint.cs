namespace EduPay.Api.Endpoints.Teachers;

public sealed class UpdateTeacherEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/teachers/{id:guid}", async (
            Guid id,
            [FromBody] UpdateTeacherCommand command,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            command.Id = id;
            var result = await mediator.Send(command, cancellationToken);
            return Results.Ok(result);
        })
        .WithName("UpdateTeacher")
        .WithTags("Teachers")
        .Produces<TeacherDto>(StatusCodes.Status200OK)
        .RequireAuthorization();
    }
}
