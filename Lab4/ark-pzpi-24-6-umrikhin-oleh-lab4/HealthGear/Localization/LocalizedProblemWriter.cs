using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Localization;

namespace HealthGear.Localization;

/// <summary>
/// Формує відповіді про помилки у форматі ProblemDetails (RFC 9457) мовою запиту.
/// </summary>
public class LocalizedProblemWriter(IStringLocalizer<SharedResource> localizer)
{
    public ProblemDetails Create(HttpContext httpContext, int status, string titleKey, string? detail = null)
    {
        return new ProblemDetails
        {
            Status = status,
            Title = Localize(httpContext, titleKey),
            Detail = detail,
            Instance = httpContext.Request.Path
        };
    }

    public ValidationProblemDetails CreateValidation(HttpContext httpContext, ModelStateDictionary modelState)
    {
        return new ValidationProblemDetails(modelState)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = Localize(httpContext, ResourceKeys.ValidationFailed),
            Instance = httpContext.Request.Path
        };
    }

    public async Task WriteAsync(HttpContext httpContext, int status, string titleKey, string? detail = null)
    {
        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(
            Create(httpContext, status, titleKey, detail),
            options: null,
            contentType: "application/problem+json",
            cancellationToken: httpContext.RequestAborted);
    }

    /// <summary>
    /// Перекладає ключ ресурсу мовою запиту.
    /// </summary>
    public string Localize(HttpContext httpContext, string key)
    {
        var previousCulture = CultureInfo.CurrentUICulture;
        CultureInfo.CurrentUICulture = httpContext.GetRequestUiCulture();

        try
        {
            return localizer[key];
        }
        finally
        {
            CultureInfo.CurrentUICulture = previousCulture;
        }
    }
}
