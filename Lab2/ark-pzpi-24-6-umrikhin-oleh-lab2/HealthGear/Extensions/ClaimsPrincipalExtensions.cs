using System.Globalization;
using System.Security.Claims;
using HealthGear.Authentication;

namespace HealthGear.Extensions;

public static class ClaimsPrincipalExtensions
{
    /// <summary>
    /// Повертає ідентифікатор пристрою, автентифікованого за ключем доступу.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Запит не автентифіковано за схемою <see cref="ApiKeyDefaults.Scheme"/>.
    /// </exception>
    public static int GetDeviceId(this ClaimsPrincipal principal)
    {
        var claimValue = principal.FindFirstValue(ApiKeyDefaults.DeviceIdClaimType);

        if (!int.TryParse(claimValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out var deviceId))
        {
            throw new InvalidOperationException("The request is not authenticated as a device.");
        }

        return deviceId;
    }
}
