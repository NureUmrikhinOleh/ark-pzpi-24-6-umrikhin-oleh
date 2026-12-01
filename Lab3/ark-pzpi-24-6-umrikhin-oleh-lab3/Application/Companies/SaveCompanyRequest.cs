using System.ComponentModel.DataAnnotations;

namespace HealthGear.Application.Companies;
/// <summary>
/// Дані для додавання компанії.
/// </summary>
public record SaveCompanyRequest
{
    [Required]
    [MaxLength(200)]
    public string Name { get; init; } = string.Empty;

    /// <example>support@kharkiv-dc.example</example>
    [Required]
    [MaxLength(256)]
    [EmailAddress]
    public string ContactEmail { get; init; } = string.Empty;

    /// <summary>Номер у міжнародному форматі.</summary>
    /// <example>+380501234567</example>
    [MaxLength(20)]
    [Phone]
    public string? ContactPhone { get; init; }
}
