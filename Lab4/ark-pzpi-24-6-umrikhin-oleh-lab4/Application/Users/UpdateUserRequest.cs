using System.ComponentModel.DataAnnotations;
using HealthGear.Domain.Enums;

namespace HealthGear.Application.Users;

/// <summary>
/// Зміна облікового запису керівником: ім'я, роль і компанія.
/// </summary>
public record UpdateUserRequest
{
    [Required]
    [MaxLength(150)]
    public string FullName { get; init; } = string.Empty;

    [EnumDataType(typeof(UserRole))]
    public UserRole Role { get; init; }

    public int? CompanyId { get; init; }
}
