namespace EduPay.Api.Endpoints.Auth;

// Endpoint gửi OTP để set mật khẩu (dùng cho forgot password)
public class SendSetPasswordOtpEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/forgot/request-otp", async (
            [FromBody] SendSetPasswordOtpRequest request,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var command = new SendSetPasswordOtpCommand(request.Email);
                await mediator.Send(command, cancellationToken);
                return Results.Ok(new { message = "OTP đã được gửi về email", success = true });
            }
            catch (Exception ex)
            {
                return Results.BadRequest(new { message = ex.Message, success = false });
            }
        })
        .WithName("SendSetPasswordOtp")
        .WithTags("Auth")
        .RequireRateLimiting("auth")
        .AllowAnonymous();
    }
}

// Request DTO từ FE
public class SendSetPasswordOtpRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}
