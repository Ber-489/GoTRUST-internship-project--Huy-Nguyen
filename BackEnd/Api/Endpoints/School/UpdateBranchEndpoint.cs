namespace EduPay.Api.Endpoints.School;

public class UpdateBranchEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/school/branches/{id}", Handle)
            .WithName("UpdateBranch")
            .WithTags("School")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound)
            .WithSummary("Update branch")
            .WithDescription("Update an existing school branch")
            .RequireAuthorization();
    }

    private static async Task<IResult> Handle(
        [FromRoute] Guid id,
        [FromBody] UpdateBranchCommand command,
        ISender sender,
        IAppLogger<UpdateBranchEndpoint> logger,
        CancellationToken cancellationToken)
    {
        try
        {
            // Gán Id từ route vào command
            command.Id = id;

            logger.Information("Updating branch with Id: {BranchId}", id);

            var result = await sender.Send(command, cancellationToken);

            logger.Information("Updated branch successfully with Id: {BranchId}", id);

            return Results.Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            logger.Error(ex, "Branch not found: {BranchId}", id);

            return Results.NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            logger.Error(ex, "Error updating branch with Id: {BranchId}", id);

            return Results.BadRequest(new { message = ex.Message });
        }
    }
}
