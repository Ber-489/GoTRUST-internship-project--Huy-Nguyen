namespace EduPay.Api.Endpoints.AcademicYears;

public sealed class DeleteAcademicYearEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/academic-years/{id:guid}", async (
            Guid id,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            await mediator.Send(new DeleteAcademicYearCommand(id), cancellationToken);
            return Results.NoContent();
        })
        .WithName("DeleteAcademicYear")
        .WithTags("AcademicYears")
        .Produces(StatusCodes.Status204NoContent)
        .RequireAuthorization();
    }
}
