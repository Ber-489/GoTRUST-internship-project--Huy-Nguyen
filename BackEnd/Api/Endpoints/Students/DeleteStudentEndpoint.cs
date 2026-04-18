namespace EduPay.Api.Endpoints.Students;

// Endpoint xóa học sinh theo Id (đăng ký qua Carter).
public class DeleteStudentEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/students/{id:guid}", async (
            Guid id,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            if (id == Guid.Empty)
            {
                return Results.BadRequest(new { message = "Id không hợp lệ" });
            }

            var result = await mediator.Send(new DeleteStudentCommand(id), cancellationToken);

            if (!result)
            {
                return Results.NotFound(new { message = "Không tìm thấy học sinh" });
            }

            return Results.Ok(new { message = "Xóa học sinh thành công" });
        })
        .WithName("DeleteStudent")
        .WithTags("Students")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound)
        .RequireAuthorization();
    }
}
