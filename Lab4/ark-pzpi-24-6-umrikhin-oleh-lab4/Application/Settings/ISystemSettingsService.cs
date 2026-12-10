using HealthGear.Domain.Entities;

namespace HealthGear.Application.Settings;

public interface ISystemSettingsService
{
    Task<SystemSettingsDto> GetAsync(CancellationToken cancellationToken);

    Task<SystemSettingsDto> UpdateAsync(SystemSettingsDto request, CancellationToken cancellationToken);

    /// <summary>
    /// Повертає відстежувану сутність налаштувань; якщо рядка немає, створює його зі значеннями за замовчуванням.
    /// </summary>
    Task<SystemSettings> GetEntityAsync(CancellationToken cancellationToken);
}
