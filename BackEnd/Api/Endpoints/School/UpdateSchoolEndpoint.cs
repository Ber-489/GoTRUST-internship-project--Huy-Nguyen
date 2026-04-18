namespace EduPay.Api.Endpoints.School;

public class UpdateSchoolEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/school", Handle)
            .WithName("UpdateSchool")
            .WithTags("School")
            .Produces<SchoolDto>((int)HttpStatusCode.OK)
            .Produces((int)HttpStatusCode.BadRequest)
            .RequireAuthorization();
    }

    private static async Task<IResult> Handle(
        [FromBody] UpdateSchoolCommand command,
        IMediator mediator,
        IAppLogger<UpdateSchoolEndpoint> logger,
        CancellationToken cancellationToken)
    {
        logger.Information("Start UpdateSchoolEndpoint");

        var result = await mediator.Send(command, cancellationToken);

        logger.Information("UpdateSchoolEndpoint success");

        return Results.Ok(result);
    }
}
