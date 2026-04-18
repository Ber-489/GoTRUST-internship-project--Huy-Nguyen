namespace EduPay.Api.Endpoints.School;

public class CreateBranchEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/school/branches", async (
            [FromBody] CreateBranchCommand command,
            ISender mediator,
            IAppLogger<CreateBranchEndpoint> logger,
            CancellationToken cancellationToken) =>
        {
            // Log request
            logger.Information("CreateBranchEndpoint called with payload: {@Command}", command);

            // Send command to Application layer (CQRS)
            var result = await mediator.Send(command, cancellationToken);

            // Log success
            logger.Information("Create branch successfully with Id: {BranchId}", result);

            // Return response
            return Results.Created($"/api/school/branches/{result.Id}", result);
        })
        .WithName("CreateBranch")
        .Produces<BranchDto>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .WithTags("School")
        .RequireAuthorization();
    }
}
