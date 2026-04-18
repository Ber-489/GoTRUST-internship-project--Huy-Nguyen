namespace EduPay.Api.Endpoints.Teachers;

public sealed class DeleteTeacherEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/teachers/{id:guid}", async (
            Guid id,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            await mediator.Send(new DeleteTeacherCommand(id), cancellationToken);
            return Results.NoContent();
        })
        .WithName("DeleteTeacher")
        .WithTags("Teachers")
        .RequireAuthorization();
    }
}
