namespace Api.Endpoints.Students;

public class GetStudentsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/students", async (
            [FromQuery] int page,
            [FromQuery] int pageSize,
            [FromQuery] string? search,
            [FromQuery] Guid? academicYearId,
            [FromQuery] Guid? branchId,
            [FromQuery] string? status,
            [FromQuery] string? className,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            // Default values nếu FE không truyền
            page = page <= 0 ? 1 : page;
            pageSize = pageSize <= 0 ? 10 : pageSize;

            var query = new GetStudentsQuery
            {
                Page = page,
                PageSize = pageSize,
                Search = search,
                AcademicYearId = academicYearId,
                BranchId = branchId,
                Status = status,
                ClassName = className
            };

            var result = await sender.Send(query, cancellationToken);

            return Results.Ok(result);
        })
        .WithName("GetStudents")
        .Produces<PaginationResponse<object>>(StatusCodes.Status200OK)
        .WithTags("Students")
        .RequireAuthorization();
    }
}
