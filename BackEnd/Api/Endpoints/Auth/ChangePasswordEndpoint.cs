namespace EduPay.Api.Endpoints.Auth;

public class ChangePasswordEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/change-password", async (
            [FromBody] ChangePasswordCommand command,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            await mediator.Send(command, cancellationToken);

            return Results.Ok(new
            {
                success = true,
                message = "Đổi mật khẩu thành công"
            });
        })
        .RequireAuthorization() // bắt buộc login (JWT)
        .WithName("ChangePassword")
        .WithTags("Auth")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized);
    }
}