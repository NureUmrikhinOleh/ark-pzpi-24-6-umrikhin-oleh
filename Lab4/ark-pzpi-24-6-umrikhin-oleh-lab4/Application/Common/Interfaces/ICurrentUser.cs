using HealthGear.Domain.Enums;

namespace HealthGear.Application.Common.Interfaces;

/// <summary>
/// Користувач, від імені якого виконується поточний запит.
/// </summary>
public interface ICurrentUser
{
    /// <summary>Ідентифікатор користувача; <c>null</c> для анонімного запиту або запиту IoT-пристрою.</summary>
    int? UserId { get; }

    UserRole? Role { get; }

    /// <summary>
    /// Компанія, даними якої обмежено доступ: заповнюється лише для представника клієнта.
    /// Персонал сервісного центру бачить пристрої всіх компаній.
    /// </summary>
    int? RestrictedCompanyId { get; }

    /// <summary>Мова відповіді, обрана для запиту (<c>uk</c> або <c>en</c>).</summary>
    string Language { get; }

    UnitSystem UnitSystem { get; }

    /// <summary>Часовий пояс користувача (ідентифікатор IANA або Windows).</summary>
    string TimeZone { get; }

    int GetRequiredUserId();
}
