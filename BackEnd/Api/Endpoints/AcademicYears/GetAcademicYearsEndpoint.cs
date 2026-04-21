namespace EduPay.Api.Endpoints.AcademicYears;

public sealed class GetAcademicYearsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/academic-years", async (
            string? q,
            Guid? schoolId,
            Guid? branchId,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetAcademicYearsQuery(q, schoolId, branchId), cancellationToken);
            return Results.Ok(result);
        })
        .WithName("GetAcademicYears")
        .WithTags("AcademicYears")
        .RequireAuthorization();
    }
}
