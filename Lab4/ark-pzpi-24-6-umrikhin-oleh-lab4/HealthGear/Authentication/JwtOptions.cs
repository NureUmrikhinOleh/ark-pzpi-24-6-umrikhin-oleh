using System.ComponentModel.DataAnnotations;

namespace HealthGear.Authentication;

/// <summary>
/// Параметри видачі та перевірки токенів JWT (розділ <c>Jwt</c> конфігурації).
/// </summary>
public class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required]
    public string Issuer { get; init; } = string.Empty;

    [Required]
    public string Audience { get; init; } = string.Empty;

    /// <summary>
    /// Секретний ключ підпису HMAC-SHA256: щонайменше 32 символи.
    /// Для робочого середовища задається через змінні середовища або user-secrets, а не в репозиторії.
    /// </summary>
    [Required]
    [MinLength(32)]
    public string SigningKey { get; init; } = string.Empty;

    [Range(5, 24 * 60)]
    public int LifetimeMinutes { get; init; } = 120;
}
