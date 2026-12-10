using HealthGear.Domain.Enums;

namespace HealthGear.Authentication;

/// <summary>
/// Назви ролей для атрибута <c>[Authorize(Roles = ...)]</c>.
/// </summary>
public static class AppRoles
{
    public const string Manager = nameof(UserRole.Manager);
    public const string Engineer = nameof(UserRole.Engineer);
    public const string Client = nameof(UserRole.Client);

    /// <summary>Персонал сервісного центру.</summary>
    public const string Staff = Manager + "," + Engineer;
}
