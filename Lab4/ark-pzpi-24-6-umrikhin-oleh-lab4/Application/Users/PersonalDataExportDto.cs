namespace HealthGear.Application.Users;

/// <summary>
/// Персональні дані користувача, які система зберігає (право на доступ до даних за GDPR).
/// </summary>
/// <param name="Profile">Профіль користувача.</param>
/// <param name="AssignedServiceCaseIds">Сервісні випадки, призначені користувачу.</param>
/// <param name="ExportedAt">Момент формування вивантаження (UTC).</param>
public record PersonalDataExportDto(UserDto Profile, IReadOnlyList<int> AssignedServiceCaseIds, DateTime ExportedAt);
