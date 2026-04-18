namespace EduPay.Api.Endpoints.Auth;

public class LoginEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/login", async (
            [FromBody] LoginRequest request,
            IMediator mediator,
            IAppLogger<LoginEndpoint> logger,
            CancellationToken cancellationToken) =>
        {
            logger.Information("Login attempt for {Identifier}", request.Identifier);

            var command = new LoginCommand(
                request.Identifier.Trim().ToLower(),
                request.Password,
                request.RememberMe);

            var result = await mediator.Send(command, cancellationToken);

            logger.Information("Login success for {Identifier}", request.Identifier);

            return Results.Ok(result);
        })
        .WithName("Login")
        .Produces<LoginResponseDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .WithTags("Auth");
    }
}

// Request DTO cho login.
// Accepts "identifier" (from frontend) or "emailOrPhone" for compatibility.
public class LoginRequest
{
    [Required]
    public string Identifier { get; set; } = default!;

    [Required]
    public string Password { get; set; } = default!;

    public bool RememberMe { get; set; }
}