using System.ComponentModel.DataAnnotations;
using HealthGear.Domain.Enums;

namespace HealthGear.Application.Users;

/// <summary>
/// Дані для створення облікового запису керівником сервісного центру.
/// </summary>
public record CreateUserRequest
{
    /// <example>engineer2@healthgear.example</example>
    [Required]
    [EmailAddress]
    [MaxLength(256)]
    public string Email { get; init; } = string.Empty;

    /// <example>Engineer#2026</example>
    [Required]
    [MinLength(UserService.MinPasswordLength)]
    [MaxLength(128)]
    public string Password { get; init; } = string.Empty;

    /// <example>Petro Kovalenko</example>
    [Required]
    [MaxLength(150)]
    public string FullName { get; init; } = string.Empty;

    /// <example>Engineer</example>
    [EnumDataType(typeof(UserRole))]
    public UserRole Role { get; init; }

    /// <summary>Компанія клієнта; обов'язкова лише для ролі <c>Client</c>.</summary>
    public int? CompanyId { get; init; }

    /// <example>Europe/Kyiv</example>
    [MaxLength(64)]
    public string TimeZone { get; init; } = "UTC";

    /// <example>uk</example>
    [MaxLength(5)]
    public string Language { get; init; } = "uk";

    [EnumDataType(typeof(UnitSystem))]
    public UnitSystem UnitSystem { get; init; } = UnitSystem.Metric;
}
