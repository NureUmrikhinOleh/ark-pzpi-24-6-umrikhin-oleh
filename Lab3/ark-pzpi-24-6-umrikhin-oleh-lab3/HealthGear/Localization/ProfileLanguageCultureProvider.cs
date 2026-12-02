using HealthGear.Application.Common.Localization;
using HealthGear.Authentication;
using Microsoft.AspNetCore.Localization;

namespace HealthGear.Localization;

/// <summary>
/// Визначає мову запиту за мовою з профілю користувача (claim <c>lang</c> токена JWT).
/// </summary>
public class ProfileLanguageCultureProvider : RequestCultureProvider
{
    public override Task<ProviderCultureResult?> DetermineProviderCultureResult(HttpContext httpContext)
    {
        var language = httpContext.User.FindFirst(AppClaimTypes.Language)?.Value;

        return Task.FromResult(SupportedLanguages.IsSupported(language)
            ? new ProviderCultureResult(language)
            : null);
    }
}
