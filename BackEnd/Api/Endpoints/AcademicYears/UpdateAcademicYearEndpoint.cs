namespace EduPay.Api.Endpoints.AcademicYears;

public sealed class UpdateAcademicYearEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/academic-years/{id:guid}", async (
            Guid id,
            [FromBody] UpdateAcademicYearCommand command,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            command.Id = id;
            var result = await mediator.Send(command, cancellationToken);
            return Results.Ok(result);
        })
        .WithName("UpdateAcademicYear")
        .WithTags("AcademicYears")
        .Produces<AcademicYearDto>(StatusCodes.Status200OK)
        .RequireAuthorization();
    }
}
