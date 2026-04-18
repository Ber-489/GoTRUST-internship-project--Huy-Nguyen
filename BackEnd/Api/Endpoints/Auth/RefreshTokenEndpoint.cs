namespace EduPay.Api.Endpoints.Auth;

public class RefreshTokenEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/refresh-token", async (
            [FromBody] RefreshTokenRequest request,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var command = new RefreshTokenCommand(request.RefreshToken);

            var result = await mediator.Send(command, cancellationToken);

            return Results.Ok(result);
        })
        .WithName("RefreshToken")
        .WithTags("Auth")
        .Produces<TokenResponseDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized);
    }
}

public class RefreshTokenRequest
{
    public string RefreshToken { get; set; } = string.Empty;
}
