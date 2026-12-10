namespace HealthGear.Application.Common.Interfaces;

/// <summary>
/// Клієнт зовнішньої великої мовної моделі (LLM).
/// </summary>
public interface ILanguageModelClient
{
    /// <summary>Назва моделі, що зберігається разом зі згенерованим текстом.</summary>
    string ModelName { get; }

    /// <summary>Чи налаштовано доступ до моделі (наявний ключ API).</summary>
    bool IsConfigured { get; }

    /// <summary>
    /// Генерує текст за запитом.
    /// </summary>
    /// <exception cref="LanguageModelUnavailableException">Модель недоступна або повернула порожню відповідь.</exception>
    Task<string> GenerateAsync(string prompt, CancellationToken cancellationToken);
}
