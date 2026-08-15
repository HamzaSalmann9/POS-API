using System.Net;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace POS.Api.Common;

// Single place that turns exceptions thrown anywhere in the app into proper HTTP
// responses. Without this, everything bubbles up as a raw 500 with a full stack
// trace — including perfectly sensible business-rule exceptions services already
// throw with clear messages (e.g. "Table 5 already has an active order.").
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    // SQL Server unique-constraint / unique-index violation error numbers
    private const int UniqueConstraintViolation = 2627;
    private const int UniqueIndexViolation = 2601;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleAsync(context, ex);
        }
    }

    private async Task HandleAsync(HttpContext context, Exception ex)
    {
        var (status, message) = ex switch
        {
            ArgumentException => (HttpStatusCode.BadRequest, ex.Message),
            KeyNotFoundException => (HttpStatusCode.NotFound, ex.Message),
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "Not authorized."),
            SqlException sql when sql.Number is UniqueConstraintViolation or UniqueIndexViolation
                => (HttpStatusCode.Conflict, "That value is already in use — someone else may have just taken it. Please try again."),
            _ => (HttpStatusCode.InternalServerError, "Something went wrong on our end. Please try again."),
        };

        // Full details always go to the server log, regardless of what the client sees.
        if (status == HttpStatusCode.InternalServerError)
            _logger.LogError(ex, "Unhandled exception on {Method} {Path}", context.Request.Method, context.Request.Path);
        else
            _logger.LogInformation("{Status} on {Method} {Path}: {Message}", (int)status, context.Request.Method, context.Request.Path, message);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)status;
        await context.Response.WriteAsync(JsonSerializer.Serialize(new { message }));
    }
}

public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseApiExceptionHandling(this IApplicationBuilder app) =>
        app.UseMiddleware<ExceptionHandlingMiddleware>();
}
