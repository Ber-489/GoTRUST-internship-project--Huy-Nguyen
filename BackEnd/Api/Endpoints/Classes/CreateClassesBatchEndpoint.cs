namespace EduPay.Api.Endpoints.Classes;

public sealed class CreateClassesBatchEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/classes/bulk", async (
            [FromBody] CreateClassesBatchCommand command,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(command, cancellationToken);
            return Results.Ok(result);
        })
        .WithName("CreateClassesBatch")
        .WithTags("Classes")
        .Produces<BulkCreateClassesResult>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .RequireAuthorization();
    }
}
