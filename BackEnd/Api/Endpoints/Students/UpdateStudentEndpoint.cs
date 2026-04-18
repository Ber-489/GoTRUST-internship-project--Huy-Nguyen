namespace EduPay.Api.Endpoints.Students;

public class UpdateStudentEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/students/{id:guid}", async (
            Guid id,
            [FromBody] UpdateStudentCommand command,
            ISender mediator,
            IAppLogger<UpdateStudentEndpoint> logger,
            CancellationToken cancellationToken) =>
        {
            // Gán id từ route vào command (tránh client gửi sai id)
            command.Id = id;

            logger.Information("Updating student with Id: {StudentId}", id);

            var result = await mediator.Send(command, cancellationToken);

            if (!result)
            {
                logger.Warning("Student not found or update failed: {StudentId}", id);

                return Results.Problem(
                    title: "Update failed",
                    detail: $"Student with id {id} not found",
                    statusCode: (int)HttpStatusCode.NotFound
                );
            }

            logger.Information("Student updated successfully: {StudentId}", id);

            return Results.Ok(new
            {
                message = "Student updated successfully",
                studentId = id
            });
        })
        .WithName("UpdateStudent")
        .WithTags("Students")
        .Produces(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .WithSummary("Update student")
        .WithDescription("Update an existing student by Id")
        .RequireAuthorization(); // dùng JWT
    }
}