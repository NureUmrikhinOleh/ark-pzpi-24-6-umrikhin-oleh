using HealthGear.Domain.Enums;

namespace HealthGear.Application.Users;

public record UserFilter
{
    public UserRole? Role { get; init; }

    public int? CompanyId { get; init; }

    /// <summary>Чи включати заблокованих користувачів.</summary>
    public bool IncludeBlocked { get; init; } = true;
}
