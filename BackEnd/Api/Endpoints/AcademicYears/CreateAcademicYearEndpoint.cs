namespace EduPay.Api.Endpoints.AcademicYears;

public sealed class CreateAcademicYearEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/academic-years", async (
            [FromBody] CreateAcademicYearCommand command,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(command, cancellationToken);
            return Results.Created($"/api/academic-years/{result.Id}", result);
        })
        .WithName("CreateAcademicYear")
        .WithTags("AcademicYears")
        .Produces<AcademicYearDto>(StatusCodes.Status201Created)
        .RequireAuthorization();
    }
}
