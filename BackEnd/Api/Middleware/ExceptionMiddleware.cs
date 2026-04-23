namespace EduPay.Api.Middleware;

// Centralized exception handling middleware.
public sealed class ExceptionHandlingMiddleware : IMiddleware
{
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(ILogger<ExceptionHandlingMiddleware> logger)
    {
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (FluentValidation.ValidationException ex)
        {
            _logger.LogWarning(ex, "Validation failed");

            var errors = (ex.Errors ?? Enumerable.Empty<FluentValidation.Results.ValidationFailure>())
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(x => x.ErrorMessage).ToArray());

            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Title = "Validation error",
                Status = (int)HttpStatusCode.BadRequest,
                Detail = "Dữ liệu không hợp lệ.",
                Extensions = { ["errors"] = errors }
            });
        }
        catch (AppException ex)
        {
            _logger.LogWarning(ex, "Application error: {Code}", ex.Code);

            context.Response.StatusCode = ex.StatusCode;
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Title = ex.Code,
                Status = ex.StatusCode,
                Detail = ex.Message,
                Extensions = { ["code"] = ex.Code }
            });
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Not found");

            context.Response.StatusCode = (int)HttpStatusCode.NotFound;
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Title = "Not found",
                Status = (int)HttpStatusCode.NotFound,
                Detail = ex.Message
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized");

            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Title = "UNAUTHORIZED",
                Status = (int)HttpStatusCode.Unauthorized,
                Detail = ex.Message,
                Extensions = { ["code"] = "UNAUTHORIZED" }
            });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Bad request");

            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Title = "Bad request",
                Status = (int)HttpStatusCode.BadRequest,
                Detail = ex.Message
            });
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            _logger.LogWarning("Request canceled by client: {Method} {Path}", context.Request.Method, context.Request.Path);
            if (!context.Response.HasStarted)
            {
                context.Response.StatusCode = 499; // Client Closed Request (nginx convention)
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled error");

            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Title = "Server error",
                Status = (int)HttpStatusCode.InternalServerError,
                Detail = "Có lỗi xảy ra. Vui lòng thử lại."
            });
        }
    }
}
