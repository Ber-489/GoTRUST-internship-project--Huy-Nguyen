namespace EduPay.Api.Endpoints.Grades;

public sealed class UpdateGradeEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/grades/{id:guid}", async (
            Guid id,
            [FromBody] UpdateGradeCommand command,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            command.Id = id;
            var result = await mediator.Send(command, cancellationToken);
            return Results.Ok(result);
        })
        .WithName("UpdateGrade")
        .WithTags("Grades")
        .Produces<GradeDto>(StatusCodes.Status200OK)
        .RequireAuthorization();
    }
}
