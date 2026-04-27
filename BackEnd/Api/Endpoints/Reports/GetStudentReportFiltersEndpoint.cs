namespace EduPay.Api.Endpoints.Reports;

public sealed class GetStudentReportFiltersEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/reports/student-filters", async (
            [AsParameters] GetStudentReportFiltersRequest request,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetStudentReportFilterOptionsQuery
            {
                BranchId = request.BranchId,
                AcademicYearId = request.AcademicYearId,
                GradeId = request.GradeId,
                ClassId = request.ClassId,
            }, cancellationToken);

            return Results.Ok(result);
        })
        .WithName("GetStudentReportFilters")
        .WithTags("Reports")
        .Produces<StudentReportFilterOptionsDto>(StatusCodes.Status200OK)
        .RequireAuthorization();
    }
}

public sealed class GetStudentReportFiltersRequest
{
    public Guid? BranchId { get; set; }
    public Guid? AcademicYearId { get; set; }
    public Guid? GradeId { get; set; }
    public Guid? ClassId { get; set; }
}
