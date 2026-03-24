using Application.Exceptions;
using Microsoft.Extensions.Logging;
using ValidationException = System.ComponentModel.DataAnnotations.ValidationException;

namespace Application.Middlewares;
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context); // continúa con el request normal
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";

        context.Response.StatusCode = ex switch
        {
            NotFoundException      => StatusCodes.Status404NotFound,
            UnauthorizedException  => StatusCodes.Status401Unauthorized,
            ForbiddenException     => StatusCodes.Status403Forbidden,
            ValidationException    => StatusCodes.Status400BadRequest,
            ConflictException      => StatusCodes.Status409Conflict,
            _                      => StatusCodes.Status500InternalServerError
        };

        var response = new
        {
            statusCode = context.Response.StatusCode,
            message = ex.Message,
            // solo en desarrollo muestra el detalle del error
            detail = ex is not AppException ? "Error interno del servidor" : null
        };

        await context.Response.WriteAsJsonAsync(response);
    }
}