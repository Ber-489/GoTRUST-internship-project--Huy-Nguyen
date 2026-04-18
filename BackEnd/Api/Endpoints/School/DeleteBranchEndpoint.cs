namespace EduPay.Api.Endpoints.School;

public sealed class DeleteBranchEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/school/branches/{id:guid}", async (
            Guid id,
            IMediator mediator,
            IAppLogger<DeleteBranchEndpoint> logger,
            CancellationToken cancellationToken) =>
        {
            logger.Information("[API] DeleteBranch - Start | BranchId: {BranchId}", id);
            await mediator.Send(new DeleteBranchCommand { Id = id }, cancellationToken);
            logger.Information("[API] DeleteBranch - Success | BranchId: {BranchId}", id);
            return Results.NoContent();
        })
        .WithName("DeleteBranch")
        .WithTags("School")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound)
        .RequireAuthorization();
    }
}
