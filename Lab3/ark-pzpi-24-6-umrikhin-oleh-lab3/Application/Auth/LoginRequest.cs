using System.ComponentModel.DataAnnotations;

namespace HealthGear.Application.Auth;

public record LoginRequest
{
    /// <example>manager@healthgear.example</example>
    [Required]
    [EmailAddress]
    [MaxLength(256)]
    public string Email { get; init; } = string.Empty;

    /// <example>Manager#2026</example>
    [Required]
    [MaxLength(128)]
    public string Password { get; init; } = string.Empty;
}
