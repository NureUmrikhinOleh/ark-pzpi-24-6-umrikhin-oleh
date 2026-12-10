namespace HealthGear.Infrastructure.LanguageModels;

/// <summary>
/// Параметри доступу до Google Gemini API (розділ <c>Gemini</c> конфігурації).
/// </summary>
public class GeminiOptions
{
    public const string SectionName = "Gemini";

    /// <summary>
    /// Ключ API. Не зберігається в репозиторії: задається через user-secrets.
    /// Якщо ключ не задано, сервер використовує резервний алгоритм.
    /// </summary>
    public string? ApiKey { get; init; }

    public string Model { get; init; } = "gemini-3.5-flash-lite";

    public string BaseUrl { get; init; } = "https://generativelanguage.googleapis.com/v1beta/";

    public int TimeoutSeconds { get; init; } = 30;
}
