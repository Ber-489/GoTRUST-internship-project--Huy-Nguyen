namespace EduPay.Api.Endpoints.Teachers;

public sealed class GetTeachersEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/teachers", async (
            [FromQuery] string? q,
            [FromQuery] Guid? academicYearId,
            [FromQuery] Guid? branchId,
            [FromQuery] Guid? schoolId,
            [FromQuery] string? status,
            [FromQuery] string? department,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetTeachersQuery
            {
                Search = q,
                AcademicYearId = academicYearId,
                BranchId = branchId,
                SchoolId = schoolId,
                Status = status,
                Department = department
            }, cancellationToken);

            return Results.Ok(result);
        })
        .WithName("GetTeachers")
        .WithTags("Teachers")
        .RequireAuthorization();
    }
}
