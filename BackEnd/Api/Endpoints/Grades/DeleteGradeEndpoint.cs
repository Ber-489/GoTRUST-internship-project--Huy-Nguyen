namespace EduPay.Api.Endpoints.Grades;

public sealed class DeleteGradeEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/grades/{id:guid}", async (
            Guid id,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            await mediator.Send(new DeleteGradeCommand(id), cancellationToken);
            return Results.NoContent();
        })
        .WithName("DeleteGrade")
        .WithTags("Grades")
        .Produces(StatusCodes.Status204NoContent)
        .RequireAuthorization();
    }
}
