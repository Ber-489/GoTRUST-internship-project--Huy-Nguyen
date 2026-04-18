namespace Api.Endpoints.Classes;

public class DeleteClassEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/classes/{id}", async (
            [FromRoute] Guid id,
            IMediator mediator,
            IAppLogger<DeleteClassEndpoint> logger,
            CancellationToken cancellationToken) =>
        {
            logger.Information("DeleteClassEndpoint - Start deleting class with Id: {ClassId}", id);

            var command = new DeleteClassCommand(id);

            await mediator.Send(command, cancellationToken);

            logger.Information("DeleteClassEndpoint - Successfully deleted class with Id: {ClassId}", id);

            return Results.Ok(new
            {
                StatusCode = (int)HttpStatusCode.OK,
                Message = "Xóa lớp học thành công"
            });
        })
        .WithName("DeleteClass")
        .WithTags("Classes")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound)
        .WithSummary("Delete class")
        .WithDescription("Delete a class by Id");
    }
}