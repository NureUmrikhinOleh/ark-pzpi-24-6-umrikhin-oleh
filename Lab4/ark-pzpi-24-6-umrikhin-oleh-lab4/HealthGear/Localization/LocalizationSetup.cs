using System.Globalization;
using HealthGear.Application.Common.Localization;
using Microsoft.AspNetCore.Localization;

namespace HealthGear.Localization;

/// <summary>
/// Налаштування локалізації: українська (за замовчуванням) та англійська.
/// </summary>
public static class LocalizationSetup
{
    public static IServiceCollection AddAppLocalization(this IServiceCollection services)
    {
        services.AddLocalization(options => options.ResourcesPath = "Resources");

        services.Configure<RequestLocalizationOptions>(options =>
        {
            var cultures = SupportedLanguages.All.Select(language => new CultureInfo(language)).ToList();

            options.DefaultRequestCulture = new RequestCulture(SupportedLanguages.Default);
            options.SupportedCultures = cultures;
            options.SupportedUICultures = cultures;

            // Пріоритет: явний параметр ?culture=en, далі мова з профілю, далі заголовок Accept-Language.
            options.RequestCultureProviders =
            [
                new QueryStringRequestCultureProvider(),
                new ProfileLanguageCultureProvider(),
                new AcceptLanguageHeaderRequestCultureProvider()
            ];
        });

        return services;
    }

    /// <summary>
    /// Мова, обрана для запиту проміжним шаром локалізації. Обробник винятків працює поза цим
    /// шаром, тому культура береться з властивостей запиту, а не з поточного потоку.
    /// </summary>
    public static CultureInfo GetRequestUiCulture(this HttpContext httpContext)
    {
        return httpContext.Features.Get<IRequestCultureFeature>()?.RequestCulture.UICulture
            ?? new CultureInfo(SupportedLanguages.Default);
    }
}
