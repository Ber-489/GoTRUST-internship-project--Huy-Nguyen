namespace EduPay.Api.Endpoints.Classes;

public class UpdateClassEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/classes/{id:guid}", async (
            Guid id,
            [FromBody] UpdateClassCommand command,
            IMediator mediator,
            IAppLogger<UpdateClassEndpoint> logger,
            CancellationToken cancellationToken) =>
        {
            // Log request
            logger.Information($"[UpdateClass] Start updating class with Id: {id}");

            // Gán id từ route vào command
            command.Id = id;

            // Gửi command qua MediatR (CQRS)
            var result = await mediator.Send(command, cancellationToken);

            // Log success
            logger.Information($"[UpdateClass] Successfully updated class with Id: {id}");

            return Results.Ok(result);
        })
        .WithName("UpdateClass")
        .WithTags("Classes")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound)
        .RequireAuthorization(); // dùng JWT
    }
}