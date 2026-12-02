using System.ComponentModel.DataAnnotations;

namespace HealthGear.Application.Users;

public record ChangePasswordRequest
{
    [Required]
    [MaxLength(128)]
    public string CurrentPassword { get; init; } = string.Empty;

    [Required]
    [MinLength(UserService.MinPasswordLength)]
    [MaxLength(128)]
    public string NewPassword { get; init; } = string.Empty;
}
