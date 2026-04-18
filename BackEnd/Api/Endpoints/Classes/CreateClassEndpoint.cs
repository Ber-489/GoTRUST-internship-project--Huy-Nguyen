namespace EduPay.Api.Endpoints.Classes;

public class CreateClassEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/classes", async (
            [FromBody] CreateClassCommand command,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            // Gửi command qua MediatR (CQRS)
            var result = await mediator.Send(command, cancellationToken);

            // Trả về HTTP 201 Created
            return Results.Created($"/api/classes/{result}", new { id = result });
        })
        .WithName("CreateClass")
        .WithTags("Classes")
        .Produces(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest)
        .RequireAuthorization(); // dùng JWT
    }
}