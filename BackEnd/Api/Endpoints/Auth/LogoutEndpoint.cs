namespace EduPay.Api.Endpoints.Auth;

public class LogoutEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/logout", async (
            [FromBody] LogoutCommand command,
            ISender sender,
            HttpContext httpContext) =>
        {
            // Nếu lưu refreshToken trong cookie thì có thể lấy ở đây
            // var refreshToken = httpContext.Request.Cookies["refreshToken"];

            await sender.Send(command);

            return Results.Ok(new
            {
                message = "Logout successful"
            });
        })
        .RequireAuthorization() // bắt buộc login mới logout được
        .WithName("Logout")
        .WithTags("Auth");
    }
}
