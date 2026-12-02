using System.Globalization;
using System.Security.Claims;
using HealthGear.Application.Common.Exceptions;
using HealthGear.Application.Common.Interfaces;
using HealthGear.Application.Common.Localization;
using HealthGear.Domain.Enums;

namespace HealthGear.Authentication;

/// <summary>
/// Дані поточного користувача, прочитані з токена JWT запиту.
/// </summary>
public class HttpCurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

    public int? UserId => ReadInt(AppClaimTypes.UserId);

    public UserRole? Role => Enum.TryParse<UserRole>(Principal?.FindFirstValue(AppClaimTypes.Role), out var role)
        ? role
        : null;

    // Ідентифікатор -1 не відповідає жодній компанії: клієнт без компанії не бачить жодного пристрою.
    public int? RestrictedCompanyId => Role == UserRole.Client ? ReadInt(AppClaimTypes.CompanyId) ?? -1 : null;

    /// <summary>
    /// Мова визначається проміжним шаром локалізації: заголовок Accept-Language,
    /// параметр <c>culture</c> або мова з профілю користувача.
    /// </summary>
    public string Language
    {
        get
        {
            var language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            return SupportedLanguages.IsSupported(language) ? language : SupportedLanguages.Default;
        }
    }

    public UnitSystem UnitSystem => Enum.TryParse<UnitSystem>(Principal?.FindFirstValue(AppClaimTypes.UnitSystem), out var units)
        ? units
        : UnitSystem.Metric;

    public string TimeZone => Principal?.FindFirstValue(AppClaimTypes.TimeZone) ?? "UTC";

    public int GetRequiredUserId()
    {
        return UserId ?? throw new UnauthorizedException("The request is not authenticated as a user.");
    }

    private int? ReadInt(string claimType)
    {
        var value = Principal?.FindFirstValue(claimType);
        return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) ? result : null;
    }
}
