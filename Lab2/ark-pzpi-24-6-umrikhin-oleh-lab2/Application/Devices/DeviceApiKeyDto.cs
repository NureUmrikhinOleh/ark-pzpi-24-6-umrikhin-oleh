namespace HealthGear.Application.Devices;

/// <summary>
/// Новий ключ доступу пристрою. Попередній ключ після перевипуску більше не діє.
/// </summary>
public record DeviceApiKeyDto(int DeviceId, string ApiKey);
