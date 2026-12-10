using System.ComponentModel.DataAnnotations;
using HealthGear.Domain.Enums;

namespace HealthGear.Application.Users;

/// <summary>
/// Налаштування власного профілю: ім'я, часовий пояс, мова та система одиниць.
/// </summary>
public record UpdateProfileRequest
{
    [Required]
    [MaxLength(150)]
    public string FullName { get; init; } = string.Empty;

    /// <example>America/New_York</example>
    [Required]
    [MaxLength(64)]
    public string TimeZone { get; init; } = "UTC";

    /// <example>en</example>
    [Required]
    [MaxLength(5)]
    public string Language { get; init; } = "uk";

    /// <example>Imperial</example>
    [EnumDataType(typeof(UnitSystem))]
    public UnitSystem UnitSystem { get; init; }
}
