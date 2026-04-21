namespace EduPay.Api.Endpoints.Auth;
public sealed class CompleteRegisterEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/register/complete", async (
            [FromBody] CompleteRegisterRequest request,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            try
            {
                await mediator.Send(new CompleteRegisterCommand(request.Email, request.NewPassword), cancellationToken);
                return Results.Ok(new { message = "Đăng ký tài khoản thành công", success = true });
            }
            catch (Exception ex)
            {
                return Results.BadRequest(new { message = ex.Message, success = false });
            }
        })
        .WithName("CompleteRegister")
        .WithTags("Auth")
        .RequireRateLimiting("auth")
        .AllowAnonymous();
    }
}

public sealed class CompleteRegisterRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    public string NewPassword { get; set; } = string.Empty;
}
