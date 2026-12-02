namespace HealthGear.Application.Common.Localization;

/// <summary>
/// Мови, якими сервер формує повідомлення: українська (за замовчуванням) та англійська.
/// </summary>
public static class SupportedLanguages
{
    public const string Ukrainian = "uk";
    public const string English = "en";
    public const string Default = Ukrainian;

    public static IReadOnlyList<string> All { get; } = [Ukrainian, English];

    public static bool IsSupported(string? language)
    {
        return language is not null && All.Contains(language);
    }
}
