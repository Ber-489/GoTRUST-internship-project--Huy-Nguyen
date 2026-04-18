namespace EduPay.Api.Endpoints.Auth;

// Endpoint xác thực OTP (dùng cho register hoặc forgot password)
public class VerifyOtpEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/register/verify-otp", (VerifyOtpRequest request, IMediator mediator, CancellationToken cancellationToken) =>
            Handle(request, "register", mediator, cancellationToken))
        .WithName("VerifyOtp")
        .WithTags("Auth")
        .RequireRateLimiting("auth")
        .AllowAnonymous();

        app.MapPost("/api/auth/forgot/verify-otp", (VerifyOtpRequest request, IMediator mediator, CancellationToken cancellationToken) =>
            Handle(request, "forgot", mediator, cancellationToken))
        .WithName("VerifyForgotOtp")
        .WithTags("Auth")
        .RequireRateLimiting("auth")
        .AllowAnonymous();
    }

    private static async Task<IResult> Handle(
        VerifyOtpRequest request,
        string otpType,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var command = new VerifyOtpCommand(request.Email, request.Otp, otpType);
        var result = await mediator.Send(command, cancellationToken);

        if (!result)
        {
            return Results.BadRequest(new
            {
                message = "OTP không hợp lệ hoặc đã hết hạn",
                success = false
            });
        }

        return Results.Ok(new
        {
            message = "Xác thực OTP thành công",
            success = true
        });
    }
}

/// <summary>
/// Request DTO
/// </summary>
public class VerifyOtpRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(6, MinimumLength = 6)]
    public string Otp { get; set; } = string.Empty;
}
