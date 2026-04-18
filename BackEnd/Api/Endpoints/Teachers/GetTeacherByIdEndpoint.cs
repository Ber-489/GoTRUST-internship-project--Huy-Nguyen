namespace EduPay.Api.Endpoints.Teachers;

public sealed class GetTeacherByIdEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/teachers/{id:guid}", async (
            Guid id,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetTeacherByIdQuery(id), cancellationToken);
            return Results.Ok(result);
        })
        .WithName("GetTeacherById")
        .WithTags("Teachers")
        .Produces<TeacherDto>(StatusCodes.Status200OK)
        .RequireAuthorization();
    }
}
