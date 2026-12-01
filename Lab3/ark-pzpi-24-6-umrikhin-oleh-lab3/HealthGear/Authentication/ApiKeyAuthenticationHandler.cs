using System.Globalization;
using System.Security.Claims;
using System.Text.Encodings.Web;
using HealthGear.Application.Common.Interfaces;
using HealthGear.Application.Common.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace HealthGear.Authentication;

/// <summary>
/// Автентифікує IoT-пристрій за ключем доступу із заголовка <c>X-Api-Key</c>.
/// Сервер порівнює хеш отриманого ключа зі значенням <c>Device.ApiKeyHash</c>.
/// </summary>
public class ApiKeyAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    IAppDbContext dbContext)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        // Запит без заголовка не є помилкою: його можуть обробити інші схеми або анонімні маршрути.
        if (!Request.Headers.TryGetValue(ApiKeyDefaults.HeaderName, out var headerValues))
        {
            return AuthenticateResult.NoResult();
        }

        var apiKey = headerValues.ToString();
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            return AuthenticateResult.Fail("API key is empty.");
        }

        var deviceId = await FindActiveDeviceIdAsync(apiKey);
        if (deviceId is null)
        {
            return AuthenticateResult.Fail("API key is invalid or the device is deactivated.");
        }

        return AuthenticateResult.Success(CreateTicket(deviceId.Value));
    }

    /// <summary>
    /// Повертає 401 у форматі ProblemDetails, як і решта помилок API.
    /// </summary>
    protected override async Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.StatusCode = StatusCodes.Status401Unauthorized;

        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status401Unauthorized,
            Title = "Unauthorized",
            Detail = $"A valid device access key is required in the '{ApiKeyDefaults.HeaderName}' header.",
            Instance = Request.Path
        };

        await Response.WriteAsJsonAsync(problem, Context.RequestAborted);
    }

    private async Task<int?> FindActiveDeviceIdAsync(string apiKey)
    {
        var apiKeyHash = ApiKeyHasher.Hash(apiKey);

        return await dbContext.Devices
            .AsNoTracking()
            .Where(d => d.ApiKeyHash == apiKeyHash && d.IsActive)
            .Select(d => (int?)d.Id)
            .FirstOrDefaultAsync(Context.RequestAborted);
    }

    private AuthenticationTicket CreateTicket(int deviceId)
    {
        var claims = new[]
        {
            new Claim(ApiKeyDefaults.DeviceIdClaimType, deviceId.ToString(CultureInfo.InvariantCulture))
        };
        var identity = new ClaimsIdentity(claims, Scheme.Name);

        return new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name);
    }
}
