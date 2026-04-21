namespace EduPay.Api.Endpoints.School;

public class GetSchoolEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/school", async (
            [FromQuery] Guid? schoolId,
            [FromQuery] Guid? branchId,
            [FromQuery] Guid? academicYearId,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetSchoolQuery(schoolId, branchId, academicYearId), cancellationToken);
            return Results.Ok(result);
        })
        .WithName("GetSchool")
        .WithTags("School")
        .Produces<SchoolInfoDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .WithSummary("Get school information")
        .WithDescription("Lấy thông tin trường chính và toàn bộ cơ sở phụ");
    }
}
