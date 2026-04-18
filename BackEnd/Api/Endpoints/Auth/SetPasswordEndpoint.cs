namespace EduPay.Api.Endpoints.Auth;

// Endpoint đặt lại mật khẩu sau khi verify OTP thành công
public class SetPasswordEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/forgot/reset-password", async (
            [FromBody] SetPasswordRequest request,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var command = new SetPasswordCommand(
                    request.Email,
                    request.NewPassword
                );
                await mediator.Send(command, cancellationToken);
                return Results.Ok(new { message = "Đặt lại mật khẩu thành công", success = true });
            }
            catch (Exception ex)
            {
                return Results.BadRequest(new { message = ex.Message, success = false });
            }
        })
        .WithName("SetPassword")
        .WithTags("Auth")
        .RequireRateLimiting("auth")
        .AllowAnonymous();
    }
}

/// <summary>
/// Request DTO từ FE
/// </summary>
public class SetPasswordRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    public string NewPassword { get; set; } = string.Empty;
}
