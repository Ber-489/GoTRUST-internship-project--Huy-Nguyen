namespace EduPay.Api.Endpoints.Classes;

public class GetClassesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/classes", async (
            [AsParameters] GetClassesRequest request,
            IMediator mediator,
            IAppLogger<GetClassesEndpoint> logger,
            CancellationToken cancellationToken) =>
        {
            logger.Information("Start GetClassesEndpoint");

            var query = new GetClassesQuery
            {
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                Search = request.Search,
                GradeId = request.GradeId,
                AcademicYearId = request.AcademicYearId,
                BranchId = request.BranchId
            };

            var result = await mediator.Send(query, cancellationToken);

            logger.Information("End GetClassesEndpoint");

            return Results.Ok(result);
        })
        .WithName("GetClasses")
        .Produces<PaginationResponse<object>>(StatusCodes.Status200OK)
        .WithTags("Classes")
        .RequireAuthorization();
    }
}

public sealed class GetClassesRequest
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 100;
    public string? Search { get; set; }
    public Guid? GradeId { get; set; }
    public Guid? AcademicYearId { get; set; }
    public Guid? BranchId { get; set; }
}
