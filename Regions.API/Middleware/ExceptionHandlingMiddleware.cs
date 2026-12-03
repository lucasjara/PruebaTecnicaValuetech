using Microsoft.AspNetCore.Mvc;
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
            await WriteProblemAsync(context, StatusCodes.Status400BadRequest, "Solicitud inválida", ex.Message);
        }
        catch (DataAccessException ex)
        {
            var statusCode = ex.IsTimeout || ex.IsConnectionError
                ? StatusCodes.Status503ServiceUnavailable
                : StatusCodes.Status500InternalServerError;

            _logger.LogError(ex, "Database error while executing {StoredProcedure}.", ex.StoredProcedure);
            await WriteProblemAsync(context, statusCode, "Error de base de datos", "No se pudo completar la solicitud.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception while processing the request.");
            await WriteProblemAsync(context, StatusCodes.Status500InternalServerError, "Error interno del servidor", "Ocurrió un error inesperado.");
        }
    }

    private static async Task WriteProblemAsync(HttpContext context, int statusCode, string title, string detail)
    {
        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Type = $"https://httpstatuses.io/{statusCode}"
        };

        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(problem);
    }
}