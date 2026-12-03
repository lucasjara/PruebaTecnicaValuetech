using Regions.Data.Exceptions;

namespace Regions.API.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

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
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid request data.");
            await WriteResponseAsync(context, StatusCodes.Status400BadRequest, "Bad Request", ex.Message);
        }
        catch (DataAccessException ex)
        {
            var statusCode = ex.IsTimeout || ex.IsConnectionError
                ? StatusCodes.Status503ServiceUnavailable
                : StatusCodes.Status500InternalServerError;

            _logger.LogError(ex, "Database error while executing {StoredProcedure}.", ex.StoredProcedure);
            await WriteResponseAsync(context, statusCode, "Database Error", "The request could not be completed.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception while processing the request.");
            await WriteResponseAsync(context, StatusCodes.Status500InternalServerError, "Internal Server Error", "An unexpected error occurred.");
        }
    }

    private static async Task WriteResponseAsync(HttpContext context, int statusCode, string title, string detail)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { title, detail });
    }
}