using HealthGear.Application.Common.Exceptions;
using HealthGear.Localization;
using Microsoft.AspNetCore.Diagnostics;

namespace HealthGear.Middleware;

/// <summary>
/// Перетворює винятки на відповіді у стандартному форматі ProblemDetails (RFC 9457).
/// Заголовок помилки перекладається мовою запиту.
/// </summary>
public class GlobalExceptionHandler(LocalizedProblemWriter problemWriter, ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, titleKey) = MapException(exception);

        if (status == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception while processing {Path}", httpContext.Request.Path);
        }

        // Текст непередбаченого винятку може розкрити внутрішню будову сервера, тому клієнту не передається.
        var detail = status == StatusCodes.Status500InternalServerError ? null : exception.Message;
        await problemWriter.WriteAsync(httpContext, status, titleKey, detail);

        return true;
    }

    private static (int Status, string TitleKey) MapException(Exception exception)
    {
        return exception switch
        {
            UnauthorizedException => (StatusCodes.Status401Unauthorized, ResourceKeys.Unauthorized),
            ForbiddenException => (StatusCodes.Status403Forbidden, ResourceKeys.Forbidden),
            NotFoundException => (StatusCodes.Status404NotFound, ResourceKeys.ResourceNotFound),
            ConflictException => (StatusCodes.Status409Conflict, ResourceKeys.DataConflict),
            ValidationException => (StatusCodes.Status400BadRequest, ResourceKeys.InvalidData),
            BadHttpRequestException => (StatusCodes.Status400BadRequest, ResourceKeys.MalformedRequest),
            _ => (StatusCodes.Status500InternalServerError, ResourceKeys.InternalError)
        };
    }
}
