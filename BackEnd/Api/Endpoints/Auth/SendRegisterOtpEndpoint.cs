namespace EduPay.Api.Endpoints.Auth;

// Endpoint gửi OTP đăng ký tài khoản
public class SendRegisterOtpEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/register/request-otp", Handle)
            .WithName("SendRegisterOtp")
            .WithSummary("Send OTP for register")
            .WithDescription("Gửi OTP để đăng ký tài khoản mới")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .WithTags("Auth");
    }

    /// Handle request gửi OTP
    private static async Task<IResult> Handle(
        [FromBody] SendRegisterOtpCommand command,
        IMediator mediator,
        IAppLogger<SendRegisterOtpEndpoint> logger,
        CancellationToken cancellationToken)
    {
        try
        {
            logger.Information("🔐 [SendRegisterOtp] Request received for Email: {Email}", command.Email);

            await mediator.Send(command, cancellationToken);

            logger.Information("✅ [SendRegisterOtp] OTP sent successfully for Email: {Email}", command.Email);

            return Results.Ok(new
            {
                success = true,
                message = "OTP đã được gửi thành công"
            });
        }
        catch (Exception ex)
        {
            logger.Error(ex, "❌ [SendRegisterOtp] Failed for Email: {Email}", command.Email);

            return Results.Problem(
                title: "Send OTP failed",
                detail: ex.Message,
                statusCode: (int)HttpStatusCode.BadRequest
            );
        }
    }
}