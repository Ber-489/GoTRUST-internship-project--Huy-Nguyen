namespace EduPay.Api.Endpoints.Grades;

public sealed class GetGradesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/grades", async (
            [AsParameters] GetGradesRequest request,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetGradesQuery
            {
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                Search = request.Search,
                Status = request.Status,
                AcademicYearId = request.AcademicYearId,
                SchoolId = request.SchoolId,
                BranchId = request.BranchId
            }, cancellationToken);
            return Results.Ok(result);
        })
        .WithName("GetGrades")
        .WithTags("Grades")
        .Produces<PaginationResponse<object>>(StatusCodes.Status200OK)
        .RequireAuthorization();
    }
}

public sealed class GetGradesRequest
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 9;
    public string? Search { get; set; }
    public string? Status { get; set; }
    public Guid? AcademicYearId { get; set; }
    public Guid? SchoolId { get; set; }
    public Guid? BranchId { get; set; }
}
